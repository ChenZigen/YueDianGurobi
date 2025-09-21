using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Doc
{
    /// <summary>
    /// PartialPlan 表示单船调度的部分计划，包含当前累计成本、总耗时等信息，
    /// 并扩展了多维指标：MinSlackTime（最小时间窗松弛度）和 UrgencyScore（任务紧急性指标）。
    /// 这些新指标用于在状态扩展时进行更严格的剪枝，从而减少状态空间。
    /// </summary>
    public class EmunPlan : PartialPlan
    {
        /// <summary>
        /// 可分支目的地，即待服务的任务列表
        /// </summary>
        public List<Mission> ExtendPool;

        /// <summary>
        /// 系数标记，用于防止重复计算
        /// </summary>
        private bool presFlag = false;


        

        /// <summary>
        /// 构造函数
        /// </summary>
        public EmunPlan() : base()
        {
        }

        public EmunPlan(int i) : base(i)
        {
        }
        
        

        /// <summary>
        /// 将当前计划扩展到指定任务 m，生成新的部分计划列表
        /// </summary>
        public virtual List<PartialPlan> ExtandTo(Mission m)
        {
            List<PartialPlan> tmpList = new List<PartialPlan>();

            // 调试代码，可根据需要删除
            if (this.vessel.ID == 32 && m.ID == 3)
            {
                tmpList = new List<PartialPlan>();
            }

            for (int speedIndex1 = 0; speedIndex1 < Param.SpeedCount; speedIndex1++)
            {
                int pickupwait = Math.Max(m.TWL_PickUp - TotalTime, 0);

                for (int speedIndex2 = 0; speedIndex2 < Param.SpeedCount; speedIndex2++)
                {
                    pickupwait = Math.Max(m.TWL_PickUp - TotalTime, 0);
                    while (pickupwait + TotalTime < m.TWU_PickUp && (pickupwait < Doc.Param.MAXWAIT || ServeOrder.Count == 0 || vessel.vt == Vessel.Vtype.rent))
                    {
                        int deliverwait = Math.Max(m.TWL_Deliver - (TotalTime + pickupwait + m.HT1 + m.RT1[speedIndex1]), 0);
                        while (TotalTime + pickupwait + m.HT1 + m.RT1[speedIndex1] + deliverwait < m.TWU_Deliver && deliverwait < Doc.Param.MAXWAIT)
                        {
                            PartialPlan tmpPP = new PartialPlan();
                            if (ServeOrder.Count == 0 && vessel.vt == Vessel.Vtype.rent)
                            {
                                tmpPP.BeforeRentIdeal = pickupwait;
                            }
                            // 船舶赋值
                            tmpPP.vessel = this.vessel;
                            // ExtendPool 的扩展：复制当前 ExtendPool 后移除已扩展的任务 m
                            tmpPP.ExtendPool.AddRange(this.ExtendPool);
                            tmpPP.ExtendPool.Remove(m);
                            // 服务顺序：复制当前服务序列并添加任务 m
                            tmpPP.ServeOrder.AddRange(this.ServeOrder);
                            tmpPP.ServeOrder.Add(m);
                            // PickupWait 复制并添加当前等待时间
                            tmpPP.PickupWait.AddRange(this.PickupWait);
                            if (ServeOrder.Count == 0 && vessel.vt == Vessel.Vtype.rent)
                            {
                                tmpPP.PickupWait.Add(pickupwait - tmpPP.BeforeRentIdeal);
                            }
                            else
                            {
                                tmpPP.PickupWait.Add(pickupwait);
                            }
                            // DeliverWait 复制并添加
                            tmpPP.DeliverWait.AddRange(this.DeliverWait);
                            tmpPP.DeliverWait.Add(deliverwait);
                            // 航速选择
                            tmpPP.SpeedChoice1.AddRange(this.SpeedChoice1);
                            tmpPP.SpeedChoice1.Add(speedIndex1);
                            tmpPP.SpeedChoice2.AddRange(this.SpeedChoice2);
                            tmpPP.SpeedChoice2.Add(speedIndex2);
                            // 计算影子价格（内部会调用 GetAllPres 进而更新额外指标）
                            tmpPP.CalReducedPrice();
                            // 标记是否完整
                            if (tmpPP.TotalTime > vessel.endTime)
                                tmpPP.CompleteFlag = true;
                            if (tmpPP.TotalTime < Doc.Param.HorizonLength)
                            {
                                if (!tmpPP.dominatedIn(tmpList))
                                {
                                    tmpList.Add(tmpPP);
                                }
                                else if (speedIndex2 > 0)
                                {
                                    tmpPP.dominatedIn(tmpList);
                                }
                            }
                            deliverwait++;
                        }
                        pickupwait++;
                    }
                }
            }
            return tmpList;
        }
        
        
        /// <summary>
        /// 支配判断：
        /// 当前计划支配目标计划当且仅当：
        /// 1. TotalCost 不高于目标（越低越好）
        /// 2. PriceToReduce 不低于目标（越高越好）
        /// 3. MinSlackTime 不小于目标（松弛度越大越好）
        /// 4. UrgencyScore 不高于目标（紧急性越低越好）
        /// 且至少有一项严格优于目标
        /// </summary>
        public override bool Dominate(EmunPlan target)
        {
            bool costBetter = this.TotalCost - this.PriceToReduce <= target.TotalCost - target.PriceToReduce;
            //bool priceBetter = this.PriceToReduce >= target.PriceToReduce;
            bool slackBetter = this.MinSlackTime >= target.MinSlackTime;
            bool urgencyBetter = this.UrgencyScore <= target.UrgencyScore;

            //return costBetter && priceBetter && slackBetter && urgencyBetter &&
            //       (this.TotalCost < target.TotalCost ||
            //        this.PriceToReduce > target.PriceToReduce ||
            //        this.MinSlackTime > target.MinSlackTime ||
            //        this.UrgencyScore < target.UrgencyScore);
            //return costBetter && slackBetter && urgencyBetter &&
            //       (this.TotalCost - this.PriceToReduce < target.TotalCost - target.PriceToReduce ||
            //        this.MinSlackTime > target.MinSlackTime ||
            //        this.UrgencyScore < target.UrgencyScore);

            return false;
        }
    }
}
