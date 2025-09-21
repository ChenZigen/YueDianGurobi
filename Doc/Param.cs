using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Office.Interop.Excel;

namespace Doc
{
    public static class Param
    {
        public static int MAXWAIT = 40;

        #region 枚举
        public enum PlanStatus
        {
            Normal,
            OverCapacity,
            NotInWindow
        }
        #endregion

        #region 数量

        /// <summary>
        /// 任务数量
        /// </summary>
        static public int MissionCount;

        /// <summary>
        /// 船舶数量
        /// </summary>
        static public int VesselCount;

        /// <summary>
        /// 码头数量
        /// </summary>
        static public int PortCount;

        /// <summary>
        /// 装货港泊位数量
        /// </summary>
        static public int LoadBerthCount;

        /// <summary>
        /// 航速数量
        /// </summary>
        static public int SpeedCount = 3;

        /// <summary>
        /// 计划期长度
        /// </summary>
        static public int HorizonLength;

        #endregion

        #region 系数
        /// <summary>
        /// 碳税价格
        /// </summary>
        static public double CarboonPrice;

        #endregion


        #region 已经计算过了
        static public int calFlag;
        #endregion

        #region 数列、数组
        /// <summary>
        /// 任务
        /// </summary>
        static public List<Mission> Missions;

        /// <summary>
        /// 船舶
        /// </summary>
        static public List<Vessel> Vessels;

        /// <summary>
        /// 港口
        /// </summary>
        static public List<Port> Ports;

        #endregion
        
        #region 对偶价格

        static public List<double> DP4Missions;
        static public List<double> DP4Vessels;
        static public List<double> DP4Ports;
        static public List<double> DP4LoadPort;

        #endregion

        public static void init()
        {

            //定义 数量

            //然后定义一维数组

        }

