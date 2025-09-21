using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Doc
{
    /// <summary>
    /// 船舶信息，全部是参数 done
    /// </summary>
    public class Vessel
    {
        /// <summary>
        /// ID
        /// </summary>
        public int ID;

        /// <summary>
        /// 船舶名称
        /// </summary>
        public string Name;

        /// <summary>
        /// 航次租船租金
        /// </summary>
        //public double rentVoyage;

        /// <summary>
        /// 延误日租金
        /// </summary>
        public double rentDay;

        /// <summary>
        /// 延误日租金
        /// </summary>
        public double carbonDay;

        /// <summary>
        /// 航行日租金
        /// </summary>
        public double[] speedrent;


        /// <summary>
        /// 航行日碳排放
        /// </summary>
        public double[] speedCarbon;

        /// <summary>
        /// 服务各任务第一阶段所需时间
        /// </summary>
        //public int[] ServiceTime4MissionsP1;

        /// <summary>
        /// 服务各任务第二阶段所需时间
        /// </summary>
        public int[] ServiceTime4MissionsP2;

        /// <summary>
        /// 各任务间的准备时间
        /// </summary>
        //public int[,] prepareTimeBetweenMissions;

        /// <summary>
        /// 仓容
        /// </summary>
        public double capacity;

        /// <summary>
        /// 开工时间
        /// </summary>
        public int startTime;

        /// <summary>
        /// 实际开工时间
        /// </summary>
        public int startRentTime;

        /// <summary>
        /// 最早可收工时间
        /// </summary>
        public int endTime;


        /// <summary>
        /// 速度
        /// </summary>
        public List<double> Speeds;

        /// <summary>
        /// 船舶类型
        /// </summary>
        public Vtype vt;

        public enum Vtype
        {
            own,
            rent
        }

        public override string ToString()
        {
            return ID.ToString() + ":" + Name;
        }
    }
}
