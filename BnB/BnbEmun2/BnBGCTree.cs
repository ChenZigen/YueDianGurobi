using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Threading.Tasks;
using BnB.BnB;
using Gurobi;

namespace BnB.BnBEmun2
{
    public class BnBGCTree : BnB.BnBTree
    {
        // public DataSet OutputDataSet = new DataSet();

        /// <summary>
        /// 求解核心
        /// </summary>
        protected BnBGCCore _core;

        /// <summary>
        /// 访问求解核心的属性
        /// </summary>
        public virtual BnBGCCore Core { get { return _core; } }

        //计算性能
        System.Diagnostics.Stopwatch sw = new System.Diagnostics.Stopwatch();

        /// <summary>
        /// 根节点
        /// </summary>
        new BnBGCNode Root;


        /// <summary>
        /// 构造函数，默认Min;
        /// </summary>
        public BnBGCTree()
        {
            this.OprType = OptimizeType.Min;
            
            //DataTable tmpDT = new DataTable();
            //tmpDT.Columns.Add("branch", typeof(String));
            //tmpDT.Columns.Add("values", typeof(String));
            //tmpDT.Columns.Add("cut", typeof(Boolean));
            //tmpDT.Columns.Add("value", typeof(double));
            //tmpDT.Columns.Add("int", typeof(Boolean));
            //OutputDataSet.Tables.Add(tmpDT);

            //DataTable tmpDT2 = new DataTable();
            //tmpDT2.Columns.Add("Route", typeof(String));
            //tmpDT2.Columns.Add("Cost", typeof(String));
            //OutputDataSet.Tables.Add(tmpDT2);
        }

        /// <summary>
        /// 制造根节点
        /// </summary>
        public override void GetRoot()
        {
            LoadBasemodel();

            Root = new BnBGCNode(this);
            Root.Cal();

            if (((BnBGCNode)Root).Feasible == false)
            {
                throw ((BnBGCNode)Root).excpt;
            }

            initBound();

            inQueue(new List<BaseLayer.Node>() { Root });
        }

        /// <summary>
        /// 装入基准列
        /// </summary>
        protected override void LoadBasemodel()
        {
            _core = (BnBGCCore)CreateComputeCore();
            Core.init(this);
        }



        protected override GrbCore CreateComputeCore()
        {
            return new BnBGCCore();
        }
        protected override void CompareConsts(List<ConstraintInfo> BranchCons)
        {
            base.CompareConsts(BranchCons);
        }

        protected override void ClearAddedConst()
        {
            for (int i = 0; i < ConstToDelete.Count; i++)
            {
                Core.model.Remove(ConstToDelete[i].Const);
                if (ConstToDelete[i].MatchStringForTabu  != null)
                {
                    Core.TabuList.Remove(ConstToDelete[i].MatchStringForTabu);
                }

            }
            ConstToDelete.Clear();
        }

        protected override void AddinConsts()
        {
            for (int i = 0; i < ConstToAdd.Count; i++)
            {
                ConstToAdd[i].Const = Core.model.AddConstr(ConstToAdd[i].TempConst, ConstToAdd[i].Name);

                if (ConstToAdd[i].MatchStringForTabu != null)
                {
                    Core.TabuList.Add(ConstToAdd[i].MatchStringForTabu);
                }
            }
            AddedConstraints.AddRange(ConstToAdd);
            ConstToAdd.Clear();
        }

        protected override BaseLayer.Node outQueue()
        {
            BnBGCNode node = (BnBGCNode)base.outQueue();
            //node.recordBranch();
            return node;
        }

        protected override void deleteBranchFromQueue(int i)
        {
            BnBGCNode node = (BnBGCNode)queue[i];
            node.Feasible = false;
            //node.recordBranch();
            base.deleteBranchFromQueue(i);
        }


        public override void Iterate()
        {
            BaseLayer.Node currentNode;
            while (this.queue.Count > 0)
            {
                currentNode = outQueue();
                currentNode.MakeChildren();
                inQueue(currentNode.Children);
                sw.Stop();
                TimeSpan ComputeTime = sw.Elapsed; //代码运行时间
                sw.Start();
                if (ComputeTime.TotalMinutes > 360)
                {
                    if (Core.OutputDataSet.Tables.Count > 0)
                    {
                        break;
                    }
                    else if (Core.ColumnGeneratingSwitch)
                    {
                        Core.ColumnGeneratingSwitch = false;
                        Core.convertToMIP(this);
                        break;

                    }
                }
            }
        }

