using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;

using Gurobi;

// todo : switch from cplex to gurobi
namespace BnB.BnB
{
    /// <summary>
    /// 分支定界所用多叉树
    /// </summary>
    public class BnBTree : BaseLayer.MultiTree 
    {
        //debug 
        public int itCount = 0;

        public List<string> conNames = new List<string>();

        /// <summary>
        /// Gurobi对象
        /// </summary>
        public GrbCore core = new GrbCore();

        /// <summary>
        /// 基本约束条件
        /// </summary>
        public List<ConstraintInfo> baseConstraints = new List<ConstraintInfo>();

        /// <summary>
        /// 已添加的约束条件
        /// </summary>
        public List<ConstraintInfo> AddedConstraints = new List<ConstraintInfo>();

        /// <summary>
        /// 待删除的约束条件
        /// </summary>
        protected List<ConstraintInfo> ConstToDelete = new List<ConstraintInfo>();

        /// <summary>
        /// 待追加的约束条件
        /// </summary>
        protected List<ConstraintInfo> ConstToAdd = new List<ConstraintInfo>();


        /// <summary>
        /// Int变量
        /// </summary>
        public List<GRBVar> _IntVars = new List<GRBVar>();

        public virtual List<GRBVar> IntVars
        {
            get { return _IntVars; }
        }

        /// <summary>
        /// 下界
        /// </summary>
        public double Bound;

        /// <summary>
        /// 下界对应的节点
        /// </summary>
        public BnBNode BoundNode;

        /// <summary>
        /// 优化方向的枚举类型
        /// </summary>
        public enum OptimizeType : int { Max= GRB.MAXIMIZE, Min = GRB.MINIMIZE };

        /// <summary>
        /// 优化方向
        /// </summary>
        public OptimizeType OprType;

        /// <summary>
        /// 目标函数
        /// </summary>
        public GRBExpr objFunction;

        /// <summary>
        /// 生成根节点
        /// </summary>
        public override void GetRoot()
        {
            LoadBasemodel();

            Root = new BnBNode(this);
            Root.Cal();

            if (((BnBNode)Root).Feasible == false)
            {
                throw ((BnBNode)Root).excpt;
            }

            initBound();

            inQueue(new List<BaseLayer.Node>(){Root});
        }

        /// <summary>
        /// 迭代过程
        /// </summary>
        public override void Iterate()
        {
            BaseLayer.Node currentNode;
            while (this.queue.Count > 0)
            {
                currentNode = outQueue();
                currentNode.MakeChildren();
                inQueue(currentNode.Children);
            }
        }

        #region 进出队列部分

        /// <summary>
        /// 进队 
        /// </summary>
        /// <param name="Children"></param>
        protected virtual void inQueue(List<BaseLayer.Node> Children)
        {
            queue.InsertRange(0, Children);

            //这个数组是整数的节点，并且是从大到小排列的
            BnBNode[] intNodes = (from child in Children
                                  where ((BnBNode)child).IsValusInt()
                                  orderby ((BnBNode)child).value ascending
                                  select (BnBNode)child).ToArray();
            if (intNodes.Length > 0)
            {
                updateBound(intNodes);
            }


        }

        /// <summary>
        /// 出队
        /// </summary>
        /// <returns></returns>
        protected virtual BaseLayer.Node outQueue()
        {
            BaseLayer.Node rtnNode = null;
            if (queue.Count > 0)
            {
                rtnNode = queue[0];
                queue.RemoveAt(0);
            }
            return rtnNode;
        }

        /// <summary>
        /// 界限初始化
        /// </summary>
        protected virtual void initBound()
        {
            switch (OprType)
            {
                case OptimizeType.Max:
                    Bound = double.MinValue;
                    break;
                case OptimizeType.Min:
                    Bound = double.MaxValue;
                    break;
            }
            BoundNode = null;
        }

