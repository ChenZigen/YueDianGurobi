using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Gurobi;

namespace BnB.BnB
{
    /// <summary>
    /// 分支定界所用节点
    /// </summary>
    public class BnBNode: BaseLayer.Node
    {
        
        /// <summary>
        /// 标记字符串
        /// </summary>
        public StringBuilder Label = new StringBuilder();
        /// <summary>
        /// 当前节点已有分支约束
        /// </summary>
        public List<ConstraintInfo> BranchCons = new List<ConstraintInfo>();
        /// <summary>
        /// 所属多叉树(私有字段)
        /// </summary>
        protected BnBTree _tree;

        /// <summary>
        /// 所属多叉树(只读属性)
        /// </summary>
        public BnBTree Tree { get { return _tree; } }

        /// <summary>
        /// 模型的解
        /// </summary>
        public double[] Values;

        /// <summary>
        /// 各解是否为整数
        /// </summary>
        public bool[] IsInts;

        /// <summary>
        /// 报错信息
        /// </summary>
        public GRBException excpt;

        /// <summary>
        /// 当前节点是否有可行解
        /// </summary>
        public bool Feasible = true ;

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="tr"></param>
        public BnBNode(BnBTree tr)
        {
            _tree = tr;
        }

        /// <summary>
        /// 是否有子分支
        /// </summary>
        public override bool HaveChildren
        {
            get
            {
                //如全为整数，则无分支。
                return Feasible && !IsValusInt();
            }
        }

        /// <summary>
        /// 计算
        /// </summary>
        public override void Cal()
        {
            //优化完毕， 主要是为了Cplex的效率，添加了一定的比较运算
            Tree.ChangeConsts(BranchCons);
            this.SolveModel();
            this.Feasible = (_tree.core.model.Status != Gurobi.GRB.Status.INFEASIBLE);
            this.GetValues();
        }

        /// <summary>
        /// 求解模型
        /// </summary>
        protected virtual void SolveModel()
        {
            Tree.core.model.Optimize();
        }

        /// <summary>
        /// 取得结果
        /// </summary>
        protected virtual void GetValues()
        {

            if (Tree.core.model.Status == GRB.Status.OPTIMAL)
            {
                this.value = Tree.core.model.ObjVal;
                this.Values = (from var in Tree.core.DecisionVals select var.X).ToArray();
            }
            else
            {
                this.Feasible = false;
            }
        }

        /// <summary>
        /// 分支
        /// </summary>
        public override void MakeChildren()
        {
            if (this.HaveChildren == false)
            {
                return;
            }
            ConstraintInfo[] Branches = getBranchConsts();

            for (int i = 0; i < 2; i++)
            {
                BnBNode child = new BnBNode(_tree);
                child.copyFrom(this);
                child.Label.Append(i);
                child.Parent = this;
                Branches[i].Name = child.Label.ToString();
                child.BranchCons.Add(Branches[i]);
                child.Cal();
                if (child.Feasible && Tree.IsInTheBound(child.value))
                {
                    Children.Add(child);
                }
            }

        }

        /// <summary>
        /// 是否全为整数
        /// </summary>
        /// <returns></returns>
        public bool IsValusInt()
        {
            IsInts = new bool[Values.Length];
            bool tmp = true;
            for (int i = 0; i < Values.Length; i++)
            {
                IsInts[i] = valIsInt(Values[i]);
                tmp = tmp && IsInts[i];
            }

            return tmp;
        }

        /// <summary>
        /// 检验数字是否是整数
        /// </summary>
        /// <param name="val">数字</param>
        /// <returns>true 整数</returns>
        protected bool valIsInt(double val)
        {
            double rnd = Math.Round(val, 0);
            return Math.Abs(rnd - val) < 0.0001; 
        }
         

        /// <summary>
        /// 给出分支各自的约束
        /// </summary>
        /// <returns></returns>
        protected virtual ConstraintInfo[] getBranchConsts()
        {
            ConstraintInfo[] BranchConsts;
            int i= 0;
            List<int> notIntIndex = new List<int>(); 

            //todo intVals 排序
            while (i < Values.Length)
            {
                if (!valIsInt(Values[i])) { notIntIndex.Add(i); }
                i++;
            }

            GRBVar val;
            BranchConsts = new ConstraintInfo[notIntIndex.Count];
            for ( i = 0; i < notIntIndex.Count; i++)
            {
                val = Tree.IntVars[notIntIndex[i]];
                BranchConsts[i].TempConst = (val >= 1);
            }

            return BranchConsts;
        }

        /// <summary>
        /// 重设/复制对象
        /// </summary>
        /// <param name="tar"></param>
        protected void copyFrom(BnBNode tar)
        {
            this.BranchCons.AddRange(tar.BranchCons);
            this.Label.Append(tar.Label);
        }

        /// <summary>
        /// 自定义toString();
        /// </summary>
        /// <returns></returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append(Label).AppendLine(":");
            for(int i = 0; i < BranchCons.Count ; i ++)
            {
                sb.AppendLine(BranchCons[i].ToString());
            }
            return sb.ToString();
        }
    }
}
