using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DPforPriceProblem.BaseLayer;

namespace DPforPriceProblem.DPForGC
{
    public class DPtree: Bellman.BellmanTree
    {
        public List<DPNode> NegitiveNodes = new List<DPNode>();
        public Doc.Vessel vessel = null;

        /// <summary>
        /// 生成初始节点
        /// </summary>
        public override void GetRoot()
        {
            DPNode node = DPNode.makeRoot(vessel.ID);
            node.MakeChildren();
            inQueue(node.Children);
        }

        /// <summary>
        /// bellman 遍历过程
        /// </summary>
        public override void Iterate()
        {
            BaseLayer.Node currentNode;

            while (this.queue.Count > 0 && !convergence())
            {
                currentNode = outQueue();
                if (currentNode.HaveChildren)
                {
                    currentNode.MakeChildren();
                    inQueue(currentNode.Children);
                }
            }
        }

        /// <summary>
        /// 保留负数的子代
        /// </summary>
        /// <param name="Children"></param>
        protected override void afterDelete(List<BaseLayer.Node> Children)
        {
            base.afterDelete(Children);
            DPNode tmpNode;
            for (int i = 0; i < Children.Count; i++)
            {
                //todo debug
                tmpNode = (DPNode)Children[i];
                if (tmpNode.Negative())
                {
                    NegitiveNodes.Add(tmpNode);
                }
            }
        }

        /// <summary>
        /// 收敛条件
        /// </summary>
        /// <remake>当满足条件时，停止寻找</remake>
        /// <returns></returns>
        protected override bool convergence()
        {
            return NegitiveNodes.Count >=20;
        }


        /// <summary>
        /// 计算真实成本
        /// </summary>
        //public virtual void CalAllNodesTrueCost()
        //{
        //    for (int i = 0; i < NegitiveNodes.Count; i++)
        //    {
        //        NegitiveNodes[i].partialPlan.CalTotalTimeNCost();
        //    }
        //}
    }
}
