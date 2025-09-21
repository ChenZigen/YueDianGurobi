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
    public class PartialPlan : Plan41Vessel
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
        /// 完整标记，表示该计划是否覆盖整个计划期
        /// </summary>
        public bool CompleteFlag = false;

        /// <summary>
        /// 最小时间窗松弛度（所有 ExtendPool 中任务的最小剩余时间窗宽度）
        /// 如果 ExtendPool 为空，则取 int.MaxValue
        /// </summary>
        public int MinSlackTime;

        /// <summary>
        /// 任务紧急性指标。这里采用所有 ExtendPool 任务的 (需求量/(松弛度+1)) 的平均值，
        /// 值越低说明状态较好。
        /// </summary>
        public double UrgencyScore;

        /// <summary>
        /// 根据访问序号取出对应的任务
        /// </summary>
        public Mission getMissionByIndex(int i)
        {
            if (ServeOrder == null)
            {
                return null;
            }
            else
            {
                return (ServeOrder.Count > i ? ServeOrder[i] : null);
            }
        }

        /// <summary>
        /// 计算当前计划的总时间和成本（包括碳排放成本等），并更新 TotalTime、TotalCost 等变量
        /// </summary>
        public void CalTotalTimeNCost()
        {
            if (BeforeRentIdeal > 0)
            {
                TotalTime = vessel.startTime + BeforeRentIdeal;
            }
            else
            {
                TotalTime = vessel.startTime;
            }
            TotalCost = 0.0;
            TotalCarbonEmission = 0.0;
            TotalCarbonCost = 0.0;

            int tempRunTime;
            for (int i = 0; i < ServeOrder.Count; i++)
            {
                TotalTime += this.PickupWait[i];
                TotalTime += this.ServeOrder[i].HT1;
                TotalTime += ServeOrder[i].RT1[SpeedChoice1[i]];
                TotalTime += this.DeliverWait[i];
                TotalTime += this.ServeOrder[i].HT2;
                TotalTime += ServeOrder[i].RT2[SpeedChoice2[i]];

                if (i > 0 || vessel.vt != Vessel.Vtype.rent)
                {
                    TotalCost += vessel.rentDay * this.PickupWait[i];
                }
                TotalCost += vessel.rentDay * ServeOrder[i].HT1;

                tempRunTime = ServeOrder[i].RT1[SpeedChoice1[i]];
                TotalCost += vessel.speedrent[SpeedChoice1[i]] * tempRunTime;
                TotalCarbonEmission += vessel.speedCarbon[SpeedChoice1[i]] * tempRunTime;
                TotalCarbonCost += TotalCarbonEmission * Doc.Param.CarboonPrice;

                TotalCost += TotalCarbonCost;

                TotalCost += vessel.rentDay * this.DeliverWait[i];
                TotalCost += vessel.rentDay * ServeOrder[i].HT2;
                tempRunTime = ServeOrder[i].RT2[SpeedChoice2[i]];
                TotalCost += vessel.speedrent[SpeedChoice2[i]] * tempRunTime;
                TotalCarbonEmission += vessel.speedCarbon[SpeedChoice2[i]] * tempRunTime;
                TotalCarbonCost += TotalCarbonEmission * Doc.Param.CarboonPrice;
                TotalCost += TotalCarbonCost;
            }
        }

        /// <summary>
        /// 构造函数
        /// </summary>
        public PartialPlan() : base()
        {
            ExtendPool = new List<Mission>();
            TotalCost = 0.0;
        }

        public PartialPlan(int i) : base()
        {
            ExtendPool = new List<Mission>();
            TotalCost = 0.0;
            GetAllPres();
        }

        /// <summary>
        /// 判断影子价格是否为负，即当前计划是否具备改善潜力
        /// </summary>
        public virtual bool NegativeReducedPrice()
        {
            return ReducedPrice <= 0;
        }

        /// <summary>
        /// 计算影子价格，结合总成本、泊位占用、船舶系数等，并更新 PriceToReduce
        /// </summary>
        public void CalReducedPrice()
        {
            CalTotalTimeNCost();
            GetAllPres();
            PriceToReduce = 0;
            PriceToReduce += Doc.Func.ArrayMulti(IfServeMission, Doc.Param.DP4Missions);
            PriceToReduce += Doc.Func.ArrayMulti(IfBerthing, Doc.Param.DP4Ports);
            PriceToReduce += Doc.Func.ArrayMulti(IfLoadBerthing, Doc.Param.DP4LoadPort);
            PriceToReduce += Doc.Param.DP4Vessels[vessel.ID];
        }

        /// <summary>
        /// 扩展当前计划，针对 ExtendPool 中的每个任务扩展新的部分计划
        /// </summary>d
        public virtual List<PartialPlan> Extand()
        {
            CalTotalTimeNCost();
            List<PartialPlan> rtnVal = new List<PartialPlan>();
            for (int i = 0; i < ExtendPool.Count; i++)
            {
                rtnVal.AddRange(ExtandTo(ExtendPool[i]));
            }
            return rtnVal;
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
        /// 获取对各船舶的系数（例如：使用标记数组）
        /// </summary>
        public void getVesselPres()
        {
            IfUseVessel = new List<int>();
            for (int i = 0; i < Doc.Param.VesselCount; i++)
                IfUseVessel.Add(0);
            if (vessel != null)
                IfUseVessel[vessel.ID] = 1;
        }

        /// <summary>
        /// 获取泊位资源占用的系数，生成泊位使用的数组
        /// </summary>
        public void getBerthPres()
        {
            IfBerthing = new List<int>();
            IfLoadBerthing = new List<int>();

            for (int i = 0; i < Doc.Param.PortCount * Doc.Param.HorizonLength; i++)
            {
                IfBerthing.Add(0);
            }
            for (int i = 0; i < Doc.Param.HorizonLength; i++)
            {
                IfLoadBerthing.Add(0);
            }
            int t = 0;
            if (vessel != null)
            {
                t = vessel.startTime + BeforeRentIdeal;
            }
            for (int i = 0; i < ServeOrder.Count; i++)
            {
                t += PickupWait[i];
                int cnt = 0;
                while (cnt < ServeOrder[i].HT1 && t < Doc.Param.HorizonLength)
                {
                    IfLoadBerthing[t] = 1;
                    t++;
                    cnt++;
                }
                t += ServeOrder[i].HT1;
                t += ServeOrder[i].RT1[this.SpeedChoice1[i]];
                t += DeliverWait[i];
                cnt = 0;
                while (cnt < ServeOrder[i].HT2 && t < Doc.Param.HorizonLength)
                {
                    IfBerthing[ServeOrder[i].UnloadPortID * Doc.Param.HorizonLength + t] = 1;
                    t++;
                    cnt++;
                }
                t += ServeOrder[i].RT2[this.SpeedChoice2[i]];
            }
        }

        /// <summary>
        /// 获取任务服务系数，构造服务任务标识数组
        /// </summary>
        public void GetServeMissionPres()
        {
            IfServeMission = new List<int>();
            for (int i = 0; i < Doc.Param.MissionCount; i++)
                IfServeMission.Add(0);
            for (int i = 0; i < ServeOrder.Count; i++)
            {
                IfServeMission[ServeOrder[i].ID] = 1;
            }
        }

        /// <summary>
        /// 计算所有相关系数，包括任务、泊位、船舶等，并顺便计算额外的指标
        /// </summary>
        public void GetAllPres()
        {
            if (presFlag == false)
            {
                GetServeMissionPres();
                getBerthPres();
                getVesselPres();
                // 计算扩展指标：最小时间窗松弛度和任务紧急性
                ComputeAdditionalMetrics();
                presFlag = true;
            }
        }

        /// <summary>
        /// 计算额外的多维指标：最小时间窗松弛度和任务紧急性指标，
        /// 基于 ExtendPool 中每个任务的取货时间窗计算。
        /// </summary>
        public void ComputeAdditionalMetrics()
        {
            if (ExtendPool == null || ExtendPool.Count == 0)
            {
                // 若无待扩展任务，则设定松弛度为极大值，紧急性为 0
                MinSlackTime = int.MaxValue;
                UrgencyScore = 0;
            }
            else
            {
                int minSlack = int.MaxValue;
                double sumUrgency = 0.0;
                // 当前时间作为状态参考值
                int currentTime = this.TotalTime;
                foreach (Mission m in ExtendPool)
                {
                    // 计算任务 m 在取货时间窗上的松弛：TWU_PickUp - max(currentTime, TWL_PickUp)
                    int slack = m.TWU_PickUp - Math.Max(currentTime, m.TWL_PickUp);
                    if (slack < minSlack)
                    {
                        minSlack = slack;
                    }
                    // 定义紧急性：需求量除以 (松弛+1)，松弛越小紧急性越高
                    double urgency = m.Demand / (slack + 1.0);
                    sumUrgency += urgency;
                }
                MinSlackTime = minSlack;
                UrgencyScore = sumUrgency / ExtendPool.Count;
            }
        }

        /// <summary>
        /// 判断当前计划是否被目标集合中某个成员支配
        /// </summary>
        protected bool dominatedIn(List<PartialPlan> target)
        {
            for (int i = 0; i < target.Count; i++)
            {
                if (target[i].Dominate(this)) return true;
            }
            return false;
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
        public virtual bool Dominate(PartialPlan target)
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

            return this.TotalCost - this.PriceToReduce < target.TotalCost - target.PriceToReduce;
            //return false;
        }
    }
}
