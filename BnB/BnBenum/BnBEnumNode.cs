using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BnB.BnBGc;

namespace BnB.BnBenum
{

    /// <summary>
    /// 用于枚举的节点……其实不用BNB树状结构
    /// </summary>
    public class BnBEnumNode : BnB.BnBNode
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


        public BnBEnumNode(BnBEnumTree tree): base(tree)
        {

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

                this.Values = (from var in Tree.Core.DecisionVals select var.X).ToArray();
            }
            else
            {
                this.Feasible = false;
            }
        }
    }
}
