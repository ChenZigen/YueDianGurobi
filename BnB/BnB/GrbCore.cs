using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Gurobi;

namespace BnB.BnB
{
    /// <summary>
    /// gurobi计算核心
    /// </summary>
    public class GrbCore
    {

        /// <summary>
        /// Model对象
        /// </summary>
        public GRBModel model;

        /// <summary>
        /// 决策变量
        /// </summary>
        public List<GRBVar> DecisionVals = new List<GRBVar>();

        /// <summary>
        /// 最终目标函数值
        /// </summary>
        public double ObjValue;

        /// <summary>
        /// 最终各变量值
        /// </summary>
        protected List<double> valValues = new List<double>();

        /// <summary>
        /// 构造函数
        /// </summary>我
        public GrbCore()
        {
            GRBEnv en = new GRBEnv();

            model = new GRBModel(en);
        }

        
    }
}
