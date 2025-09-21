using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Threading;
using System.Data;
using BnB.BnB ;
using Gurobi;
using Doc;
using DPforPriceProblem.DPForGC;

//to do fix
namespace BnB.BnBGc
{
    /// <summary>
    /// 分支定价算法的求解核心，使用gurobi求解
    /// </summary>
    public class BnBGCCore : GrbCore
    {
        /// <summary>
        /// 大M
        /// </summary>
        public const double M = 1000000;

        public bool ColumnGeneratingSwitch = true;
        /// <summary>
        /// 禁忌列
        /// </summary>
        public List<string> TabuList = new List<string>();


        #region 列生成用的成员
        /// <summary>
        /// 列
        /// </summary>
        protected List<GRBColumn> columns = new List<GRBColumn>();
        
        /// <summary>
        /// pattern，每个变量代表的系数串
        /// </summary>
        protected List<String> pattern = new List<string>();


        public List<Plan41Vessel> plans = new List<Plan41Vessel>();

        /// <summary>
        /// 被最终选择的那些个计划
        /// </summary>
        public List<String> ChoosenPattern = new List<string>();
        public List<String> ChoosenPattern2 = new List<string>();

        /// <summary>
        /// 被最终选择的那些个计划
        /// </summary>
        public List<Plan41Vessel> ChoosenPlans = new List<Plan41Vessel>();

        /// <summary>
        /// 只读方法
        /// </summary>
        /// <param name="idx"></param>
        /// <returns></returns>
        public String PatternString(int idx) {
            return pattern[idx];
        }
        
        /// <summary>
        /// 在目标函数中的系数
        /// </summary>
        protected List<int> Coeffs;

        /// <summary>
        /// 变量个数
        /// </summary>
        protected int valCount;

        #endregion

        /// <summary>
        /// 目标值变化序列
        /// </summary>
        public List<double> objvalues = new List<double>();

        /// <summary>
        /// 目标函数
        /// </summary>
        protected GRBExpr RollsUsed;

        protected GCConstraintInfo[] STs1m; //任务
        protected GCConstraintInfo[] STs2v; //船舶
        protected GCConstraintInfo[] STs3p; //靠泊
        protected GCConstraintInfo[] STs4lb; //装货靠泊


        /// <summary>
        /// 输出数据用dataset
        /// </summary>
        public DataSet OutputDataSet = new DataSet();

        public GRBVar[] ems;

        /// <summary>
        /// 初始化
        /// </summary>
        public virtual void init(BnBGCTree tree)
        {
            //实例化cplex对象
            model = new GRBModel(new GRBEnv());
            valCount = 0;

            //目标函数
            RollsUsed = model.GetObjective();

            model.SetObjective(RollsUsed,(int)tree.OprType);

            //约束条件，各个任务必须要完成
            STs1m = new GCConstraintInfo[Param.MissionCount];

            for (int f = 0; f < Param.MissionCount; f++)
            {
                string name = "s.t.1M" + f.ToString();
                STs1m[f] = new GCConstraintInfo();
                STs1m[f].Model = this.model;
                STs1m[f].Name = name;
                STs1m[f].LB = 1;
                STs1m[f].AddToModel();
            }

            //约束条件，每条船只有一个
            STs2v = new GCConstraintInfo[Param.VesselCount];
            for (int f = 0; f < Param.VesselCount; f++)
            {
                string name = "s.t.2V" + f.ToString();
                STs2v[f] = new GCConstraintInfo();
                STs2v[f].Model = this.model;
                STs2v[f].Name = name;
                STs2v[f].UB = 1;
                STs2v[f].AddToModel();
            }


            //约束条件，不能同时靠泊
            STs3p = new GCConstraintInfo[Param.PortCount * Param.HorizonLength];

            //约束条件中，不能同时停靠
            for (int f = 0; f < Param.PortCount * Param.HorizonLength; f++)
            {
                string name = "s.t.3P" + f.ToString();
                STs3p[f] = new GCConstraintInfo();
                STs3p[f].Model = this.model;
                STs3p[f].Name = name;
                STs3p[f].UB = Doc.Param.Ports[f / Param.HorizonLength].BerthCount;
                STs3p[f].AddToModel();
            }

            STs4lb = new GCConstraintInfo[Param.HorizonLength];

            //约束条件中，装货港不能同时停靠
            for (int f = 0; f < Param.HorizonLength; f++)
            {
                string name = "s.t.4lb" + f.ToString();
                STs4lb[f] = new GCConstraintInfo();
                STs4lb[f].Model = this.model;
                STs4lb[f].Name = name;
                STs4lb[f].UB = Doc.Param.LoadBerthCount;
                STs4lb[f].AddToModel();
            }

            //补偿方案
            ems = model.AddVars(Param.MissionCount, GRB.CONTINUOUS);
            

            //加入初始补偿方案……
            for (int f = 0; f < Param.MissionCount; f++)
            {
                ems[f].VarName = "ems" + f.ToString();
                //ems[f].Obj = M;
                ems[f].Obj = Param.Missions[f].EM_PRICE;
                model.ChgCoeff(STs1m[f].Const, ems[f], 1);

                model.Write("d://test.lp");
                //空的pattern
                pattern.Add("em" + f.ToString());
                plans.Add(new PartialPlan(1));
            }

            DecisionVals.AddRange(ems);
            model.Update();

            valCount = 0;
        }

