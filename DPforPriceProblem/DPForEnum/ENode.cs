using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Doc;
using DPforPriceProblem.Bellman;

namespace DPforPriceProblem.DPForEnum
{
    public class ENode : DPForGC.DPNode
    {
        public new ExtendingPlan partialPlan;

        /// <summary>
        /// 根节点构造函数
        /// </summary>
        public static new ENode makeRoot(int VesselNo)
        {
            Doc.Vessel vessel = Doc.Param.Vessels[VesselNo];

            ENode rtnNode = new ENode();
            rtnNode.partialPlan = new ExtendingPlan();

            rtnNode.partialPlan.vessel = vessel;
            for (int i = 0; i < Doc.Param.MissionCount; i++)
            {
                if (vessel.capacity >= Doc.Param.Missions[i].Demand)
                {
                    rtnNode.partialPlan.ExtendPool.Add(Doc.Param.Missions[i]);
                }
            }

            return rtnNode;
        }

        public override void MakeChildren()
        {
            List<ExtendingPlan> plans = partialPlan.Extand();
            for (int i = 0; i < plans.Count; i++)
            {
                ENode tmpNode = new ENode();
                tmpNode.Parent = this;
                tmpNode.partialPlan = plans[i];

                tmpNode.value = plans[i].ReducedPrice;
                Children.Add(tmpNode);
            }
        }

        public override bool Dominate(BellmanNode target)
        {
            return false;
        }
    }
}
