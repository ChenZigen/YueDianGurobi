using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Doc
{
    static class Func
    {
        /// <summary>
        /// 数组乘法
        /// </summary>
        /// <param name="a1"></param>
        /// <param name="a2"></param>
        /// <returns></returns>
        public static double ArrayMulti(List<double> a1, List<int> a2)
        {
            double sum = 0.0;

            for(int i= 0; i < a1.Count; i ++ ){
                sum += a1[i] * a2[i];
            }

            return sum;
        }

        /// <summary>
        /// 数组乘法
        /// </summary>
        /// <remarks>重构</remarks> 
        /// <param name="a1">整数数组</param>
        /// <param name="a2">小数数组</param>
        /// <returns></returns>
        public static double ArrayMulti(List<int> a1, List<double> a2)
        {
            return ArrayMulti(a2, a1);
        }
    }
}
