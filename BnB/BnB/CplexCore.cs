using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ILOG.Concert;
using ILOG.CPLEX;

namespace BnB.BnB
{
    public class CplexCore
    {/// <summary>
     /// Model对象
     /// </summary>
        public Cplex CplexSolver;

        /// <summary>
        /// 决策变量
        /// </summary>
        public List<INumVar> DecisionVals;

        /// <summary>
        /// 最终目标函数值
        /// </summary>
        public double ObjValue;

        /// <summary>
        /// 最终各变量值
        /// </summary>
        protected List<double> valValues;

        /// <summary>
        /// 构造函数
        /// </summary>
        public CplexCore()
        {
            CplexSolver = new Cplex();
            DecisionVals = new List<INumVar>();
            valValues = new List<double>();
        }
    }
}