        /// <summary>
        /// 测试用初始化，手动输入相关数据
        /// </summary>
        public static void testinit()
        {

            //定义 数量
            //MissionCount = 6;
            //VesselCount = 3;
            ////PortCount = 2;
            //MissionCount = 12;
            //VesselCount = 6;
            //PortCount = 4;
            //HorizonLength = 30;
            HorizonLength = 60;

            LoadBerthCount =1;

            SpeedCount = 3;

            //然后定义一维数组
            //任务
            Missions = new List<Doc.Mission>();
            Mission mtemp;

            #region set1
            //任务0
            mtemp = new Doc.Mission();
            mtemp.ID = 0;
            mtemp.UnloadPortID = 0;
            mtemp.Demand = 8;
            mtemp.TWL_PickUp = 0;
            mtemp.TWU_PickUp = 60;
            mtemp.TWL_Deliver = 0;
            mtemp.TWU_Deliver = 60;
            mtemp.RT1.Add(5);
            mtemp.RT1.Add(6);
            mtemp.RT1.Add(7);
            mtemp.RT2.Add(4);
            mtemp.RT2.Add(5);
            mtemp.RT2.Add(6);
            mtemp.HT1 = 3;
            mtemp.HT2 = 1;
            mtemp.EM_PRICE = 1000000000;
            Missions.Add(mtemp);
            //任务1
            mtemp = new Doc.Mission();
            mtemp.ID = 1;
            mtemp.UnloadPortID = 0;
            mtemp.Demand = 4.5;
            mtemp.TWL_PickUp = 0;
            mtemp.TWU_PickUp = 60;
            mtemp.TWL_Deliver = 0;
            mtemp.TWU_Deliver = 60;
            mtemp.RT1.Add(3);
            mtemp.RT1.Add(4);
            mtemp.RT1.Add(5);
            mtemp.RT2.Add(3);
            mtemp.RT2.Add(4);
            mtemp.RT2.Add(5);
            mtemp.HT1 = 2;
            mtemp.HT2 = 1;
            mtemp.EM_PRICE = 1000000000;
            Missions.Add(mtemp);
            //任务2
            mtemp = new Doc.Mission();
            mtemp.ID = 2;
            mtemp.UnloadPortID = 1;
            mtemp.Demand = 4;
            mtemp.TWL_PickUp = 0;
            mtemp.TWU_PickUp = 60;
            mtemp.TWL_Deliver = 0;
            mtemp.TWU_Deliver = 60;
            mtemp.RT1.Add(4);
            mtemp.RT1.Add(5);
            mtemp.RT1.Add(6);
            mtemp.RT2.Add(4);
            mtemp.RT2.Add(5);
            mtemp.RT2.Add(6);
            mtemp.HT1 = 2;
            mtemp.HT2 = 1;
            mtemp.EM_PRICE = 1000000000;
            Missions.Add(mtemp);


            //任务3
            mtemp = new Doc.Mission();
            mtemp.ID = 3;
            mtemp.UnloadPortID = 1;
            mtemp.Demand = 5;
            mtemp.TWL_PickUp = 0;
            mtemp.TWU_PickUp = 60;
            mtemp.TWL_Deliver = 0;
            mtemp.TWU_Deliver = 60;
            mtemp.RT1.Add(4);
            mtemp.RT1.Add(5);
            mtemp.RT1.Add(6);
            mtemp.RT2.Add(4);
            mtemp.RT2.Add(5);
            mtemp.RT2.Add(6);
            mtemp.HT1 = 2;
            mtemp.HT2 = 1;
            mtemp.EM_PRICE = 1000000000;
            Missions.Add(mtemp);

            //任务4   
            mtemp = new Doc.Mission();
            mtemp.ID = 4;
            mtemp.UnloadPortID = 0;
            mtemp.Demand = 8;
            mtemp.TWL_PickUp = 0;
            mtemp.TWU_PickUp = 60;
            mtemp.TWL_Deliver = 0;
            mtemp.TWU_Deliver = 60;
            mtemp.RT1.Add(3);
            mtemp.RT1.Add(4);
            mtemp.RT1.Add(5);
            mtemp.RT2.Add(3);
            mtemp.RT2.Add(4);
            mtemp.RT2.Add(5);
            mtemp.HT1 = 3;
            mtemp.HT2 = 1;

            mtemp.EM_PRICE = 1000000000;
            Missions.Add(mtemp);
            //任务5
            mtemp = new Doc.Mission();
            mtemp.ID = 5;
            mtemp.UnloadPortID = 1;
            mtemp.Demand = 5;
            mtemp.TWL_PickUp = 0;
            mtemp.TWU_PickUp = 60;
            mtemp.TWL_Deliver = 0;
            mtemp.TWU_Deliver = 60;
            mtemp.RT1.Add(4);
            mtemp.RT1.Add(5);
            mtemp.RT1.Add(6);
            mtemp.RT2.Add(4);
            mtemp.RT2.Add(5);
            mtemp.RT2.Add(6);
            mtemp.HT1 = 2;
            mtemp.HT2 = 1;
            mtemp.EM_PRICE = 1000000000;
            Missions.Add(mtemp);

            #endregion

            //船舶
            Vessels = new List<Doc.Vessel>();
            Vessel vTemp;
            //船舶0
            vTemp = new Vessel();
            vTemp.ID = 0;
            vTemp.startTime = 3;
            vTemp.endTime = 30;
            vTemp.capacity = 12;
            vTemp.rentDay = 50;
            vTemp.speedrent = new double[3] { 72.0, 50.0, 33.0 };
            vTemp.speedCarbon = new double[3] { 3.0, 2.0, 1.0 };
            //vTemp.ServiceTime4MissionsP1 = new int[5] { 4, 4, 4, 4, 4 };
            //vTemp.ServiceTime4MissionsP2 = new int[5] { 5, 5, 5, 5, 5 };
            Vessels.Add(vTemp);

            //船舶1
            vTemp = new Vessel();
            vTemp.ID = 1;
            vTemp.startTime = 2;
            vTemp.endTime = 30;
            vTemp.capacity = 6;
            vTemp.rentDay = 30;
            vTemp.speedrent = new double[3] { 43.5, 30.0, 21.0 };
            vTemp.speedCarbon = new double[3] { 3.0, 2.0, 1.0 };
            //vTemp.ServiceTime4MissionsP1 = new int[5] {  4, 4, 4, 4, 4 };
            //vTemp.ServiceTime4MissionsP2 = new int[5] {  5, 5, 5, 5, 5 };
            Vessels.Add(vTemp);

            //todo 算例数据+2
            //船舶2
            vTemp = new Vessel();
            vTemp.ID = 2;
            vTemp.startTime = 0;
            vTemp.endTime = 30;
            vTemp.capacity = 7;
            vTemp.rentDay = 35;
            vTemp.speedrent = new double[3] { 47, 35.0, 27.0 };
            vTemp.speedCarbon = new double[3] { 3.0, 2.0, 1.0 };
            //vTemp.ServiceTime4MissionsP1 = new int[5] { 4, 4, 4, 4, 4 };
            //vTemp.ServiceTime4MissionsP2 = new int[5] { 5, 5, 5, 5, 5 };
            Vessels.Add(vTemp);

            //港口
            Ports = new List<Doc.Port>();
            Port pTemp;
            //港口0
            pTemp = new Doc.Port();
            pTemp.ID = 0;
            //pTemp.ServedMissions = new List<int>();
            //pTemp.ServedMissions.Add(0);
            //pTemp.ServedMissions.Add(2);
            //pTemp.ServedMissions.Add(3);
            Ports.Add(pTemp);
            //港口1
            pTemp = new Doc.Port();
            pTemp.ID = 1;
            //pTemp.ServedMissions = new List<int>();
            //pTemp.ServedMissions.Add(1);
            //pTemp.ServedMissions.Add(4);
            Ports.Add(pTemp);

            //港口1
            pTemp = new Doc.Port();
            pTemp.ID = 0+2;
            //pTemp.ServedMissions = new List<int>();
            //pTemp.ServedMissions.Add(1);
            //pTemp.ServedMissions.Add(4);
            Ports.Add(pTemp);

            //港口1
            pTemp = new Doc.Port();
            pTemp.ID = 1+2;
            //pTemp.ServedMissions = new List<int>();
            //pTemp.ServedMissions.Add(1);
            //pTemp.ServedMissions.Add(4);
            Ports.Add(pTemp);

            //DP4Missions = new double[5] { -100, -100, -100, -100, -100 }.ToList();
            //DP4Vessels = new double[3] { -100, -100, -100 }.ToList();

            DP4Missions = new double[] { -100, -100, -100, -100, -100, -100, -100, -100, -100, -100, -100, -100 }.ToList();
            DP4Vessels = new double[] { -100, -100, -100, -100, -100, -100, -100 }.ToList();
            DP4Ports = new List<double>();
            for (int i = 0; i < PortCount * HorizonLength; i++) DP4Ports.Add(-100);
            DP4LoadPort = new List<double>();
            for (int i = 0; i < HorizonLength; i++) DP4LoadPort.Add(-100);
        }

