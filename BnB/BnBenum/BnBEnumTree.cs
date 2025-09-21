using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BnB.BnB;
using BnB.BnBGc;

namespace BnB.BnBenum
{
    /// <summary>
    /// 基于枚举的BNB框架
    /// </summary>
    public class BnBEnumTree : BnB.BnBTree
    {
        /// <summary>
        /// 求解核心
        /// </summary>
        protected BnBEnumCore _core;

        /// <summary>
        /// 访问求解核心的属性
        /// </summary>
        public virtual BnBEnumCore Core { get { return _core; } }

        /// <summary>
        /// 根节点
        /// </summary>
        protected new BnBEnumNode Root;

        /// <summary>
        /// 构造函数
        /// </summary>
        public BnBEnumTree()
        {
            this.OprType = OptimizeType.Min;
        }


        /// <summary>
        /// 制造根节点
        /// </summary>
        public override void GetRoot()
        {
            LoadBasemodel();

            Root = new BnBEnumNode(this);
            Root.Cal();

            if (((BnBEnumNode)Root).Feasible == false)
            {
                throw ((BnBEnumNode)Root).excpt;
            }
        }

        /// <summary>
        /// 装入基准列
        /// </summary>
        protected override void LoadBasemodel()
        {
            _core = (BnBEnumCore)CreateComputeCore();
            Core.init(this);
        }
        
        protected override GrbCore CreateComputeCore()
        {
            return new BnBEnumCore();
        }
    }
}
