using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DPforPriceProblem.Bellman
{
    public class BellmanTree: BaseLayer.MultiTree
    {
        ////这俩能干嘛？ SPFA?
        //protected double sumVal;
        //protected double averageVal;


        public override void GetRoot()
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// bellman 遍历过程
        /// </summary>
        public override void Iterate()
        {
            BaseLayer.Node currentNode;

            while (this.queue.Count > 0 && !convergence())
            {
                currentNode = outQueue();
                if (currentNode.HaveChildren)
                {
                    currentNode.MakeChildren();
                    inQueue(currentNode.Children);
                }
            }
        }

        /// <summary>
        /// 收敛
        /// </summary>
        /// <returns></returns>
        protected virtual bool convergence()
        {
            return true;
        }

        #region iterate 迭代内部调用的过程
        /// <summary>
        /// 进入队列
        /// </summary>
        /// <param name="Child"></param>
        protected virtual void inQueue(List<BaseLayer.Node> Children)
        {
            if (Children.Count > 0)
            {
                //自检
                BellmanTree.selfDominate(Children);
                BellmanTree.deleteDominated(Children);

                //设定两个队列的feasible
                BellmanTree.setDominated(this.queue, Children);

                //从两个队列剔出feasible = false的
                BellmanTree.deleteDominated(this.queue);
                BellmanTree.deleteDominated(Children);

                afterDelete(Children);

                //两个顺序数列合并排序
                BellmanTree.combineList(this.queue, Children);
            }
        }

        /// <summary>
        /// 出队
        /// </summary>
        /// <returns></returns>
        protected BaseLayer.Node outQueue()
        {
            BaseLayer.Node rtnNode = null;
            if (queue.Count > 0)
            {
                rtnNode = queue[0];
                queue.RemoveAt(0);
            }
            return rtnNode;
        }

        /// <summary>
        /// Dominate情况自检
        /// </summary>
        /// <param name="L"></param>
        protected static void selfDominate(List<BaseLayer.Node> L)
        {
            for (int i = 0; i < L.Count; i++)
            {
                //j=i+1 避免了自比较与反复检验
                for (int j = i+1; j < L.Count; j++)
                {
                    if (((BellmanNode)L[j]).Dominate(((BellmanNode)L[i])))
                    {
                        ((BellmanNode)L[i]).Dominated = true;
                    }
                    else if (((BellmanNode)L[i]).Dominate(((BellmanNode)L[j])))
                    {
                        ((BellmanNode)L[j]).Dominated = true;
                    }
                }
            }
        }

        /// <summary>
        /// 设定feasible值
        /// </summary>
        /// <param name="L1">queue</param>
        /// <param name="L2">children</param>
        protected static void setDominated(List<BaseLayer.Node> L1, List<BaseLayer.Node> L2)
        {
            for (int i = 0; i < L1.Count; i++)
            {
                for (int j = 0; j < L2.Count; j++)
                {
                    if (((BellmanNode)L2[j]).Dominate(((BellmanNode)L1[i])))
                    {
                        ((BellmanNode)L1[i]).Dominated = true;
                    }
                    else if (((BellmanNode)L1[i]).Dominate(((BellmanNode)L2[j])))
                    {
                        ((BellmanNode)L2[j]).Dominated = true;
                    }

                }
            }
        }

        /// <summary>
        /// 删除infeasible项
        /// </summary>
        /// <param name="L1"></param>
        protected static void deleteDominated(List<BaseLayer.Node> L1)
        {
            for (int i = L1.Count - 1; i >= 0; i--)
            {
                if (((BellmanNode)L1[i]).Dominated)
                {
                    L1.RemoveAt(i);
                }
            }
        }

        /// <summary>
        /// 合并两个队列
        /// </summary>
        /// <param name="L1"></param>
        /// <param name="L2"></param>
        protected static void combineList(List<BaseLayer.Node> L1, List<BaseLayer.Node> L2)
        {
            int i, j;
            i = 0; j = 0;
            while (i < L2.Count && j < L1.Count)
            {
                if (L2[i].value < L1[j].value)
                {
                    L1.Insert(j, L2[i]);
                    i++;
                }
                else
                {
                    j++;
                }
            }
            //如果有剩余,加入尾部
            if (i < L2.Count)
            {
                L1.AddRange(L2.GetRange(i, L2.Count - i));
            }
        }

        /// <summary>
        /// 用于重写
        /// </summary>
        protected virtual void afterDelete(List<BaseLayer.Node> Children)
        {
        }

        #endregion

    }
}
