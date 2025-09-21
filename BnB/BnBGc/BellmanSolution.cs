using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BnB.BnBGc
{
    // todo fix
    public class BellmanSolution
    {
        /// <summary>
        /// 检验数 
        /// </summary>
        public double ReducedCost;

        /// <summary>
        /// 总成本，也是目标函数的系数 
        /// </summary>
        public double TotalCost;

        /// <summary>
        /// 在A矩阵中的向量系数
        /// </summary>
        public int[] Pres;

        /// <summary>
        /// 所使用车辆id
        /// </summary>
        public int VehicleID;

        /// <summary>
        /// 模板
        /// </summary>
        public string Pattern
        {
            get {return  string.Join(",", Pres); }
        }
    }
}