        /// <summary>
        /// 更新上/下界
        /// </summary>
        protected virtual void updateBound(BnBNode[] nodes)
        {
            BnBNode node;
            switch (OprType)
            {
                case OptimizeType.Max:
                    //val = vals.Max();
                    node = nodes.First();
                    if (node.value > Bound)
                    {
                        //更新
                        updateBound(node);
                        deleteOutBoundBranch();
                    }
                    break;
                case OptimizeType.Min:
                    node = nodes.Last();
                    if (node.value < Bound)
                    {
                        //更新
                        updateBound(node);
                        deleteOutBoundBranch();
                    }
                    break;
            }
        }

        /// <summary>
        /// 更新上/下界
        /// </summary>
        protected virtual void updateBound(BnBNode node)
        {
            //更新
            Bound = node.value;
            BoundNode = node;


        }

        /// <summary>
        /// 删除界限之外的
        /// </summary>
        protected virtual void deleteOutBoundBranch()
        {
            switch (OprType)
            {
                case OptimizeType.Max:
                    for (int i = queue.Count-1; i >=0 ; i--)
                    {
                        if (queue[i].value < Bound)
                        {
                            deleteBranchFromQueue(i);
                        }
                    }
                    break;
                case OptimizeType.Min:
                    for (int i = queue.Count-1; i >= 0; i--)
                    {
                        if (queue[i].value > Bound)
                        {
                            deleteBranchFromQueue(i);
                        }
                    }
                    break;
            }
        }

        /// <summary>
        /// 从队列中删除该分支
        /// </summary>
        /// <param name="i"></param>
        protected virtual void deleteBranchFromQueue(int i)
        {
            queue.RemoveAt(i);
        }

        /// <summary>
        /// 在界限内
        /// </summary>
        /// <param name="val"></param>
        /// <returns></returns>
        public virtual bool IsInTheBound(double val)
        {
            bool rtnval = true;
            
            switch (OprType)
            {
                case OptimizeType.Max:
                    rtnval = (val >= Bound);
                    break;
                case OptimizeType.Min:
                    rtnval = (val <= Bound);
                    break;
            }
            return rtnval;
        }

        #endregion

        #region 模型控制部分

        /// <summary>
        /// 装载基本约束
        /// </summary>
        protected virtual void LoadBasemodel()
        {
            core.model.SetObjective(objFunction, (int)OprType);
            this.core = CreateComputeCore();
        }


        /// <summary>
        /// 生成计算核心
        /// </summary>
        /// <returns></returns>
        protected virtual BnB.GrbCore CreateComputeCore()
        {
            return new BnB.GrbCore();
        }

        /// <summary>
        /// 更换约束条件
        /// </summary>
        /// <param name="BranchCons"></param>
        public virtual void ChangeConsts(List<ConstraintInfo> BranchCons)
        {
            //比较
            CompareConsts(BranchCons);
            //清除
            this.ClearAddedConst();
            //更新
            this.AddinConsts();
        }


        /// <summary>
        /// 比较约束条件
        /// </summary>
        protected virtual void CompareConsts(List<ConstraintInfo> BranchCons)
        {
            ConstraintInfo[] _SameConsts;
            _SameConsts = (from newC in BranchCons
                           join oldC in AddedConstraints
                           on newC equals oldC
                           select newC).ToArray();
            ConstToDelete = (from newC in AddedConstraints
                             where !_SameConsts.Contains(newC)
                             select newC).ToList();
            ConstToAdd = (from newC in BranchCons
                          where !_SameConsts.Contains(newC)
                          select newC).ToList();
            AddedConstraints.Clear();
            AddedConstraints.AddRange(_SameConsts);
        }

        /// <summary>
        /// 清除之前添加的整数约束
        /// </summary>
        protected virtual void ClearAddedConst()
        {
            foreach(ConstraintInfo constraint in ConstToDelete){
                core.model.Remove(constraint.Const);
            }
            ConstToDelete.Clear();
        }

        /// <summary>
        /// 添加的整数约束
        /// </summary>
        protected virtual void AddinConsts()
        {
            foreach (ConstraintInfo constraint in ConstToAdd)
            {
                core.model.AddConstr(constraint.TempConst, constraint.Name);
            }
            ConstToAdd.Clear();
        }
        #endregion
    }
}
