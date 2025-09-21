using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Doc
{
    /// <summary>
    /// 调度任务
    /// </summary>
    public class Mission
    {

        /// <summary>
        /// 编号
        /// </summary>
        public int ID;

        /// <summary>
        /// 需求量
        /// </summary>
        public double Demand;

        /// <summary>
        /// 取货时间窗下界
        /// </summary>
        public int TWL_PickUp;

        /// <summary>
        /// 取货时间窗上界
        /// </summary>
        public int TWU_PickUp;

        /// <summary>
        /// 送货时间窗下界
        /// </summary>
        public int TWL_Deliver;

        /// <summary>
        /// 送货时间窗上界
        /// </summary>
        public int TWU_Deliver;

        /// <summary>
        /// 卸货码头
        /// </summary>
        public int UnloadPortID;

        /// <summary>
        /// 行走时间1
        /// </summary>
        public List<int> RT1 = new List<int>();

        /// <summary>
        /// 行走时间2
        /// </summary>
        public List<int> RT2 = new List<int>();

        /// <summary>
        /// 装货所需时间
        /// </summary>
        public int HT1;

        /// <summary>
        /// 卸货所需时间
        /// </summary>
        public int HT2;


        /// <summary>
        /// 紧急运费
        /// </summary>
        public double EM_PRICE;

        public override string ToString()
        {
            return ID.ToString();
        }
    }
}
