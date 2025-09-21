using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Doc;
using DPforPriceProblem.Bellman;

namespace DPforPriceProblem.DPForGC
{
    public class DPNode : Bellman.BellmanNode
    {
        #region 成员变量

        /// <summary>
        /// 待扩展计划
        /// </summary>
        public PartialPlan partialPlan;
        #endregion

        /// <summary>
        /// 根节点构造函数
        /// </summary>
        public static DPNode makeRoot(int VesselNo)
        {

            Doc.Vessel vessel = Doc.Param.Vessels[VesselNo];

            DPNode rtnNode = new DPNode();
            rtnNode.partialPlan = new PartialPlan();

            //rtnNode.partialPlan.ServeOrder.Add(Doc.Param.Missions[0]);

            rtnNode.partialPlan.vessel = vessel;
            for (int i = 0; i < Doc.Param.MissionCount; i++)
            {
                //if (vessel.capacity >= Doc.Param.Missions[i].Demand &&
                //    Doc.Param.Missions[i].Demand >= 0.6* vessel.capacity)
                if (vessel.capacity >= Doc.Param.Missions[i].Demand)
                { 
                    rtnNode.partialPlan.ExtendPool.Add(Doc.Param.Missions[i]);
                }
            }

            return rtnNode;
        }

        /// <summary>
        /// 是否为负
        /// </summary>
        /// <returns></returns>
        public Boolean Negative()
        {
            return partialPlan.NegativeReducedPrice();
        }

        /// <summary>
        /// 超载TosTring()
        /// </summary>
        /// <returns></returns>
        public override string ToString()
        {
            return this.partialPlan.ToString();
        }

        /// <summary>
        /// 生子
        /// </summary>
        /// <remarks>将 partialPlan扩展，然后每个扩展都嵌入一个子节点即可</remarks> 
        public override void MakeChildren()
        {
            
            List<PartialPlan> plans = partialPlan.Extand();
            for(int i = 0; i < plans.Count; i++)
            {
                DPNode tmpNode = new DPForGC.DPNode();
                tmpNode.Parent = this;
                tmpNode.partialPlan = plans[i];
                
                tmpNode.value = plans[i].ReducedPrice;
                Children.Add(tmpNode);
            }
        }



        /// <summary>
        /// 匹配字符串，相同则进行比较，淘汰
        /// </summary>
        /// <remarks>比较当前点和当前时间</remarks> 
        /// <returns></returns>
        public override string getMatchString()
        {
            return this.partialPlan.ToString();
        }
        
        /// <summary>
        /// 比较是否占优
        /// </summary>
        /// <param name="target"></param>
        /// <returns>true, this优于target; false 差或不可比</returns>
        public override bool Dominate(BellmanNode target)
        {
            DPNode DPTarget = (DPNode)target;

            return this.partialPlan.Dominate(DPTarget.partialPlan);
        }
        
    }
}