        /// <summary>
        /// 读取excel初始化
        /// </summary>
        static public void excelinit(Workbook wb)
        {
            Worksheet wsCnt, wsMission, wsport, wsVessel1, wsVessel2;

            wsCnt = wb.Sheets["count"];
            wsMission = wb.Sheets["Mission"];
            wsport = wb.Sheets["port"];
            wsVessel1 = wb.Sheets["OwnVessel"];
            wsVessel2 = wb.Sheets["rentVessel"];

            //任务数量
            MissionCount = (int)((Range)wsCnt.Cells[1, 2]).Value;
            
            //船舶数
            VesselCount = (int)((Range)wsCnt.Cells[2, 2]).Value;
            int V1Cnt = (int)((Range)wsCnt.Cells[2, 3]).Value;
            int V2Cnt = (int)((Range)wsCnt.Cells[2, 4]).Value;

            //船舶数
            PortCount = (int)((Range)wsCnt.Cells[3, 2]).Value;

            //计划期长度
            HorizonLength = (int)((Range)wsCnt.Cells[4, 2]).Value;

            //速度数量
            SpeedCount = (int)((Range)wsCnt.Cells[5, 2]).Value;

            //装货船舶的泊位数量
            LoadBerthCount = (int)((Range)wsCnt.Cells[6, 2]).Value;

            //碳税
            try
            {
                var tmpvalue = ((Range)wsCnt.Cells[8, 2]).Value;

                CarboonPrice = ((Double)tmpvalue) / 1000.0;
            }catch(Exception ex) { };

            if (((Range)wsCnt.Cells[8, 6]).Value == null)
            {
                calFlag = 0;
            }
            else
            {
                calFlag = (int)((Range)wsCnt.Cells[8, 6]).Value;
            }

            //一维数组
            //任务
            Missions = new List<Doc.Mission>();
            Mission mtemp;
            for (int i = 0; i < MissionCount; i++)
            {
                mtemp = new Mission();
                mtemp.ID = i;

                mtemp.UnloadPortID = (int)((Range)wsMission.Cells[2 + i, 3]).Value;
                mtemp.Demand = (double)((Range)wsMission.Cells[2 + i, 4]).Value;
                mtemp.TWL_Deliver = (int)((Range)wsMission.Cells[2 + i, 5]).Value;
                mtemp.TWU_Deliver = (int)((Range)wsMission.Cells[2 + i, 6]).Value;
                mtemp.TWL_PickUp = (int)((Range)wsMission.Cells[2 + i, 7]).Value;
                mtemp.TWU_PickUp = (int)((Range)wsMission.Cells[2 + i, 8]).Value;
                //todo
                mtemp.HT1 = (int)((Range)wsMission.Cells[2 + i, 9]).Value;
                mtemp.HT2 = (int)((Range)wsMission.Cells[2 + i, 10]).Value;
                for (int k = 0; k<SpeedCount; k ++)
                {
                    mtemp.RT1.Add((int)((Range)wsMission.Cells[2 + i, 11 + k]).Value);
                    mtemp.RT2.Add((int)((Range)wsMission.Cells[2 + i, 11 + SpeedCount + k]).Value);
                }
                mtemp.EM_PRICE = (double)((Range)wsMission.Cells[2 + i, 11 + SpeedCount * 2]).Value;
                Missions.Add(mtemp);
            }

            //港口
            Ports = new List<Doc.Port>();
            Port pTemp;
            for (int i = 0; i < PortCount; i++)
            {
                pTemp = new Doc.Port();
                pTemp.ID = i;
                pTemp.Name = (string)((Range)wsport.Cells[2 + i, 2]).Value;

                //新增泊位数信息
                pTemp.BerthCount = (int)((Range)wsport.Cells[2 + i, 10]).Value;

                Ports.Add(pTemp);
            }

            //船舶
            //1, 自有
            Vessels = new List<Doc.Vessel>();
            Vessel vTemp;
            for (int i = 0; i < V1Cnt; i++)
            {
                vTemp = new Vessel();
                vTemp.ID = i;
                //vTemp.ID = (int)((Range)wsVessel1.Cells[2 + i, 1]).Value;
                vTemp.Name = (string)((Range)wsVessel1.Cells[2 + i, 2]).Value;
                vTemp.startTime = (int)((Range)wsVessel1.Cells[2 + i, 3]).Value;
                vTemp.endTime = (int)((Range)wsVessel1.Cells[2 + i, 4]).Value;
                vTemp.capacity = (double)((Range)wsVessel1.Cells[2 + i, 5]).Value;
                vTemp.rentDay = (double)((Range)wsVessel1.Cells[2 + i, 6]).Value;
                vTemp.speedrent = new double[SpeedCount];
                vTemp.speedCarbon = new double[SpeedCount];
                for (int k = 0; k < SpeedCount; k++)
                {
                    vTemp.speedrent[k]= (double)((Range)wsVessel1.Cells[2 + i,7 +k]).Value + vTemp.rentDay;
                }
                for (int k = 0; k < SpeedCount; k++)
                {
                    vTemp.speedCarbon[k] = (double)((Range)wsVessel1.Cells[2 + i, 7 + SpeedCount+k]).Value;
                }
                vTemp.vt = Vessel.Vtype.own;
                Vessels.Add(vTemp);
            }
            //2，临时租赁
            for (int i = 0; i < V2Cnt; i++)
            {
                vTemp = new Vessel();
                vTemp.ID = i+V1Cnt;
                //vTemp.ID = (int)((Range)wsVessel2.Cells[2 + i, 1]).Value;
                vTemp.Name = (string)((Range)wsVessel2.Cells[2 + i, 2]).Value;
                vTemp.startTime = (int)((Range)wsVessel2.Cells[2 + i, 3]).Value;
                vTemp.endTime = (int)((Range)wsVessel2.Cells[2 + i, 4]).Value;
                vTemp.capacity = (double)((Range)wsVessel2.Cells[2 + i, 5]).Value;
                vTemp.rentDay = (double)((Range)wsVessel2.Cells[2 + i, 6]).Value;
                vTemp.speedrent = new double[SpeedCount];
                vTemp.speedCarbon = new double[SpeedCount];
                for (int k = 0; k < SpeedCount; k++)
                {
                    vTemp.speedrent[k] = (double)((Range)wsVessel2.Cells[2 + i, 7 + k]).Value + vTemp.rentDay;
                }
                for (int k = 0; k < SpeedCount; k++)
                {
                    vTemp.speedCarbon[k] = (double)((Range)wsVessel1.Cells[2 + i, 7 + SpeedCount + k]).Value;
                }
                vTemp.vt = Vessel.Vtype.rent;
                Vessels.Add(vTemp);
            }
            
            //对偶价格
            DP4Missions = new double[MissionCount].ToList();
            DP4Vessels = new double[VesselCount].ToList();
            DP4Ports = new double[PortCount * HorizonLength].ToList();

            DP4LoadPort = new double[ HorizonLength].ToList();
        }

    }
}
