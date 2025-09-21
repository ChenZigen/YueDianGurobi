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
    public class BnBGCNode : BnB.BnBNode 
    {
        /// <summary>
        /// 覆盖父类的_tree
        /// </summary>
        new protected BnBGCTree _tree;

        /// <summary>
        /// 覆盖相应的属性
        /// </summary>
        new public BnBGCTree Tree
        {
            get
            {
                return _tree;
            }
        }

        /// <summary>
        /// 紧急调运量
        /// </summary>
        public double[] emsValues;

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="tr"></param>
        public BnBGCNode(BnBGCTree tr):base(tr)
        {
            _tree = (BnBGCTree)base.Tree;
        }

        protected override void SolveModel()
        {
            //todo 写求解循环
            Tree.Core.Solve();
            
        }

        protected override void GetValues()
        {
            if (Tree.Core.model.Status == Gurobi.GRB.Status.OPTIMAL)
            {
                this.value = Tree.Core.model.ObjVal;
                
                this.Values = (from var in Tree.Core.DecisionVals select var.X ).ToArray();
            }
            else
            {
                this.Feasible = false;
            }
        }

        public override void MakeChildren()
        {
            if (this.HaveChildren == false)
            {
                return;
            }
            ConstraintInfo[] Branches = getBranchConsts();

            for (int i = 0; i < Branches.Length; i++)
            {
                BnBGCNode child = new BnBGCNode(_tree);
                child.copyFrom(this);
                child.Parent = this;
                child.Label.Append(1-i);
                Branches[i].Name = (Tree.itCount).ToString();
                Tree.itCount++;
                Tree.conNames.Add(child.Label.ToString());
                child.BranchCons.Add(Branches[i]);
                child.Cal();
                if (child.Feasible)
                {
                    if (Tree.IsInTheBound(child.value))
                    {
                        Children.Add(child);
                    }
                    else
                    {
                        child.Feasible = false;
                        //child.recordBranch();
                    }
                }
            }
        }

        protected override ConstraintInfo[] getBranchConsts()
        {
            ConstraintInfo[] BranchConsts;
            int i = 0;
            List<int> notIntIndex = new List<int>();

            //todo intVals 排序
            while (i < Values.Length)
            {
                if (!valIsInt(Values[i]))
                {
                    notIntIndex.Add(i);
                }
                i++;
            }

            GRBVar val;
            BranchConsts = new ConstraintInfo[notIntIndex.Count];
            for (i = 0; i < notIntIndex.Count; i++)
            {
                BranchConsts[i] = new ConstraintInfo();
                val = Tree.Core.DecisionVals[notIntIndex[i]];
                BranchConsts[i].TempConst = (val >= 1);
            }

            return BranchConsts;

            //List<ConstraintInfo> BranchConsts = new List<BnB.ConstraintInfo>();

            //int i = 0;

            //while (i < Values.Length && valIsInt(Values[i]))
            //{
            //    i++;
            //}

            //GRBVar val = Tree.Core.DecisionVals[i];
            //double leftVal = Math.Floor(Values[i]);
            //double rightVal = Math.Ceiling(Values[i]);


            ////leftConst
            //BranchConsts.Add(new ConstraintInfo());
            //BranchConsts[0].TempConst = (val <= leftVal);
            ////相当于把一个组合排除掉了，为避免下次再出现这个组合，记录下来
            //BranchConsts[0].MatchStringForTabu = Tree.Core.PatternString(i);

            ////rightConst
            //BranchConsts.Insert(0, new ConstraintInfo());
            //BranchConsts[0].TempConst = (val >= rightVal);
            ////相当于把一个组合确定了，因为不需要排除，所以字符串为空；
            //BranchConsts[0].MatchStringForTabu = "";

            //return BranchConsts.ToArray();
        }

        ///// <summary>
        ///// debug用，记录分支次数
        ///// </summary>
        //public void recordBranch()
        //{
        //    DataRow newrow = Tree.OutputDataSet.Tables[0].NewRow();
        //    newrow["branch"] = this.ToString();
        //    newrow["values"] = string.Join(",", this.Values);
        //    newrow["value"] = this.value;
        //    newrow["cut"] = !this.Feasible;
        //    newrow["int"] = this.IsValusInt();
        //    Tree.OutputDataSet.Tables[0].Rows.Add(newrow);
            
        //}
    }
}
