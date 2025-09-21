using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DPforPriceProblem.Bellman
{
    /// <summary>
    /// 
    /// </summary>
    abstract public class BellmanNode : BaseLayer.Node 
    {
        /// <summary>
        /// 是否被支配
        /// </summary>
        /// <remarks>
        /// 不考虑是否可行，扩展的时候只扩展可行解
        /// </remarks> 
        public Boolean Dominated;

        /// <summary>
        /// 是否可生育
        /// </summary>
        public override Boolean HaveChildren
        {
            get { return _haveChildren; }
        }

        /// <summary>
        /// 是否全面超越(对象)
        /// </summary>
        /// <param name="target">比较对象</param>
        /// <returns></returns>
        public virtual Boolean  Dominate(BellmanNode target){
            return false; 
        }

        /// <summary>
        /// 匹配字符串
        /// </summary>
        /// <returns></returns>
        public virtual string getMatchString()
        {
            return "";
        }
        
    }
}
