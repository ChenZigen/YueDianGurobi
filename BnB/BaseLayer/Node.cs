using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BnB.BaseLayer
{
    abstract public class Node
    {
        /// <summary>
        /// 父节点
        /// </summary>
        public Node Parent;

        /// <summary>
        /// 子节点
        /// </summary>
        public List<Node> Children = new List<Node>();

        /// <summary>
        /// 值
        /// </summary>
        public double value;

        /// <summary>
        /// 是否已生育
        /// </summary>
        protected Boolean _haveChildren = true;

        /// <summary>
        /// 是否可生育
        /// </summary>
        public virtual Boolean HaveChildren
        {
            get { return _haveChildren; }
            set { _haveChildren = value; }
        }

        /// <summary>
        /// 生孩子
        /// </summary>
        abstract public void MakeChildren();

        /// <summary>
        /// 计算模型
        /// </summary>
        abstract public void Cal();
    }
}