        /// <summary>
        /// 主函数,开始计算
        /// </summary>
        public void Solve()
        {
            List<Plan41Vessel> tmpplans;
            do
            {
                //求解模型
                model.Optimize();
                model.Write("d://testsmall.lp");

                //根据对偶价格求子问题
                tmpplans = GetBestSubSolution();

                //记录每次结果
                //RecordResult();

                //如果所有的列，都不能将目标函数值进一步朝优化方向推进
                //即影子价格均大于等于0（最小化优化）
                //则，可以停止了
                if (tmpplans.Count == 0 || tmpplans[0].ReducedPrice >= -0.01) // todo fix RP>=-0.001 
                {
                    //结束了
                    //记录优化结果
                    ObjValue = model.ObjVal;
                    //记录各决策变量值
                    valValues = (from val in DecisionVals select val.X).ToList();
                    break;
                }
                //否则，加入新的列
                LoadNewColumn(tmpplans);
                //todo 弄出来一个bellman的接口
            } while (tmpplans.Count > 0 && tmpplans[0].ReducedPrice < 0);
            
            //记录结果
            RecordResult();

        }

        /// <summary>
        /// /根据对偶价格求子问题
        /// </summary>
        /// <returns></returns>
        protected virtual List<Plan41Vessel> GetBestSubSolution()
        {
            List<Plan41Vessel> tmp = new List<Plan41Vessel>();
            //Plan41Vessel thisBS = new Plan41Vessel();

            //取各depot点对应的对偶价格
            List<double> price1m = (from c1m in STs1m select c1m.Const.Pi).ToList();
            List<double> price2v = (from c2v in STs2v select c2v.Const.Pi).ToList();
            List<double> price3p = (from c3p in STs3p select c3p.Const.Pi).ToList();
            List<double> price4lb = (from c4p in STs4lb select c4p.Const.Pi).ToList();

            //更新对偶价格
            Doc.Param.DP4Missions = price1m;
            Doc.Param.DP4Vessels  = price2v;
            Doc.Param.DP4Ports = price3p;
            Doc.Param.DP4LoadPort = price4lb;

            Doc.Tools.swp1.Stop();
            Doc.Tools.swp2.Start();


            ////多线程切入：start
            //List<EventWaitHandle> waits = new List<EventWaitHandle>();
            //List<List<Plan41Vessel>> multitmp = new List<List<Plan41Vessel>>();

            //ManualResetEvent handler;
            //Tuple<Doc.Vessel, List<Plan41Vessel>, ManualResetEvent> param;
            //Thread td;

            ////TODO：穿插排列改成分块，可能会有显著的速度差异

            //waits.Clear();
            //for (int i = 0; i * 4 < Doc.Param.VesselCount; i++)
            //{


            //    //0
            //    multitmp.Add(new List<Plan41Vessel>());

            //    //手动控制器
            //    handler = new ManualResetEvent(false);
            //    waits.Add(handler);

            //    //参数
            //    param = new Tuple<Doc.Vessel, List<Plan41Vessel>, ManualResetEvent>(Doc.Param.Vessels[i * 4], multitmp[i * 4], handler);

            //    //多线程对象
            //    td = new Thread(new ParameterizedThreadStart(mutithreadDP));

            //    //线程启动
            //    td.Start(param);

            //    //1
            //    if (i * 4 + 1 < Doc.Param.VesselCount)
            //    {
            //        multitmp.Add(new List<Plan41Vessel>());
            //        //手动控制器
            //        handler = new ManualResetEvent(false);
            //        waits.Add(handler);

            //        //参数
            //        param = new Tuple<Doc.Vessel, List<Plan41Vessel>, ManualResetEvent>(Doc.Param.Vessels[i * 4 + 1], multitmp[i * 4 + 1], handler);

            //        //多线程对象
            //        td = new Thread(new ParameterizedThreadStart(mutithreadDP));
            //        //线程启动
            //        td.Start(param);
            //    }

            //    //2
            //    if (i * 4 + 2 < Doc.Param.VesselCount)
            //    {

            //        multitmp.Add(new List<Plan41Vessel>());
            //        //手动控制器
            //        handler = new ManualResetEvent(false);
            //        waits.Add(handler);

            //        //参数
            //        param = new Tuple<Doc.Vessel, List<Plan41Vessel>, ManualResetEvent>(Doc.Param.Vessels[i * 4 + 2], multitmp[i * 4 + 2], handler);

            //        //多线程对象
            //        td = new Thread(new ParameterizedThreadStart(mutithreadDP));

            //        //线程启动
            //        td.Start(param);
            //    }
            //    //3
            //    if (i * 4 + 3 < Doc.Param.VesselCount)
            //    {

            //        multitmp.Add(new List<Plan41Vessel>());
            //        //手动控制器
            //        handler = new ManualResetEvent(false);
            //        waits.Add(handler);

            //        //参数
            //        param = new Tuple<Doc.Vessel, List<Plan41Vessel>, ManualResetEvent>(Doc.Param.Vessels[i * 4 + 3], multitmp[i * 4 + 3], handler);

            //        //多线程对象
            //        td = new Thread(new ParameterizedThreadStart(mutithreadDP));
            //        //线程启动
            //        td.Start(param);
            //    }
            //}
            //WaitHandle.WaitAll(waits.ToArray());

            //for (int i = 0; i * 4 < Doc.Param.VesselCount; i++)
            //{
            //    if ((i + 1) * 4 < Doc.Param.VesselCount)
            //    {
            //        tmp.AddRange(multitmp[i * 4]);
            //        tmp.AddRange(multitmp[i * 4 + 1]);
            //        tmp.AddRange(multitmp[i * 4 + 2]);
            //        tmp.AddRange(multitmp[i * 4 + 3]);

            //    }
            //    else
            //    {
            //        tmp.AddRange(multitmp[i * 4]);
            //        if (i * 4 + 1 < Doc.Param.VesselCount)
            //        {
            //            tmp.AddRange(multitmp[i * 4 + 1]);
            //        }
            //        if (i * 4 + 2 < Doc.Param.VesselCount)
            //        {
            //            tmp.AddRange(multitmp[i * 4 + 2]);
            //        }
            //        if (i * 4 + 3 < Doc.Param.VesselCount)
            //        {
            //            tmp.AddRange(multitmp[i * 4 + 3]);
            //        }
            //    }
            //}
            ////多线程切入：End


            //多线程化开始
            //出于效率考虑，将此处多线程化，提升搜索速度。
            //2025/1/16 因为看不懂多线程化的代码，先用单线程的跑结果
            //以下代码被转移到 mutithreadDP(object obj) 中。
            for (int i = 0; i < Doc.Param.VesselCount; i++)
            {
                DPtree tree = new DPtree();
                tree.vessel = Doc.Param.Vessels[i];
                tree.GetRoot();
                tree.Iterate();

                List<DPNode> nodes = (from node in tree.NegitiveNodes
                                      where !TabuList.Contains(node.getMatchString())
                                      select node).ToList();

                tree.NegitiveNodes = nodes;

                tmp.AddRange(from node in nodes
                             select (Plan41Vessel)node.partialPlan);
            }
            //多线程化结束

            tmp = (from p in tmp
                orderby p.ReducedPrice ascending
                select p).ToList();

            Doc.Tools.swp1.Start();
            Doc.Tools.swp2.Stop();

            return tmp;
        }
        

