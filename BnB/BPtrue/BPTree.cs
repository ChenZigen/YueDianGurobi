using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BnB.BnBGc;

namespace BnB.BPtrue
{
    public class BPTree :BnBGCTree
    {
        //new protected BPCore _core;
        public override BnBGCCore Core { get { return _core; } }
        new BPNode Root;

        /// <summary>
        /// 制造根节点
        /// </summary>
        public override void GetRoot()
        {
            LoadBasemodel();

            Root = new BPNode(this);
            Root.Cal();

            if (((BPNode)Root).Feasible == false)
            {
                throw ((BPNode)Root).excpt;
            }

            initBound();

            inQueue(new List<BaseLayer.Node>() { Root });
        }


        protected override BnB.GrbCore CreateComputeCore()
        {
            return new BPCore();
        }
    }
}
