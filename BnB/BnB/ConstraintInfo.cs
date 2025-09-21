using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Gurobi;

namespace BnB.BnB
{
    /// <summary>
    /// 约束信息
    /// </summary>
    public class ConstraintInfo
    {
        public String MatchStringForTabu = null;
        
        /// <summary>
        /// 用于删除
        /// </summary>
        public GRBConstr Const;

        /// <summary>
        /// 用于添加
        /// </summary>
        public GRBTempConstr TempConst;

        /// <summary>
        /// 标记是否改变
        /// </summary>
        public Boolean changed;
        
        public string _constName;

        /// <summary>
        /// 名字
        /// </summary>
        public string Name
        {
            get
            {
                return _constName;
            }
            set
            {
                _constName = value;
                if (Const != null) { Const.ConstrName = value; }
            }
        }

        /// <summary>
        /// 字符串化
        /// </summary>
        /// <returns></returns>
        public override string ToString()
        {
            return Const.ToString();
        }

        

    }
}
