using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Doc
{
    public class ExtendingPlan : PartialPlan
    {

        public new List<ExtendingPlan> Extand()
        {
            CalTotalTimeNCost();

            List<ExtendingPlan> rtnVal = new List<ExtendingPlan>();

            for (int i = 0; i < ExtendPool.Count; i++)
            {
                rtnVal.AddRange(ExtandTo(ExtendPool[i]));
            }

            return rtnVal;
        }

        public new List<ExtendingPlan> ExtandTo(Mission m)
        {
            List<ExtendingPlan> tmpList = new List<ExtendingPlan>();


            //todo debug yong
            if (this.vessel.ID==32 && m.ID == 3)
            {
                tmpList = new List<ExtendingPlan>();
            }

            for (int speedIndex1 = 0; speedIndex1 < Param.SpeedCount; speedIndex1++)
            {
                int pickupwait = Math.Max(m.TWL_PickUp - TotalTime, 0);

                for (int speedIndex2 = 0; speedIndex2 < Param.SpeedCount; speedIndex2++)
                {
                    while ((pickupwait + TotalTime < m.TWU_PickUp)
                            && (pickupwait < Doc.Param.MAXWAIT || ServeOrder.Count == 0 || vessel.vt == Vessel.Vtype.rent))
                    {
                        int deliverwait = Math.Max(m.TWL_Deliver - (TotalTime + pickupwait + m.HT1 + m.RT1[speedIndex1]), 0);


                        while (TotalTime + pickupwait + m.HT1 + m.RT1[speedIndex1] + deliverwait < m.TWU_Deliver && deliverwait < Doc.Param.MAXWAIT)
                        {


                            //ExtendingPlan
                            ExtendingPlan tmpPP = new ExtendingPlan();

                            if (ServeOrder.Count == 0 && vessel.vt == Vessel.Vtype.rent)
                            {
                                tmpPP.BeforeRentIdeal = pickupwait;
                            }

                            //vessel
                            tmpPP.vessel = this.vessel;

                            //ExtendPool
                            tmpPP.ExtendPool.AddRange(this.ExtendPool);
                            tmpPP.ExtendPool.Remove(m);

                            //ServeOrder
                            tmpPP.ServeOrder.AddRange(this.ServeOrder);
                            tmpPP.ServeOrder.Add(m);

                            //PickupWait
                            tmpPP.PickupWait.AddRange(this.PickupWait);

                            if (ServeOrder.Count == 0 && vessel.vt == Vessel.Vtype.rent)
                            {
                                tmpPP.PickupWait.Add(pickupwait - BeforeRentIdeal);
                            }
                            else
                            {
                                tmpPP.PickupWait.Add(pickupwait);
                            }

                            //DeliverWait
                            tmpPP.DeliverWait.AddRange(this.DeliverWait);
                            tmpPP.DeliverWait.Add(deliverwait);

                            //SpeedChoice1   PickupSpeed
                            tmpPP.SpeedChoice1.AddRange(this.SpeedChoice1);
                            tmpPP.SpeedChoice1.Add(speedIndex1);

                            //SpeedChoice2    DeliverSpeed
                            tmpPP.SpeedChoice2.AddRange(this.SpeedChoice2);
                            tmpPP.SpeedChoice2.Add(speedIndex2);

                            //reducedprice: including TotalCost and TotalTime
                            tmpPP.CalReducedPrice();

                            //定义是否完整可执行
                            if (tmpPP.TotalTime > vessel.endTime) tmpPP.CompleteFlag = true;

                            if (tmpPP.TotalTime < Doc.Param.HorizonLength)
                            {
                                //if (!tmpPP.dominatedIn(tmpList))
                                {
                                    if (tmpPP.CompleteFlag)
                                    {
                                        tmpPP.GetAllPres();
                                    }
                                    tmpList.Add(tmpPP);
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
        /// 是否被集合中某个成员占优
        /// </summary>
        /// <param name=""></param>
        /// <returns></returns>
        protected bool dominatedIn(List<ExtendingPlan> target)
        {
            for (int i = 0; i < target.Count; i++)
            {
                if (target[i].Dominate(this)) return true;
            }

            return false;
        }

        /// <summary>
        /// 比较是否占优
        /// </summary>
        /// <param name="target"></param>
        /// <returns>true, this优于target; false 差或不可比</returns>
        public bool Dominate(ExtendingPlan target)
        {
            return false;// this.ToString().Equals(target.ToString());
        }
    }
}
