using Gurobi;
using System.Collections.Generic;
using System.Text;
using System.Linq;
using Doc;


namespace BnB
{
    class DirectGurobiSolver
    {
        private GRBEnv _env;
        private GRBModel _model;
        // private ModelParameters _params;
        private DecisionVariables _vars = new DecisionVariables();

        // 决策变量存储结构
        private class DecisionVariables
        {
            // 4.1.4 基础变量
            public GRBVar[] X_p { get; set; }          // 调度计划选择 (P)
            public GRBVar[] Gamma_i { get; set; }      // 管道运输选择 (I)

            // 4.1.4 任务流变量
            public GRBVar[,,] TildeX_ijp { get; set; } // 任务顺序 (I×I×P)

            // 4.1.4 船舶分配
            public GRBVar[,] S_vp { get; set; }         // 船舶-计划分配 (V×P)
            public GRBVar[,] A_ip { get; set; }         // 任务包含 (I×P)
            public GRBVar[,,] TildeA_ivp { get; set; } // 辅助变量 (I×V×P)

            // 4.1.5 港口操作
            public GRBVar[,,] B_ipt_l { get; set; }     // 装载状态 (I×P×T)
            public GRBVar[,,] B_ipt_d { get; set; }     // 卸载状态 (I×P×T)

            // 4.1.6 速度选择
            public GRBVar[,,,] O_vikp_r1 { get; set; } // 出航速度 (V×I×K×P)
            public GRBVar[,,,] O_vikp_r2 { get; set; } // 返航速度 (V×I×K×P)

            // 4.1.7 辅助变量
            public GRBVar[,,] M_ipt_l { get; set; }     // 线性化变量 (I×P×T)
            public GRBVar[,,] M_ipt_d { get; set; }     // 线性化变量 (I×P×T)

            // 4.1.3 时间相关变量
            public GRBVar[,] T_ip_s { get; set; }       // 任务开始时间 (I×P)
            public GRBVar[,] T_ip_w1 { get; set; }      // 装货等待时间 (I×P)
            public GRBVar[,] T_ip_w2 { get; set; }      // 卸货等待时间 (I×P)
        }

        // 模型参数封装类
        ////public class ModelParameters
        ////{
        ////    public List<string> Vessels { get; set; } = new List<string>();
        ////    public List<string> Tasks { get; set; } = new List<string>();
        ////    public List<string> SpeedOptions { get; set; } = new List<string>();

        ////    // 成本参数
        ////    public Dictionary<string, double> PlanCosts { get; set; } = new Dictionary<string, double>();
        ////    public Dictionary<string, double> PipelineCosts { get; set; } = new Dictionary<string, double>();

        ////    // 时间参数
        ////    public Dictionary<string, double> VesselAvailability { get; set; } = new Dictionary<string, double>();
        ////}

        public DirectGurobiSolver()
        {
            _env = new GRBEnv("lng_mirp.log");
            _model = new GRBModel(_env);
           // _params = parameters;
            InitializeVariables();
            BuildModel();
        }

        private void InitializeVariables()
        {// 获取各维度的数量
            int numVessels = Doc.Param.VesselCount;
            int numTasks = Doc.Param.MissionCount;
           // int numPlans = Doc.Param.PlanCosts.Count;
            int numSpeeds = Doc.Param.SpeedCount;
            int numTimeSlots = 24 * 30; // 示例：假设30天，每小时一个时段

            // 初始化基础变量
            _vars.X_p = _model.AddVars(VesselCount, GRB.BINARY);
            _vars.Gamma_i = _model.AddVars(numTasks, GRB.BINARY);

            // 三维变量初始化（I×I×P）
            _vars.TildeX_ijp = new GRBVar[numTasks, numTasks, numPlans];
            for (int i = 0; i < numTasks; i++)
                for (int j = 0; j < numTasks; j++)
                    for (int p = 0; p < numPlans; p++)
                        _vars.TildeX_ijp[i, j, p] = _model.AddVar(0, 1, 0, GRB.BINARY,
                            $"tildeX_{i}_{j}_{p}");

            // 二维船舶分配 (V×P)
            _vars.S_vp = _model.AddVars(numVessels, numPlans, GRB.BINARY);

            // 任务包含关系 (I×P)
            _vars.A_ip = _model.AddVars(numTasks, numPlans, GRB.BINARY);

            // 三维辅助变量 (I×V×P)
            _vars.TildeA_ivp = new GRBVar[numTasks, numVessels, numPlans];
            for (int i = 0; i < numTasks; i++)
                for (int v = 0; v < numVessels; v++)
                    for (int p = 0; p < numPlans; p++)
                        _vars.TildeA_ivp[i, v, p] = _model.AddVar(0, 1, 0, GRB.BINARY,
                            $"tildeA_{i}_{v}_{p}");

            // 港口操作状态变量 (I×P×T)
            _vars.B_ipt_l = new GRBVar[numTasks, numPlans, numTimeSlots];
            _vars.B_ipt_d = new GRBVar[numTasks, numPlans, numTimeSlots];
            for (int i = 0; i < numTasks; i++)
                for (int p = 0; p < numPlans; p++)
                    for (int t = 0; t < numTimeSlots; t++)
                    {
                        _vars.B_ipt_l[i, p, t] = _model.AddVar(0, 1, 0, GRB.BINARY,
                            $"B_l_{i}_{p}_{t}");
                        _vars.B_ipt_d[i, p, t] = _model.AddVar(0, 1, 0, GRB.BINARY,
                            $"B_d_{i}_{p}_{t}");
                    }

            // 四维速度选择 (V×I×K×P)
            _vars.O_vikp_r1 = new GRBVar[numVessels, numTasks, numSpeeds, numPlans];
            _vars.O_vikp_r2 = new GRBVar[numVessels, numTasks, numSpeeds, numPlans];
            for (int v = 0; v < numVessels; v++)
                for (int i = 0; i < numTasks; i++)
                    for (int k = 0; k < numSpeeds; k++)
                        for (int p = 0; p < numPlans; p++)
                        {
                            _vars.O_vikp_r1[v, i, k, p] = _model.AddVar(0, 1, 0, GRB.BINARY,
                                $"O_r1_{v}_{i}_{k}_{p}");
                            _vars.O_vikp_r2[v, i, k, p] = _model.AddVar(0, 1, 0, GRB.BINARY,
                                $"O_r2_{v}_{i}_{k}_{p}");
                        }

            // 时间相关连续变量
            _vars.T_ip_s = _model.AddVars(numTasks, numPlans, GRB.CONTINUOUS);
            _vars.T_ip_w1 = _model.AddVars(numTasks, numPlans, GRB.CONTINUOUS);
            _vars.T_ip_w2 = _model.AddVars(numTasks, numPlans, GRB.CONTINUOUS);
        }

