using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BnB.BnBGc;
using Bellman.ShuttleTank;
using Doc;
using BnB.BnB;

namespace BnB.BPtrue
{
    public class BPCore : BnBGCCore
    {
        /// <summary>
        /// 初始化
        /// </summary>
        public override void init(BnBGCTree tree)
        {
            //实例化cplex对象
            CP = new Cplex();

            //目标函数
            RollsUsed = (tree.OprType == BnBTree.OptimizeType.Max ? CP.AddMaximize() : CP.AddMinimize()); ;

            //约束条件，各个depot点的
            STs = new IRange[Doc.Param.Depots.Count];

            //约束条件中，每个点的访问数量都要大于1
            for (int f = 0; f < Doc.Param.Depots.Count; f++)
            {
                string name = "s.t." + f.ToString();
                STs[f] = CP.AddRange(1, System.Double.MaxValue, name);
            }

            //在约束中的系数矩阵
            List<List<int>> A;

            //手动添加初始列
            pattern = new List<string>();
            for (int i = 0; i < Doc.Param.Depots.Count - 1; i++)
            {
                StringBuilder sb = new StringBuilder("1");

                sb.Append('0', (Doc.Param.Depots.Count - 2));

                sb.Insert(i + 1, "1");
                pattern.Add(sb.ToString());
            }


            //to do 没遍历
            //挑出初始列中有效的对象
            Doc.Param.certainSets(pattern);
            List<Doc.Set> tmplingo = (from set in Doc.Param.FullSet.Subsets
       //                               where pattern.Contains(string.Join("", set.Pres))
                                      select set).ToList();

            //有效对象中的目标函数系数
            Coeffs = (from set in tmplingo select set.BestRoute.TotalCost).ToList();

            //与约束中的系数矩阵。
            A = (from set in tmplingo select set.Pres.ToList()).ToList();

            //清掉初始化中的无效列
            pattern.Clear();

            //只保留有效列
            pattern.AddRange(from lingo in tmplingo
                             select string.Join("", lingo.Pres));

            //保留车辆id
            vehicles.AddRange(from lingo in tmplingo
                              select lingo.BestRoute.BestVehicleID.ToString());

            //记录有效列的个数
            valCount = tmplingo.Count;

            for (int j = 0; j < valCount; j++)
            {
                //每个决策变量的名字
                string name = "x" + j.ToString();
                //new一个column,并绑上目标函数的系数
                columns.Add(CP.Column(RollsUsed, Coeffs[j]));
                //然后再绑上每个约束的系数
                for (int k = 0; k < Doc.Param.Depots.Count; k++)
                {
                    columns[j] = columns[j].And(CP.Column(STs[k], A[j][k]));
                }
                //给这个column赋予决策变量，并记录到NumVars中
                DecisionVals.Add(CP.NumVar(columns[j], 0.0, System.Double.MaxValue, name));
            }
        }

        /// <summary>
        /// 取得最佳路径
        /// </summary>
        /// <returns></returns>
        protected override List<BellmanSolution> GetBestSubSolution()
        {
            List<BellmanSolution> tmp = new List<BellmanSolution>();

            //取各depot点对应的对偶价格
            double[] price = CP.GetDuals(STs);

            //更新对偶价格
            Param.DualPrice = price;

            ShuttleTankTree tree = new ShuttleTankTree();
            tree.GetRoot();
            tree.Iterate();
            tree.CalAllNodesTrueCost();

            List<ShuttleTankNode> nodes = (from node in tree.NegitiveNodes
                                           orderby node.TrueCost descending
                                           where !TabuList.Contains(node.getMatchString())
                                           select node).ToList();
            tree.NegitiveNodes = nodes;

            int N = nodes.Count;//Math.Min(nodes.Count, 10);

            for (int i = 0; i < N; i++)
            {
                    //todo 避免重复取出的逻辑{}
                    BellmanSolution thisBS = new BellmanSolution();
                    thisBS.ReducedCost = nodes[i].RunCost;
                    thisBS.TotalCost = nodes[i].TrueCost;
                    thisBS.VehicleID = nodes[i].AssignedVehicleNo;
                    thisBS.Pres = nodes[i].GetPresFromCallList();

                    tmp.Add(thisBS);
            }
            return tmp;
        }
    }
}