        protected override void updateBound(BnBNode node)
        {
            
            //List<int> indexes = new List<int>();
            //List<Doc.Plan41Vessel> oneplans = new List<Doc.Plan41Vessel>();
            //List<double> valuesssss = new List<double>();
            //for (int i = 0; i < Core.DecisionVals .Count; i++)
            //{
            //    valuesssss.Add(Core.DecisionVals[i].X);
            //    if (Core.DecisionVals[i].X >= 0.99)
            //    {
            //        indexes.Add(i);
            //        if(i >= Doc.Param.MissionCount) { 
            //        oneplans.Add(Core.plans[i- Doc.Param.MissionCount]);
            //        }
            //        else
            //        {
            //            oneplans.Add(null);

            //        }
            //    }
            //}

            //List<Doc.Plan41Vessel> backupplans = new List<Doc.Plan41Vessel>();
            //for (int i =0; i < Core.plans.Count; i++)
            //{
            //    if (Core.plans[i].vessel.ID ==0 
            //        && Core.plans[i].ServeOrder.Count ==2
            //        && Core.plans[i].ServeOrder[0].ID == 0
            //        && Core.plans[i].ServeOrder[1].ID == 2)
            //    {
            //        backupplans.Add(Core.plans[i]);
            //    }
            //}

            /*
            DataTable tmpTB = new DataTable();
            DataColumn tmpdc;
            tmpdc = new DataColumn();
            tmpdc.ColumnName = "plan";
            tmpdc.Caption = "方案";
            tmpTB.Columns.Add(tmpdc);
            tmpdc = new DataColumn();
            tmpdc.ColumnName = "vost";
            tmpdc.Caption = "成本";
            tmpTB.Columns.Add(tmpdc);
            tmpdc = new DataColumn();
            tmpdc.ColumnName = "vesselid";
            tmpdc.Caption = "船舶ID";
            tmpTB.Columns.Add(tmpdc);
            tmpdc = new DataColumn();
            tmpdc.ColumnName = "vesselname";
            tmpdc.Caption = "船舶名称";
            tmpTB.Columns.Add(tmpdc);
            tmpdc = new DataColumn();
            tmpdc.ColumnName = "voyage";
            tmpdc.Caption = "航次";
            tmpTB.Columns.Add(tmpdc);
            tmpdc = new DataColumn();
            tmpdc.ColumnName = "missionid";
            tmpdc.Caption = "执行任务ID";
            tmpTB.Columns.Add(tmpdc);
            tmpdc = new DataColumn();
            tmpdc.ColumnName = "WT1";
            tmpdc.Caption = "WT1";
            tmpTB.Columns.Add(tmpdc);
            tmpdc = new DataColumn();
            tmpdc.ColumnName = "WT2";
            tmpdc.Caption = "WT2";
            tmpTB.Columns.Add(tmpdc);

            DataRow drtmp;

            for (int i = 0; i < oneplans.Count; i++)
            {
                for (int j = 0; j < oneplans[i].ServeOrder.Count; j++)
                {
                    drtmp = tmpTB.NewRow();
                    if (j == 0)
                    {
                        drtmp[0] = i;
                        drtmp[1] = oneplans[i].TotalCost;
                        drtmp[2] = oneplans[i].vessel.ID;
                        drtmp[3] = oneplans[i].vessel.Name;
                    }
                    drtmp[4] = j + 1;
                    drtmp[5] = oneplans[i].ServeOrder[j].ID;
                    drtmp[6] = oneplans[i].PickupWait[j];
                    drtmp[7] = oneplans[i].DeliverWait[j];

                    tmpTB.Rows.Add(drtmp);
                }
            }




    */



            base.updateBound(node);
            //node.Cal();
            
            Core.objvalues.Add(node.value);

            //Core.OutputDataSet.Tables.Clear();
            //Core.RecordResult();

            ((BnBGCNode)BoundNode).emsValues = (from em in Core.ems select em.X).ToArray();
        }

        /// <summary>
        /// debug 用，待删
        /// </summary>
        protected void afterIterate()
        {
            BnBGCNode tmpIter = (BnBGCNode)this.BoundNode;

            while (tmpIter != null)
            {
                Core.objvalues.Insert(0, tmpIter.value);
                tmpIter = (BnBGCNode)tmpIter.Parent;
            }

        }
    }
}