        /// <summary>
        /// 装入新的列
        /// </summary>
        /// <param name="BS"></param>
        protected void LoadNewColumn(List<Plan41Vessel> BS)
        {
            for (int i = 0; i < BS.Count; i++)
            {

                //计数器+1（主要用来给新加入的决策变量起名字）
                valCount++;

                GRBVar tmpX = model.AddVar(0, double.MaxValue, BS[i].TotalCost, GRB.CONTINUOUS, "X"+ valCount.ToString());

                //const1m
                for (int f = 0; f < Param.MissionCount; f++)
                {
                    STs1m[f].AddColumn(tmpX, BS[i].IfServeMission[f]);
                }
                //const2v
                for (int f = 0; f < Param.VesselCount; f++)
                {
                    STs2v[f].AddColumn(tmpX, BS[i].IfUseVessel[f]);
                }
                //const3p
                for (int f = 0; f < Param.PortCount * Param.HorizonLength; f++)
                {
                    STs3p[f].AddColumn(tmpX, BS[i].IfBerthing[f]);
                }
                //const4lb
                for (int f = 0; f < Param.HorizonLength; f++)
                {
                    STs4lb[f].AddColumn(tmpX, BS[i].IfLoadBerthing[f]);
                }

                this.DecisionVals.Add(tmpX);
                
                this.pattern.Add(BS[i].ToString());
                    

                this.plans.Add(BS[i]);
            }
        }


