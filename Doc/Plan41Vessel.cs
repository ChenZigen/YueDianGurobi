using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Doc
{
    /// <summary>
    /// 单船调度计划 to do
    /// </summary>
    public class Plan41Vessel
    {
        #region 自然信息
        /// <summary>
        /// 编号
        /// </summary>
        //public int ID;

        /// <summary>
        /// 所用船舶
        /// </summary>
        /// <remarks>船舶信息包含最早可用时间</remarks> 
        public Vessel vessel;

        /// <summary>
        /// 在开始租船之前的空闲时间
        /// </summary>
        public int BeforeRentIdeal;

        
        /// <summary>
        /// 计划期内访问各
        /// </summary>
        public List<Mission> ServeOrder;

        /// <summary>
        /// 取货港等待时间长
        /// </summary>
        public List<int> PickupWait;

        /// <summary>
        /// 卸货港等待时间长
        /// </summary>
        public List<int> DeliverWait;

        /// <summary>
        /// 匹配字符串
        /// </summary>
        public string MatchString;

        /// <summary>
        /// 本计划总消耗时间
        /// </summary>
        public int TotalTime;

        /// <summary>
        /// 总成本
        /// </summary>
        public double TotalCost;

        /// <summary>
        /// 总碳排放
        /// </summary>
        public double TotalCarbonEmission;

        /// <summary>
        /// 总碳chengben
        /// </summary>
        public double TotalCarbonCost;



        /// <summary>
        /// 送货(航程1)航速选择 PickupSpeed
        /// </summary>
        public List<int> SpeedChoice1;

        /// <summary> 
        /// 回程(航程2)航速选择 DeliverSpeed
        /// </summary>
        public List<int> SpeedChoice2;
        


        #endregion

        #region 运算信息

        /// <summary>
        /// 航次成本
        /// </summary>
        public double VoyageCost;

        /// <summary>
        /// 等待成本
        /// </summary>
        public double WaitCost;

        /// <summary>
        /// 航线是否为某任务服务，0/1
        /// </summary>
        public List<int> IfServeMission;

        /// <summary>
        /// 航线是否使用某船舶，0/1
        /// </summary>
        public List<int> IfUseVessel;

        /// <summary>
        /// 是否某时正在停靠，0/1
        /// </summary>
        public List<int> IfBerthing;

        /// <summary>
        /// 是否某时正在装货停靠，0/1
        /// </summary>
        public List<int> IfLoadBerthing;

        /// <summary>
        /// simplex检验数
        /// </summary>
        public double ReducedPrice
        {
            get { return TotalCost - PriceToReduce; }
        }
        /// <summary>
        /// simplex检验数
        /// </summary>
        public double PriceToReduce;
        #endregion

        /// <summary>
        /// 字符串化
        /// </summary>
        /// <returns></returns>
        public override string ToString()
        {

            if (null == this.vessel) return "EM";
            List<int> run1time = new List<int>();
            List<int> run2time = new List<int>();

            for( int i= 0; i <SpeedChoice1.Count;i++){
                run1time.Add(ServeOrder[i].RT1[SpeedChoice1[i]]);
                run2time.Add(ServeOrder[i].RT2[SpeedChoice2[i]]);
            }
            
            StringBuilder sb = new StringBuilder();

            sb.Append(vessel.ToString());

            sb.Append(";");
            sb.Append("s:");
            sb.Append(this.vessel.startTime + BeforeRentIdeal);
            int time = this.vessel.startTime + this.BeforeRentIdeal;
            for (int i = 0; i < SpeedChoice1.Count; i++)
            {
                sb.Append("; m:");
                sb.Append(ServeOrder[i]);
                sb.Append(" Pw:");
                time += PickupWait[i];
                sb.Append(time);

                sb.Append(" h1t:");
                time += ServeOrder[i].HT1;
                sb.Append(time);

                sb.Append(" R1t:");
                time += run1time[i];
                sb.Append(time);

                sb.Append(" Dw:");
                time += DeliverWait[i];
                sb.Append(time);

                sb.Append(" h2t:");
                time += ServeOrder[i].HT2;
                sb.Append(time);

                sb.Append(" R2t:");
                time += run2time[i];
                sb.Append(time);

            }

            sb.Append("; Cost:");
            sb.Append(this.TotalCost);

            sb.Append("; CarbonCost:");
            sb.Append(this.TotalCarbonCost);
            sb.Append("; CarbonEmission:");
            sb.Append(this.TotalCarbonEmission);

            return sb.ToString();

            //string.Join("", this.IfServeMission)
            //    + ":" + this.vessel.ID
            //    + ":" + string.Join("", IfBerthing);
        }


        public string ToPattern2()
        {
            if (null == this.vessel) return "EM";
            List<int> run1time = new List<int>();
            List<int> run2time = new List<int>();

            for (int i = 0; i < SpeedChoice1.Count; i++)
            {
                run1time.Add(ServeOrder[i].RT1[SpeedChoice1[i]]);
                run2time.Add(ServeOrder[i].RT2[SpeedChoice2[i]]);
            }

            StringBuilder sb = new StringBuilder();

            sb.Append(vessel.ToString());

            sb.Append(";");
            sb.Append("s:");
            sb.Append(this.vessel.startTime + this.BeforeRentIdeal);
            for (int i = 0; i < SpeedChoice1.Count; i++)
            {
                sb.Append("; m:");
                sb.Append(ServeOrder[i]);
                sb.Append(" Pw:");
                sb.Append(PickupWait[i]);

                sb.Append(" h1t:");
                sb.Append(ServeOrder[i].HT1);

                sb.Append(" R1t:");
                sb.Append(run1time[i]);

                sb.Append(" SC1:");
                sb.Append(SpeedChoice1[i]);

                sb.Append(" Dw:");
                sb.Append(DeliverWait[i]);

                sb.Append(" h2t:");
                sb.Append(ServeOrder[i].HT2);

                sb.Append(" R2t:");
                sb.Append(run2time[i]);

                sb.Append(" SC2:");
                sb.Append(SpeedChoice2[i]);

            }

            sb.Append("; Cost:");
            sb.Append(this.TotalCost);

            sb.Append("; CarbonCost:");
            sb.Append(this.TotalCarbonCost);
            sb.Append("; CarbonEmission:");
            sb.Append(this.TotalCarbonEmission);
            return sb.ToString();
        }

            /// <summary>
            /// Plan41Vessel构造函数
            /// </summary>
            public Plan41Vessel()
        {
            ServeOrder = new List<Mission>();
            PickupWait = new List<int>();
            DeliverWait = new List<int>();

            SpeedChoice1 = new List<int>();
            SpeedChoice2 = new List<int>();
        }
        
    }
}
