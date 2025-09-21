using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BnB.BnB;
using Gurobi;

namespace BnB.BnBEmun2
{
    public class GCConstraintInfo : ConstraintInfo
    {
        /// <summary>
        /// 模型
        /// </summary>
        public GRBModel Model;

        /// <summary>
        /// 表达式
        /// </summary>
        public GRBLinExpr LinExpr;

        /// <summary>
        /// LowerBound
        /// </summary>
        public double LB;

        /// <summary>
        /// UpperBound
        /// </summary>
        public double UB;

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="m"></param>
        public GCConstraintInfo()
        {
            LinExpr = 0.0;
            LB = double.MinValue;
            UB = double.MaxValue;
        }


        /// <summary>
        /// 为一个
        /// </summary>
        /// <param name="var"></param>
        /// <param name="coeff"></param>
        public void AddColumn(GRBVar var, double coeff)
        {
            if (this.Const == null)
            {
                this.LinExpr.AddTerm(coeff, var);
            } else {
                this.Model.ChgCoeff(this.Const, var, coeff);
            }
            
        }

        /// <summary>
        /// 加入模型
        /// </summary>
        public void AddToModel()
        {
           this.Const = Model.AddRange(LinExpr, LB, UB, Name);
        }


    }
}
