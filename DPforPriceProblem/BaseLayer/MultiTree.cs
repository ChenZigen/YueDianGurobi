using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DPforPriceProblem.BaseLayer
{
    abstract public class MultiTree
    {
        /// <summary>
        /// 根
        /// </summary>
        public Node Root;

        /// <summary>
        /// 遍历队列
        /// </summary>
        protected List<Node> queue = new List<Node>();

        /// <summary>
        /// 数据
        /// </summary>
       //public Object Data;

        /// <summary>
        /// 生根
        /// </summary>
        abstract public void GetRoot();

        /// <summary>
        /// 遍历
        /// </summary>
        abstract public void Iterate();
    }
}
