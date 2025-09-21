using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BnB.BnBGc;
using System.Data;
using BnB.BnB;
using Gurobi;
using Doc;
using DPforPriceProblem.DPForGC;
using DPforPriceProblem.DPForEnum;

namespace BnB.BnBEnum
{
    /// <summary>
    /// 
    /// </summary>
    public class BnBEnumCore : GrbCore
    {
        /// <summary>
        /// 大M
        /// </summary>
        public const double M = 1000000;
        
        #region 列生成用的成员
        /// <summary>
        /// 列
        /// </summary>
        protected List<GRBColumn> columns = new List<GRBColumn>();
        
        /// <summary>
        /// 在目标函数中的系数
        /// </summary>
        protected List<int> Coeffs;

        #endregion

        /// <summary>
        /// 变量个数
        /// </summary>
        protected int valCount;

        /// <summary>
        /// 模型的解值
        /// </summary>
        public double value;

        /// <summary>
        /// 模型的解
        /// </summary>
        public double[] Values;

        /// <summary>
        /// 目标值变化序列
        /// </summary>
        public List<double> objvalues = new List<double>();

        /// <summary>
        /// 目标函数
        /// </summary>
        protected GRBExpr RollsUsed;

        protected GCConstraintInfo[] STs1m;
        protected GCConstraintInfo[] STs2v;
        protected GCConstraintInfo[] STs3p;


        ///// <summary>
        ///// 输出数据用dataset
        ///// </summary>
        //public DataSet OutputDataSet = new DataSet();

        /// <summary>
        /// 开始计算
        /// </summary>
        public virtual void Compute()
        {
            //组装模型约束
            init();
            //组装枚举出来的列然后求解
            Solve();
            value = model.ObjVal;
            Values = (from var in DecisionVals select var.X).ToArray();
        }


        /// <summary>
        /// 初始化
        /// </summary>
        public virtual void init()
        {
            //实例化cplex对象
            model = new GRBModel(new GRBEnv());
            valCount = 0;

            //目标函数
            RollsUsed = model.GetObjective();

            model.SetObjective(RollsUsed, GRB.MINIMIZE);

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
                STs3p[f].UB = 1;
                STs3p[f].AddToModel();
            }

            //补偿方案
            GRBVar[] ems = model.AddVars(Param.MissionCount, GRB.BINARY);

            //加入初始补偿方案……
            for (int f = 0; f < Param.MissionCount; f++)
            {
                ems[f].VarName = "ems" + f.ToString();
                ems[f].Obj = M;
                model.ChgCoeff(STs1m[f].Const, ems[f], 1);
                
            }

            this.DecisionVals.AddRange(ems);
            
            model.Update();

            valCount = 0;
        }

        /// <summary>
        /// 主函数,开始计算
        /// </summary>
        public void Solve()
        {
            List<ExtendingPlan> plans;
            
            //枚举生成所有列
            plans = GetBestSubSolution();

            //加入到模型
            LoadNewColumn(plans);

            //求解模型
            model.Optimize();
            //model.Write("d://enumTest.lp");
            //记录优化结果
            ObjValue = model.ObjVal;

            //记录各决策变量值
            valValues = (from val in DecisionVals select val.X).ToList();

            //debug yong
            
            //List<int> indexes = new List<int>();
            //for (int i = 0; i < valValues.Count; i++)
            //{
            //    if (valValues[i] >= 0.99)
            //    {
            //        indexes.Add(i);
            //    }
            //}
            
        }

        /// <summary>
        /// /根据对偶价格求子问题
        /// </summary>
        /// <returns></returns>
        protected virtual List<ExtendingPlan> GetBestSubSolution()
        {
            List<ExtendingPlan> tmp = new List<ExtendingPlan>();
            ExtendingPlan thisBS = new ExtendingPlan();

            Doc.Tools.swp1.Stop();
            Doc.Tools.swp2.Start();
            for (int i = 0; i < Doc.Param.VesselCount; i++)
            {
                ETree  tree = new ETree();
                tree.vessel = Doc.Param.Vessels[i];
                tree.GetRoot();
                tree.Iterate();

                tmp.AddRange(from node in tree.CompleteNodes
                             select node.partialPlan);
            }
            Doc.Tools.swp1.Start();
            Doc.Tools.swp2.Stop();

            return tmp;
        }

        /// <summary>
        /// 装入新的列
        /// </summary>
        /// <param name="BS"></param>
        protected void LoadNewColumn(List<ExtendingPlan> BS)
        {
            for (int i = 0; i < BS.Count; i++)
            {
                //计数器+1（主要用来给新加入的决策变量起名字）
                valCount++;

                GRBVar tmpX = model.AddVar(0, double.MaxValue, BS[i].TotalCost, GRB.BINARY, "X" + valCount.ToString());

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
                
                this.DecisionVals.Add(tmpX);
            }
        }

    }
}