        public virtual void convertToMIP(BnBGCTree tree)
        {
            //记录所有信息pattern ,pres 

            //reset
            //实例化gurobi对象
            GRBModel Mipmodel = new GRBModel(new GRBEnv());

            //CPMip.SetParam(Cplex.Param.RootAlgorithm, Cplex.Algorithm.MIP);
            //约束条件，各个任务必须要完成
            STs1m = new GCConstraintInfo[Param.MissionCount];

            for (int f = 0; f < Param.MissionCount; f++)
            {
                string name = "s.t.1M" + f.ToString();
                STs1m[f] = new GCConstraintInfo();
                STs1m[f].Model = Mipmodel;
                STs1m[f].Name = name;
                STs1m[f].LB = 1;
                STs1m[f].AddToModel();
            }

            //约束条件，每条船只有一个
            STs2v = new GCConstraintInfo[Param.VesselCount];
            for (int f = 0; f < Param.VesselCount; f++)
            {
                string name = "s.t.2V" + f.ToString();
                STs2v[f] = new GCConstraintInfo();
                STs2v[f].Model = Mipmodel;
                STs2v[f].Name = name;
                STs2v[f].UB = 1;
                STs2v[f].AddToModel();
            }




            //约束条件，不能同时靠泊
            STs3p = new GCConstraintInfo[Param.PortCount * Param.HorizonLength];

            //约束条件中，不能同时停靠
            for (int f = 0; f < Param.PortCount * Param.HorizonLength; f++)
            {
                string name = "s.t.3P" + f.ToString();
                STs3p[f] = new GCConstraintInfo();
                STs3p[f].Model = Mipmodel;
                STs3p[f].Name = name;

                //泊位数限制
                STs3p[f].UB = Doc.Param.Ports[f / Param.HorizonLength].BerthCount;
                //STs3p[f].UB = 1;

                STs3p[f].AddToModel();
            }
            this.DecisionVals.Clear();

            //补偿方案
            ems = Mipmodel.AddVars(Param.MissionCount, GRB.BINARY);

            //加入初始补偿方案……
            for (int f = 0; f < Param.MissionCount; f++)
            {
                ems[f].VarName = "ems" + f.ToString();
                //ems[f].Obj = M;
                ems[f].Obj = Param.Missions[f].EM_PRICE;
                Mipmodel.ChgCoeff(STs1m[f].Const, ems[f], 1);

                //空的pattern
                pattern.Add("em" + f.ToString());
            }

            DecisionVals.AddRange(ems);


            for (int i = 0; i < valCount; i++)
            {

                GRBVar tmpX = Mipmodel.AddVar(0, double.MaxValue, plans[i].TotalCost, GRB.BINARY, "X" + i.ToString());

                //const1m
                for (int f = 0; f < Param.MissionCount; f++)
                {
                    STs1m[f].AddColumn(tmpX, plans[i].IfServeMission[f]);
                }
                //const2v
                for (int f = 0; f < Param.VesselCount; f++)
                {
                    STs2v[f].AddColumn(tmpX, plans[i].IfUseVessel[f]);
                }
                //const3p
                for (int f = 0; f < Param.PortCount * Param.HorizonLength; f++)
                {
                    STs3p[f].AddColumn(tmpX, plans[i].IfBerthing[f]);
                }


                this.DecisionVals.Add(tmpX);
            }

            // CPMip.ExportModel("e://MipModelOutput.lp");
            Mipmodel.Optimize();

            //结束了
            //记录优化结果
            ObjValue = Mipmodel.ObjVal;

            //记录各决策变量值
            valValues = (from val in DecisionVals select val.X).ToList();

            //RecordResult();
            // RecordResultMip(CPMip.GetValues(NumVars.ToArray()));

        }

        /// <summary>
        /// 记录那些被选上了
        /// </summary>
        protected void RecordResult()
        {
            ChoosenPlans.Clear();
            ChoosenPattern.Clear();
            ChoosenPattern2.Clear();

            for (int i = 0; i < this.valValues.Count; i++)
            {
                if (this.valValues[i] ==1)
                {
                    ChoosenPlans.Add(this.plans[i]);
                    ChoosenPattern.Add(this.pattern[i]);
                    ChoosenPattern2.Add(this.plans[i].ToPattern2());
                }
            }
        }
    }
}
