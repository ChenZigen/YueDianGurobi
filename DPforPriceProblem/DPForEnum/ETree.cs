using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DPforPriceProblem.BaseLayer;
using Doc;

namespace DPforPriceProblem.DPForEnum
{
    public class ETree : DPForGC.DPtree
    {
        public List<ENode> CompleteNodes = new List<ENode>();

        public override void GetRoot()
        {
            ENode node = ENode.makeRoot(vessel.ID);
            node.MakeChildren();
            inQueue(node.Children);
        }

        /// <summary>
        /// 收敛条件
        /// </summary>
        /// <remake>当满足条件时，停止寻找</remake>
        /// <returns></returns>
        protected override bool convergence()
        {
            return false;
        }


        protected override void inQueue(List<Node> Children)
        {
            queue.AddRange(Children);
            
            List<ENode> nodes = (from node in Children
                                 where ((ENode)node).partialPlan.CompleteFlag == true
                                  select (ENode)node).ToList();

            CompleteNodes.AddRange(nodes);
        }
    }
}