        private void BuildModel()
        {
            SetObjective();
            AddSchedulingFlowConstraints();
            AddTemporalConstraints();
            //AddPortOperationConstraints();
            //AddVesselAssignmentConstraints();
            //AddSpeedSelectionConstraints();
        }

        private void SetObjective()
        {
            GRBLinExpr objective = new GRBLinExpr();

            // 调度计划成本
            foreach (var vessel in Doc.Param.Vessels)
            {
                int p = _model.GetVarByName($"X_{plan.Key}").Index;
                objective.AddTerm(plan.Value, _model.GetVarByName($"X_{vessel.ID}"));
            }

            // 管道运输成本
            foreach (var task in _params.PipelineCosts)
            {
                int i = _model.GetVarByName($"Gamma_{task.Key}").Index;
                objective.AddTerm(task.Value, _model.GetVarByName($"Gamma_{task.Key}"));
            }

            _model.SetObjective(objective, GRB.MINIMIZE);
        }

        private void AddSchedulingFlowConstraints()
        {
            // 实现调度计划流约束 (A1-A4)
            foreach (var plan in _params.PlanCosts.Keys)
            {
                // 约束A1：每个计划必须从虚拟任务0开始
                GRBLinExpr startFlow = new GRBLinExpr();



                // ... 添加具体约束项
                _model.AddConstr(startFlow == 1.0, $"A1_{plan}");

                // 约束A2：每个计划必须结束于虚拟任务e
                GRBLinExpr endFlow = new GRBLinExpr();
                // ... 添加具体约束项
                _model.AddConstr(endFlow == 1.0, $"A2_{plan}");

                // 约束A3：流守恒
                foreach (var task in Doc.Param.Missions)
                {
                    GRBLinExpr flowBalance = new GRBLinExpr();
                    // ... 添加流入流出平衡计算
                    _model.AddConstr(flowBalance == 0.0, $"A3_{task}_{plan}");
                }
            }
        }

        private void AddTemporalConstraints()
        {
            // 实现时间相关约束 (B1-B5)
            foreach (var vessel in _params.Vessels)
            {
                foreach (var plan in _params.PlanCosts.Keys)
                {
                    GRBLinExpr availability = new GRBLinExpr();
                    // ... 添加船舶可用时间约束
                    _model.AddConstr(availability >= _params.VesselAvailability[vessel], $"B2_{vessel}_{plan}");
                }
            }
        }

        // 其他约束添加方法类似，限于篇幅未完全展开...

        public void Solve(int timeLimit = 3600)
        {
            _model.Parameters.TimeLimit = timeLimit;
            _model.Optimize();
        }

        public Dictionary<string, double> GetSolution()
        {
            var solution = new Dictionary<string, double>();

            foreach (GRBVar var in _model.GetVars())
            {
                if (var.VarName.StartsWith("X_") || var.VarName.StartsWith("Gamma_"))
                {
                    solution.Add(var.VarName, var.X);
                }
            }
            return solution;
        }

        public void Dispose()
        {
            _model?.Dispose();
            _env?.Dispose();
        }
    }

    // 辅助扩展方法类
    internal static class ModelExtensions
    {
        public static GRBVar CreateBinaryVar(this GRBModel model, string name)
        {
            return model.AddVar(0.0, 1.0, 0.0, GRB.BINARY, name);
        }

        public static GRBVar CreateContinuousVar(this GRBModel model, string name)
        {
            return model.AddVar(0.0, GRB.INFINITY, 0.0, GRB.CONTINUOUS, name);
        }
    }
}
}
