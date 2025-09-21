using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Diagnostics;
using Doc;
using System.Windows.Forms;
using DPforPriceProblem.DPForGC;

using Microsoft.Office.Interop.Excel;
using Application = Microsoft.Office.Interop.Excel.Application;

namespace YueDian
{
    public partial class Form1 : Form
    {
        String excelFileName;

        String excelFilePre;
        List<String> excelFileExts;

        List<String> excelFileNames;

        List<String> pattern1;
        List<String> pattern2;
        public Form1()
        {
            //excelFileName = "E:\\SVNPrivateSpace\\data\\group\\data";
            
            excelFileName = "E:\\SVNPrivateSpace\\data\\碳排放敏感度\\C200P30S9M12.xlsx";

            excelFilePre = "E:\\SVNPrivateSpace\\data\\碳排放敏感度\\";
            excelFileExts = new List<string>();
            excelFileExts.Add("\\C0P30S9M12.xlsx");
            excelFileExts.Add("\\C100P30S9M12.xlsx");
            excelFileExts.Add("\\C200P30S9M12.xlsx");
            excelFileExts.Add("\\C300P30S9M12.xlsx");
            excelFileExts.Add("\\C400P30S9M12.xlsx");
            excelFileExts.Add("\\C500P30S9M12.xlsx");
            excelFileExts.Add("\\C600P30S9M12.xlsx");
            excelFileExts.Add("\\C700P30S9M12.xlsx");
            excelFileExts.Add("\\C800P30S9M12.xlsx");
            excelFileExts.Add("\\C900P30S9M12.xlsx");
            excelFileExts.Add("\\C1000P30S9M12.xlsx");
            excelFileExts.Add("\\C1100P30S9M12.xlsx");
            //excelFileExts.Add("\\P60S3M4.xlsx");
            //excelFileExts.Add("\\P120S3M4.xlsx");
            //excelFileExts.Add("\\P30S6M8.xlsx");
            //excelFileExts.Add("\\P60S6M8.xlsx");
            //excelFileExts.Add("\\P120S6M8.xlsx");
            //excelFileExts.Add("\\P30S9M12.xlsx");
            //excelFileExts.Add("\\P60S9M12.xlsx");
            //excelFileExts.Add("\\P120S9M12.xlsx");
            //excelFileExts.Add("\\P30S12M16.xlsx");
            //excelFileExts.Add("\\P60S12M16.xlsx");
            //excelFileExts.Add("\\P120S12M16.xlsx");
            //excelFileExts.Add("\\P30S15M20.xlsx");
            //excelFileExts.Add("\\P60S15M20.xlsx");
            //excelFileExts.Add("\\P120S15M20.xlsx");
            //excelFileExts.Add("\\P30S18M24.xlsx");
            //excelFileExts.Add("\\P60S18M24.xlsx");
            //excelFileExts.Add("\\P120S18M24.xlsx");
            //excelFileExts.Add("\\P30S21M28.xlsx");
            //excelFileExts.Add("\\P60S21M28.xlsx");
            //excelFileExts.Add("\\P120S21M28.xlsx");
            //excelFileExts.Add("\\P30S24M32.xlsx");
            //excelFileExts.Add("\\P60S24M32.xlsx");
            //excelFileExts.Add("\\P120S24M32.xlsx");




            //excelFileName = "E:\\SVNPrivateSpace\\data\\C1100P30S20M16.xlsx";

            //excelFileName = "E:\\SVNPrivateSpace\\data\\P30S3M4.xlsx";
            //excelFileName= "E:\\SVNPrivateSpace\\data\\P30S6M8.xlsx";
            //excelFileName= "E:\\SVNPrivateSpace\\data\\P30S9M12.xlsx";
            //excelFileName= "E:\\SVNPrivateSpace\\data\\P30S12M16.xlsx";
            //excelFileName= "E:\\SVNPrivateSpace\\data\\P30S15M20.xlsx";
            //excelFileName = "E:\\SVNPrivateSpace\\data\\P30S18M24.xlsx";
            //excelFileName= "E:\\SVNPrivateSpace\\data\\P30S21M28.xlsx";
            //excelFileName= "E:\\SVNPrivateSpace\\data\\P30S24M32.xlsx";

            //excelFileName= "E:\\SVNPrivateSpace\\data\\P60S3M4.xlsx";
            //excelFileName= "E:\\SVNPrivateSpace\\data\\P60S6M8.xlsx";
            //excelFileName= "E:\\SVNPrivateSpace\\data\\P60S9M12.xlsx";
            //excelFileName= "E:\\SVNPrivateSpace\\data\\P60S12M16.xlsx";
            //excelFileName= "E:\\SVNPrivateSpace\\data\\P60S15M20.xlsx";
            //excelFileName= "E:\\SVNPrivateSpace\\data\\P60S18M24.xlsx";
            //excelFileName= "E:\\SVNPrivateSpace\\data\\P60S21M28.xlsx";
            //excelFileName= "E:\\SVNPrivateSpace\\data\\P60S24M32.xlsx";

            //excelFileName= "E:\\SVNPrivateSpace\\data\\P120S3M4.xlsx";
            //excelFileName= "E:\\SVNPrivateSpace\\data\\P120S6M8.xlsx";
            //excelFileName= "E:\\SVNPrivateSpace\\data\\P120S9M12.xlsx";
            //excelFileName= "E:\\SVNPrivateSpace\\data\\P120S12M16.xlsx";
            //excelFileName= "E:\\SVNPrivateSpace\\data\\P120S15M20.xlsx";
            //excelFileName= "E:\\SVNPrivateSpace\\data\\P120S18M24.xlsx";
            //excelFileName= "E:\\SVNPrivateSpace\\data\\P120S21M28.xlsx";
            //excelFileName= "E:\\SVNPrivateSpace\\data\\P120S24M32.xlsx";


            List<String> temp = new List<string>();

            //Doc.Param.CarboonPrice = 0.0;

            //temp.Add("E:\\SVNPrivateSpace\\data\\P30S3M4.xlsx");
            //temp.Add("E:\\SVNPrivateSpace\\data\\P30S6M8.xlsx");
            //temp.Add("E:\\SVNPrivateSpace\\data\\P30S9M12.xlsx");
            //temp.Add("E:\\SVNPrivateSpace\\data\\P30S12M16.xlsx");
            //temp.Add("E:\\SVNPrivateSpace\\data\\P30S15M20.xlsx");
            //temp.Add("E:\\SVNPrivateSpace\\data\\P30S18M24.xlsx");
            //temp.Add("E:\\SVNPrivateSpace\\data\\P30S21M28.xlsx");
            //temp.Add("E:\\SVNPrivateSpace\\data\\P30S24M32.xlsx");

            //temp.Add("E:\\SVNPrivateSpace\\data\\P60S3M4.xlsx");
            //temp.Add("E:\\SVNPrivateSpace\\data\\P60S6M8.xlsx");
            //temp.Add("E:\\SVNPrivateSpace\\data\\P60S9M12.xlsx");
            //temp.Add("E:\\SVNPrivateSpace\\data\\P60S12M16.xlsx");
            //temp.Add("E:\\SVNPrivateSpace\\data\\P60S15M20.xlsx");
            //temp.Add("E:\\SVNPrivateSpace\\data\\P60S18M24.xlsx");
            //temp.Add("E:\\SVNPrivateSpace\\data\\P60S21M28.xlsx");
            //temp.Add("E:\\SVNPrivateSpace\\data\\P60S24M32.xlsx");

            //temp.Add("E:\\SVNPrivateSpace\\data\\P120S3M4.xlsx");
            //temp.Add("E:\\SVNPrivateSpace\\data\\P120S6M8.xlsx");
            //temp.Add("E:\\SVNPrivateSpace\\data\\P120S9M12.xlsx");
            //temp.Add("E:\\SVNPrivateSpace\\data\\P120S12M16.xlsx");
            //temp.Add("E:\\SVNPrivateSpace\\data\\P120S15M20.xlsx");
            //temp.Add("E:\\SVNPrivateSpace\\data\\P120S18M24.xlsx");
            //temp.Add("E:\\SVNPrivateSpace\\data\\P120S21M28.xlsx");
            //temp.Add("E:\\SVNPrivateSpace\\data\\P120S24M32.xlsx");

            ////temp.Add("E:\\SVNPrivateSpace\\data\\碳税0\\P30S3M4.xlsx");
            ////temp.Add("E:\\SVNPrivateSpace\\data\\碳税0\\P60S3M4.xlsx");
            ////temp.Add("E:\\SVNPrivateSpace\\data\\碳税0\\P120S3M4.xlsx");

            ////temp.Add("E:\\SVNPrivateSpace\\data\\碳税0\\P30S6M8.xlsx");
            ////temp.Add("E:\\SVNPrivateSpace\\data\\碳税0\\P60S6M8.xlsx");
            ////temp.Add("E:\\SVNPrivateSpace\\data\\碳税0\\P120S6M8.xlsx");

            ////temp.Add("E:\\SVNPrivateSpace\\data\\碳税0\\P30S9M12.xlsx");
            ////temp.Add("E:\\SVNPrivateSpace\\data\\碳税0\\P60S9M12.xlsx");
            ////temp.Add("E:\\SVNPrivateSpace\\data\\碳税0\\P120S9M12.xlsx");

            ////temp.Add("E:\\SVNPrivateSpace\\data\\碳税0\\P30S12M16.xlsx");
            ////temp.Add("E:\\SVNPrivateSpace\\data\\碳税0\\P60S12M16.xlsx");
            ////temp.Add("E:\\SVNPrivateSpace\\data\\碳税0\\P120S12M16.xlsx");

            ////temp.Add("E:\\SVNPrivateSpace\\data\\碳税0\\P30S15M20.xlsx");
            ////temp.Add("E:\\SVNPrivateSpace\\data\\碳税0\\P60S15M20.xlsx");
            ////temp.Add("E:\\SVNPrivateSpace\\data\\碳税0\\P120S15M20.xlsx");

            ////temp.Add("E:\\SVNPrivateSpace\\data\\碳税0\\P30S18M24.xlsx");
            ////temp.Add("E:\\SVNPrivateSpace\\data\\碳税0\\P60S18M24.xlsx");
            ////temp.Add("E:\\SVNPrivateSpace\\data\\碳税0\\P120S18M24.xlsx");

            ////temp.Add("E:\\SVNPrivateSpace\\data\\碳税0\\P30S21M28.xlsx");
            ////temp.Add("E:\\SVNPrivateSpace\\data\\碳税0\\P60S21M28.xlsx");
            ////temp.Add("E:\\SVNPrivateSpace\\data\\碳税0\\P120S21M28.xlsx");

            ////temp.Add("E:\\SVNPrivateSpace\\data\\碳税0\\P30S24M32.xlsx");
            ////temp.Add("E:\\SVNPrivateSpace\\data\\碳税0\\P60S24M32.xlsx");
            ////temp.Add("E:\\SVNPrivateSpace\\data\\碳税0\\P120S24M32.xlsx");

            //temp.Add("E:\\SVNPrivateSpace\\data\\tmp\\P30S3M4.xlsx");
            //temp.Add("E:\\SVNPrivateSpace\\data\\tmp\\P60S3M4.xlsx");
            //temp.Add("E:\\SVNPrivateSpace\\data\\tmp\\P120S3M4.xlsx");
            //temp.Add("E:\\SVNPrivateSpace\\data\\tmp\\P30S6M8.xlsx");
            //temp.Add("E:\\SVNPrivateSpace\\data\\tmp\\P60S6M8.xlsx");
            //temp.Add("E:\\SVNPrivateSpace\\data\\tmp\\P120S6M8.xlsx");
            //temp.Add("E:\\SVNPrivateSpace\\data\\tmp\\P30S9M12.xlsx");
            //temp.Add("E:\\SVNPrivateSpace\\data\\tmp\\P60S9M12.xlsx");
            //temp.Add("E:\\SVNPrivateSpace\\data\\tmp\\P120S9M12.xlsx");
            //temp.Add("E:\\SVNPrivateSpace\\data\\tmp\\P30S12M16.xlsx");
            //temp.Add("E:\\SVNPrivateSpace\\data\\tmp\\P60S12M16.xlsx");
            //temp.Add("E:\\SVNPrivateSpace\\data\\tmp\\P120S12M16.xlsx");
            //temp.Add("E:\\SVNPrivateSpace\\data\\tmp\\P30S15M20.xlsx");
            //temp.Add("E:\\SVNPrivateSpace\\data\\tmp\\P60S15M20.xlsx");
            //temp.Add("E:\\SVNPrivateSpace\\data\\tmp\\P120S15M20.xlsx");
            //temp.Add("E:\\SVNPrivateSpace\\data\\tmp\\P30S18M24.xlsx");
            //temp.Add("E:\\SVNPrivateSpace\\data\\tmp\\P60S18M24.xlsx");
            //temp.Add("E:\\SVNPrivateSpace\\data\\tmp\\P120S18M24.xlsx");
            //temp.Add("E:\\SVNPrivateSpace\\data\\tmp\\P30S21M28.xlsx");
            //temp.Add("E:\\SVNPrivateSpace\\data\\tmp\\P60S21M28.xlsx");
            //temp.Add("E:\\SVNPrivateSpace\\data\\tmp\\P120S21M28.xlsx");
            //temp.Add("E:\\SVNPrivateSpace\\data\\tmp\\P30S24M32.xlsx");
            //temp.Add("E:\\SVNPrivateSpace\\data\\tmp\\P60S24M32.xlsx");
            //temp.Add("E:\\SVNPrivateSpace\\data\\tmp\\P120S24M32.xlsx");

            ///

            //Doc.Param.CarboonPrice = 0.1;//刀

            //temp.Add("E:\\SVNPrivateSpace\\data\\碳税100\\P30S3M4.xlsx");
            //temp.Add("E:\\SVNPrivateSpace\\data\\碳税100\\P60S3M4.xlsx");
            //temp.Add("E:\\SVNPrivateSpace\\data\\碳税100\\P120S3M4.xlsx");
            //temp.Add("E:\\SVNPrivateSpace\\data\\碳税100\\P30S6M8.xlsx");
            //temp.Add("E:\\SVNPrivateSpace\\data\\碳税100\\P60S6M8.xlsx");
            //temp.Add("E:\\SVNPrivateSpace\\data\\碳税100\\P120S6M8.xlsx");
            //temp.Add("E:\\SVNPrivateSpace\\data\\碳税100\\P30S9M12.xlsx");
            //temp.Add("E:\\SVNPrivateSpace\\data\\碳税100\\P60S9M12.xlsx");
            //temp.Add("E:\\SVNPrivateSpace\\data\\碳税100\\P120S9M12.xlsx");
            //temp.Add("E:\\SVNPrivateSpace\\data\\碳税100\\P30S12M16.xlsx");
            //temp.Add("E:\\SVNPrivateSpace\\data\\碳税100\\P60S12M16.xlsx");
            //temp.Add("E:\\SVNPrivateSpace\\data\\碳税100\\P120S12M16.xlsx");
            //temp.Add("E:\\SVNPrivateSpace\\data\\碳税100\\P30S15M20.xlsx");
            //temp.Add("E:\\SVNPrivateSpace\\data\\碳税100\\P60S15M20.xlsx");
            //temp.Add("E:\\SVNPrivateSpace\\data\\碳税100\\P120S15M20.xlsx");
            //temp.Add("E:\\SVNPrivateSpace\\data\\碳税100\\P30S18M24.xlsx");
            //temp.Add("E:\\SVNPrivateSpace\\data\\碳税100\\P60S18M24.xlsx");
            //temp.Add("E:\\SVNPrivateSpace\\data\\碳税100\\P120S18M24.xlsx");
            //temp.Add("E:\\SVNPrivateSpace\\data\\碳税100\\P30S21M28.xlsx");
            //temp.Add("E:\\SVNPrivateSpace\\data\\碳税100\\P60S21M28.xlsx");
            //temp.Add("E:\\SVNPrivateSpace\\data\\碳税100\\P120S21M28.xlsx");
            //temp.Add("E:\\SVNPrivateSpace\\data\\碳税100\\P30S24M32.xlsx");
            //temp.Add("E:\\SVNPrivateSpace\\data\\碳税100\\P60S24M32.xlsx");
            //temp.Add("E:\\SVNPrivateSpace\\data\\碳税100\\P120S24M32.xlsx");


            /////

            //Doc.Param.CarboonPrice = 0.2;
            //temp.Add("E:\\SVNPrivateSpace\\data\\碳税200\\P30S3M4.xlsx");
            //temp.Add("E:\\SVNPrivateSpace\\data\\碳税200\\P60S3M4.xlsx");
            //temp.Add("E:\\SVNPrivateSpace\\data\\碳税200\\P120S3M4.xlsx");
            //temp.Add("E:\\SVNPrivateSpace\\data\\碳税200\\P30S6M8.xlsx");
            //temp.Add("E:\\SVNPrivateSpace\\data\\碳税200\\P60S6M8.xlsx");
            //temp.Add("E:\\SVNPrivateSpace\\data\\碳税200\\P120S6M8.xlsx");
            //temp.Add("E:\\SVNPrivateSpace\\data\\碳税200\\P30S9M12.xlsx");
            //temp.Add("E:\\SVNPrivateSpace\\data\\碳税200\\P60S9M12.xlsx");
            //temp.Add("E:\\SVNPrivateSpace\\data\\碳税200\\P120S9M12.xlsx");
            //temp.Add("E:\\SVNPrivateSpace\\data\\碳税200\\P30S12M16.xlsx");
            //temp.Add("E:\\SVNPrivateSpace\\data\\碳税200\\P60S12M16.xlsx");
            //temp.Add("E:\\SVNPrivateSpace\\data\\碳税200\\P120S12M16.xlsx");
            //temp.Add("E:\\SVNPrivateSpace\\data\\碳税200\\P30S15M20.xlsx");
            //temp.Add("E:\\SVNPrivateSpace\\data\\碳税200\\P60S15M20.xlsx");
            //temp.Add("E:\\SVNPrivateSpace\\data\\碳税200\\P120S15M20.xlsx");
            //temp.Add("E:\\SVNPrivateSpace\\data\\碳税200\\P30S18M24.xlsx");
            //temp.Add("E:\\SVNPrivateSpace\\data\\碳税200\\P60S18M24.xlsx");
            //temp.Add("E:\\SVNPrivateSpace\\data\\碳税200\\P120S18M24.xlsx");
            //temp.Add("E:\\SVNPrivateSpace\\data\\碳税200\\P30S21M28.xlsx");
            //temp.Add("E:\\SVNPrivateSpace\\data\\碳税200\\P60S21M28.xlsx");
            //temp.Add("E:\\SVNPrivateSpace\\data\\碳税200\\P120S21M28.xlsx");
            //temp.Add("E:\\SVNPrivateSpace\\data\\碳税200\\P30S24M32.xlsx");
            //temp.Add("E:\\SVNPrivateSpace\\data\\碳税200\\P60S24M32.xlsx");
            //temp.Add("E:\\SVNPrivateSpace\\data\\碳税200\\P120S24M32.xlsx");


            //temp.Add("E:\\SVNPrivateSpace\\data\\碳税300\\P30S3M4.xlsx");
            //temp.Add("E:\\SVNPrivateSpace\\data\\碳税300\\P60S3M4.xlsx");
            //temp.Add("E:\\SVNPrivateSpace\\data\\碳税300\\P120S3M4.xlsx");
            //temp.Add("E:\\SVNPrivateSpace\\data\\碳税300\\P30S6M8.xlsx");
            //temp.Add("E:\\SVNPrivateSpace\\data\\碳税300\\P60S6M8.xlsx");
            //temp.Add("E:\\SVNPrivateSpace\\data\\碳税300\\P120S6M8.xlsx");
            //temp.Add("E:\\SVNPrivateSpace\\data\\碳税300\\P30S9M12.xlsx");
            //temp.Add("E:\\SVNPrivateSpace\\data\\碳税300\\P60S9M12.xlsx");
            //temp.Add("E:\\SVNPrivateSpace\\data\\碳税300\\P120S9M12.xlsx");
            //temp.Add("E:\\SVNPrivateSpace\\data\\碳税300\\P30S12M16.xlsx");
            //temp.Add("E:\\SVNPrivateSpace\\data\\碳税300\\P60S12M16.xlsx");
            //temp.Add("E:\\SVNPrivateSpace\\data\\碳税300\\P120S12M16.xlsx");
            //temp.Add("E:\\SVNPrivateSpace\\data\\碳税300\\P30S15M20.xlsx");
            //temp.Add("E:\\SVNPrivateSpace\\data\\碳税300\\P60S15M20.xlsx");
            //temp.Add("E:\\SVNPrivateSpace\\data\\碳税300\\P120S15M20.xlsx");
            //temp.Add("E:\\SVNPrivateSpace\\data\\碳税300\\P30S18M24.xlsx");
            //temp.Add("E:\\SVNPrivateSpace\\data\\碳税300\\P60S18M24.xlsx");
            //temp.Add("E:\\SVNPrivateSpace\\data\\碳税300\\P120S18M24.xlsx");
            //temp.Add("E:\\SVNPrivateSpace\\data\\碳税300\\P30S21M28.xlsx");
            //temp.Add("E:\\SVNPrivateSpace\\data\\碳税300\\P60S21M28.xlsx");
            //temp.Add("E:\\SVNPrivateSpace\\data\\碳税300\\P120S21M28.xlsx");
            //temp.Add("E:\\SVNPrivateSpace\\data\\碳税300\\P30S24M32.xlsx");
            //temp.Add("E:\\SVNPrivateSpace\\data\\碳税300\\P60S24M32.xlsx");
            //temp.Add("E:\\SVNPrivateSpace\\data\\碳税300\\P120S24M32.xlsx");


            //temp.Add("E:\\SVNPrivateSpace\\data\\空白模版\\P30S3M4.xlsx");
            //temp.Add("E:\\SVNPrivateSpace\\data\\空白模版\\P30S6M8.xlsx");
            //temp.Add("E:\\SVNPrivateSpace\\data\\空白模版\\P30S9M12.xlsx");
            //temp.Add("E:\\SVNPrivateSpace\\data\\空白模版\\P30S12M16.xlsx");
            //temp.Add("E:\\SVNPrivateSpace\\data\\空白模版\\P30S15M20.xlsx");
            //temp.Add("E:\\SVNPrivateSpace\\data\\空白模版\\P30S18M24.xlsx");
            //temp.Add("E:\\SVNPrivateSpace\\data\\空白模版\\P30S21M28.xlsx");
            //temp.Add("E:\\SVNPrivateSpace\\data\\空白模版\\P30S24M32.xlsx");

            //temp.Add("E:\\SVNPrivateSpace\\data\\空白模版\\P60S3M4.xlsx");
            //temp.Add("E:\\SVNPrivateSpace\\data\\空白模版\\P60S6M8.xlsx");
            //temp.Add("E:\\SVNPrivateSpace\\data\\空白模版\\P60S9M12.xlsx");
            //temp.Add("E:\\SVNPrivateSpace\\data\\空白模版\\P60S12M16.xlsx");
            //temp.Add("E:\\SVNPrivateSpace\\data\\空白模版\\P60S15M20.xlsx");
            //temp.Add("E:\\SVNPrivateSpace\\data\\空白模版\\P60S18M24.xlsx");
            //temp.Add("E:\\SVNPrivateSpace\\data\\空白模版\\P60S21M28.xlsx");
            //temp.Add("E:\\SVNPrivateSpace\\data\\空白模版\\P60S24M32.xlsx");

            temp.Add("E:\\SVNPrivateSpace\\data\\空白模版\\P120S3M4.xlsx");
            temp.Add("E:\\SVNPrivateSpace\\data\\空白模版\\P120S6M8.xlsx");
            temp.Add("E:\\SVNPrivateSpace\\data\\空白模版\\P120S9M12.xlsx");
            temp.Add("E:\\SVNPrivateSpace\\data\\空白模版\\P120S12M16.xlsx");
            temp.Add("E:\\SVNPrivateSpace\\data\\空白模版\\P120S15M20.xlsx");
            temp.Add("E:\\SVNPrivateSpace\\data\\空白模版\\P120S18M24.xlsx");
            temp.Add("E:\\SVNPrivateSpace\\data\\空白模版\\P120S21M28.xlsx");
            temp.Add("E:\\SVNPrivateSpace\\data\\空白模版\\P120S24M32.xlsx");

            excelFileNames = temp; 

            //excelFileName = "E:\\SVNPrivateSpace\\data\\P30S3M4.xlsx";
            //excelFileName= "E:\\SVNPrivateSpace\\data\\P30S6M8.xlsx";
            //excelFileName= "E:\\SVNPrivateSpace\\data\\P30S9M12.xlsx";
            //excelFileName= "E:\\SVNPrivateSpace\\data\\P30S12M16.xlsx";
            //excelFileName= "E:\\SVNPrivateSpace\\data\\P30S15M20.xlsx";
            //excelFileName = "E:\\SVNPrivateSpace\\data\\P30S18M24.xlsx";
            //excelFileName= "E:\\SVNPrivateSpace\\data\\P30S21M28.xlsx";
            //excelFileName= "E:\\SVNPrivateSpace\\data\\P30S24M32.xlsx";

            //excelFileName= "E:\\SVNPrivateSpace\\data\\P60S3M4.xlsx";
            //excelFileName= "E:\\SVNPrivateSpace\\data\\P60S6M8.xlsx";
            //excelFileName= "E:\\SVNPrivateSpace\\data\\P60S9M12.xlsx";
            //excelFileName= "E:\\SVNPrivateSpace\\data\\P60S12M16.xlsx";
            //excelFileName= "E:\\SVNPrivateSpace\\data\\P60S15M20.xlsx";
            //excelFileName= "E:\\SVNPrivateSpace\\data\\P60S18M24.xlsx";
            //excelFileName= "E:\\SVNPrivateSpace\\data\\P60S21M28.xlsx";
            //excelFileName= "E:\\SVNPrivateSpace\\data\\P60S24M32.xlsx";

            //excelFileName= "E:\\SVNPrivateSpace\\data\\P120S3M4.xlsx";
            //excelFileName= "E:\\SVNPrivateSpace\\data\\P120S6M8.xlsx";
            //excelFileName= "E:\\SVNPrivateSpace\\data\\P120S9M12.xlsx";
            //excelFileName= "E:\\SVNPrivateSpace\\data\\P120S12M16.xlsx";
            //excelFileName= "E:\\SVNPrivateSpace\\data\\P120S15M20.xlsx";
            //excelFileName= "E:\\SVNPrivateSpace\\data\\P120S18M24.xlsx";
            //excelFileName= "E:\\SVNPrivateSpace\\data\\P120S21M28.xlsx";
            //excelFileName= "E:\\SVNPrivateSpace\\data\\P120S24M32.xlsx";


            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Doc.Param.testinit();

        }

        /// <summary>
        /// 列生成算法
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button2_Click(object sender, EventArgs e)
        {
            button2.Enabled = false;
            BnB.BnBGc.BnBGCTree testTree = new BnB.BnBGc.BnBGCTree();

            Tools.sw.Restart();
            Tools.swp1.Restart();
            Tools.swp2.Reset();
            testTree.GetRoot();

            testTree.Iterate();
            Tools.sw.Stop();
            
            label1.Text = testTree.BoundNode.value.ToString();
            label2.Text = String.Join(",", testTree.Core.objvalues);

            label4.Text = Tools.sw.Elapsed.ToString();
            label5.Text = Tools.swp1.Elapsed.ToString();
            label8.Text = Tools.swp2.Elapsed.ToString();
            
            label10.Text = ((BnB.BnBGc.BnBGCNode)testTree.BoundNode).emsValues.Sum().ToString();


            checkedListBox1.Items.Clear();
            pattern1 = testTree.Core.ChoosenPattern;
            for (int i = 0; i < pattern1.Count; i++)
            {
                checkedListBox1.Items.Add(pattern1[i],false);
            }

            checkedListBox2.Items.Clear();

            pattern2 = testTree.Core.ChoosenPattern2;
            for (int i = 0; i < pattern2.Count; i++)
            {
                checkedListBox2.Items.Add(pattern2[i], false);
            }

            button2.Enabled = true;

        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button3_Click(object sender, EventArgs e)
        {
            inputexcel();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Tools.sw.Restart();
            Tools.swp1.Restart();
            Tools.swp2.Reset();

            //BnB.BnBEnum.BnBEnumCore Core = new BnB.BnBEnum.BnBEnumCore();
            //Core.Compute();

            Tools.sw.Stop();

            //label1.Text = Core.ObjValue.ToString();
            //label2.Text = String.Join(",", Core.objvalues);
            
            //label4.Text = Tools.sw.Elapsed.ToString();
            //label5.Text = Tools.swp1.Elapsed.ToString();
            //label8.Text = Tools.swp2.Elapsed.ToString();
        }

        private void label11_Click(object sender, EventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {
            outputexcel();
        }

        private void inputexcel()
        {

            Application app = new Microsoft.Office.Interop.Excel.Application();
            app.Application.Workbooks.Open(excelFileName);
            //E:\SVNPrivateSpace\data
            Workbook wb = app.ActiveWorkbook;
            app.DisplayAlerts = false;
            Doc.Param.excelinit(wb);
            wb.Close();
            app.DisplayAlerts = true;
            app.Quit();

            app = null;

            //Process[] procs = Process.GetProcessesByName("wps");

            //foreach (Process pro in procs)
            //{
            //    pro.Kill();//没有更好的方法,只有杀掉进程
            //}

            label14.Text = Doc.Param.HorizonLength.ToString();
            label15.Text = Doc.Param.VesselCount.ToString();
            label16.Text = Doc.Param.MissionCount.ToString();
        }
        private void outputexcel()
        {

            Application app = new Application();
            app.Application.Workbooks.Open(excelFileName);
            Workbook wb = app.ActiveWorkbook;
            app.DisplayAlerts = false;

            Worksheet wsCount;

            wsCount = wb.Sheets["Count"];
            ((Range)wsCount.Cells[8, 6]).Value = 1;

            Worksheet wsGant;

            wsGant = wb.Sheets["甘特"];

            int rowstart = 4;
            for (int i = 0; i < Doc.Param.HorizonLength; i++)
            {
                int colstart = 3;
                ((Range)wsGant.Cells[rowstart, colstart + i]).Value = i;
            }

            rowstart++;
            for (int i = 0; i < pattern2.Count; i++)
            {
                if (pattern2[i].Contains("EM"))
                {
                    continue;
                }

                int col = 2;
                string[] info = pattern2[i].Split(';');
                // 船编号与名称
                ((Range)wsGant.Cells[rowstart + i * 2, col]).Value = info[0].Trim();
                col++;

                int start;
                int mission;
                int pw;
                int h1t;
                int r1t;
                int SC1;
                int dw;
                int h2t;
                int r2t;
                int SC2;


                start = int.Parse(info[1].Split(':')[1]);
                col += start;
                ((Range)wsGant.Cells[rowstart + i * 2, col]).Value = 0;


                int missiontCount = info.Length - 5;

                for (int j = 0; j < missiontCount; j++)
                {
                    string thisinfo = info[2 + j].Trim();
                    mission = int.Parse(thisinfo.Split(' ')[0].Split(':')[1]);
                    pw = int.Parse(thisinfo.Split(' ')[1].Split(':')[1]);
                    h1t = int.Parse(thisinfo.Split(' ')[2].Split(':')[1]);
                    r1t = int.Parse(thisinfo.Split(' ')[3].Split(':')[1]);
                    SC1 = int.Parse(thisinfo.Split(' ')[4].Split(':')[1]);
                    dw = int.Parse(thisinfo.Split(' ')[5].Split(':')[1]);
                    h2t = int.Parse(thisinfo.Split(' ')[6].Split(':')[1]);
                    r2t = int.Parse(thisinfo.Split(' ')[7].Split(':')[1]);
                    SC2 = int.Parse(thisinfo.Split(' ')[8].Split(':')[1]);

                    ((Range)wsGant.Cells[rowstart + i * 2 + 1, col]).Value = mission;
                    for (int k = 0; k < pw; k++)
                    {
                        //((Range)wsGant.Cells[rowstart + i * 2, col]).Value = 1;
                        ((Interior)((Range)wsGant.Cells[rowstart + i * 2, col]).Interior).Pattern = XlPattern.xlPatternLightVertical;
                        ((Range)wsGant.Cells[rowstart + i * 2, col]).Borders[XlBordersIndex.xlEdgeTop].LineStyle = XlLineStyle.xlContinuous;
                        ((Range)wsGant.Cells[rowstart + i * 2, col]).Borders[XlBordersIndex.xlEdgeTop].Weight = XlBorderWeight.xlThin;
                        ((Range)wsGant.Cells[rowstart + i * 2, col]).Borders[XlBordersIndex.xlEdgeBottom].LineStyle = XlLineStyle.xlContinuous;
                        ((Range)wsGant.Cells[rowstart + i * 2, col]).Borders[XlBordersIndex.xlEdgeBottom].Weight = XlBorderWeight.xlThin;
                        ((Range)wsGant.Cells[rowstart + i * 2, col]).Borders[XlBordersIndex.xlEdgeLeft].LineStyle = XlLineStyle.xlContinuous;
                        ((Range)wsGant.Cells[rowstart + i * 2, col]).Borders[XlBordersIndex.xlEdgeLeft].Weight = XlBorderWeight.xlThin;
                        ((Range)wsGant.Cells[rowstart + i * 2, col]).Borders[XlBordersIndex.xlEdgeRight].LineStyle = XlLineStyle.xlContinuous;
                        ((Range)wsGant.Cells[rowstart + i * 2, col]).Borders[XlBordersIndex.xlEdgeRight].Weight = XlBorderWeight.xlThin;
                        col++;
                    }

                    for (int k = 0; k < h1t; k++)
                    {
                        //((Range)wsGant.Cells[rowstart + i * 2, col]).Value = 2;
                        ((Interior)((Range)wsGant.Cells[rowstart + i * 2, col]).Interior).Pattern = XlPattern.xlPatternGray8;
                        col++;
                    }

                    for (int k = 0; k < r1t; k++)
                    {
                        //((Range)wsGant.Cells[rowstart + i * 2, col]).Value = 3;
                        ((Interior)((Range)wsGant.Cells[rowstart + i * 2, col]).Interior).Pattern = XlPattern.xlPatternSolid;

                        if(SC1 == 0)
                        {
                            ((Interior)((Range)wsGant.Cells[rowstart + i * 2, col]).Interior).ThemeColor = XlThemeColor.xlThemeColorLight1;
                            ((Interior)((Range)wsGant.Cells[rowstart + i * 2, col]).Interior).TintAndShade = 0.349986266670736;
                        }
                        else if(SC1 == 1)
                        {
                            ((Interior)((Range)wsGant.Cells[rowstart + i * 2, col]).Interior).ThemeColor = XlThemeColor.xlThemeColorDark2;
                            ((Interior)((Range)wsGant.Cells[rowstart + i * 2, col]).Interior).TintAndShade = -0.249977111117893;
                            
                        }
                        else
                        {
                            ((Interior)((Range)wsGant.Cells[rowstart + i * 2, col]).Interior).ThemeColor = XlThemeColor.xlThemeColorDark2;
                            ((Interior)((Range)wsGant.Cells[rowstart + i * 2, col]).Interior).TintAndShade = 0;
                            
                        }
                        ;
                        //todo 显示速度
                        col++;
                    }
                    for (int k = 0; k < dw; k++)
                    {
                        //((Range)wsGant.Cells[rowstart + i * 2, col]).Value = 4;
                        ((Interior)((Range)wsGant.Cells[rowstart + i * 2, col]).Interior).Pattern = XlPattern.xlPatternLightVertical;
                        ((Range)wsGant.Cells[rowstart + i * 2, col]).Borders[XlBordersIndex.xlEdgeTop].LineStyle = XlLineStyle.xlContinuous;
                        ((Range)wsGant.Cells[rowstart + i * 2, col]).Borders[XlBordersIndex.xlEdgeTop].Weight = XlBorderWeight.xlThin;
                        ((Range)wsGant.Cells[rowstart + i * 2, col]).Borders[XlBordersIndex.xlEdgeBottom].LineStyle = XlLineStyle.xlContinuous;
                        ((Range)wsGant.Cells[rowstart + i * 2, col]).Borders[XlBordersIndex.xlEdgeBottom].Weight = XlBorderWeight.xlThin;
                        ((Range)wsGant.Cells[rowstart + i * 2, col]).Borders[XlBordersIndex.xlEdgeLeft].LineStyle = XlLineStyle.xlContinuous;
                        ((Range)wsGant.Cells[rowstart + i * 2, col]).Borders[XlBordersIndex.xlEdgeLeft].Weight = XlBorderWeight.xlThin;
                        ((Range)wsGant.Cells[rowstart + i * 2, col]).Borders[XlBordersIndex.xlEdgeRight].LineStyle = XlLineStyle.xlContinuous;
                        ((Range)wsGant.Cells[rowstart + i * 2, col]).Borders[XlBordersIndex.xlEdgeRight].Weight = XlBorderWeight.xlThin;
                        col++;
                    }
                    for (int k = 0; k < h2t; k++)
                    {
                        //((Range)wsGant.Cells[rowstart + i * 2, col]).Value = 5;
                        ((Interior)((Range)wsGant.Cells[rowstart + i * 2, col]).Interior).Pattern = XlPattern.xlPatternGray8;
                        col++;
                    }
                    for (int k = 0; k < r2t; k++)
                    {
                        //((Range)wsGant.Cells[rowstart + i * 2, col]).Value = 6;
                        ((Interior)((Range)wsGant.Cells[rowstart + i * 2, col]).Interior).Pattern = XlPattern.xlPatternSolid;
                        //((Interior)((Range)wsGant.Cells[rowstart + i * 2, col]).Interior).ThemeColor = XlThemeColor.xlThemeColorLight1;
                        //((Interior)((Range)wsGant.Cells[rowstart + i * 2, col]).Interior).TintAndShade = 0.349986266670736;
                        //todo 显示速度


                        if (SC2 == 0)
                        {
                            ((Interior)((Range)wsGant.Cells[rowstart + i * 2, col]).Interior).ThemeColor = XlThemeColor.xlThemeColorLight1;
                            ((Interior)((Range)wsGant.Cells[rowstart + i * 2, col]).Interior).TintAndShade = 0.349986266670736;
                        }
                        else if (SC2 == 1)
                        {
                            ((Interior)((Range)wsGant.Cells[rowstart + i * 2, col]).Interior).ThemeColor = XlThemeColor.xlThemeColorDark2;
                            ((Interior)((Range)wsGant.Cells[rowstart + i * 2, col]).Interior).TintAndShade = -0.249977111117893;

                        }
                        else
                        {
                            ((Interior)((Range)wsGant.Cells[rowstart + i * 2, col]).Interior).ThemeColor = XlThemeColor.xlThemeColorDark2;
                            ((Interior)((Range)wsGant.Cells[rowstart + i * 2, col]).Interior).TintAndShade = 0;

                        }

                        col++;
                    }
                }
            }
            
            Worksheet wsResult;

            wsResult = wb.Sheets["sheet3"];

            ((Range)wsResult.Cells[1, 2]).Value = label1.Text;
            ((Range)wsResult.Cells[2, 2]).Value = label2.Text;


            ((Range)wsResult.Cells[4, 2]).Value = label4.Text;
            ((Range)wsResult.Cells[5, 2]).Value = label5.Text;
            ((Range)wsResult.Cells[6, 2]).Value = label8.Text;


            ((Range)wsResult.Cells[8, 2]).Value = label10.Text;
            

            wb.Save();
            wb.Close();

            app.Quit();

            app = null;

            ////Process[] procs = Process.GetProcessesByName("wps");

            ////foreach (Process pro in procs)
            ////{
            ////    pro.Kill();//没有更好的方法,只有杀掉进程
            ////}
        }
        
        /// <summary>
        /// 批量计算
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button6_Click(object sender, EventArgs e)
        {
            for (int k = 0; k < excelFileNames.Count; k++)
            {
                //StringBuilder sb = new StringBuilder();
                //sb.Append("E:\\SVNPrivateSpace\\data\\100group\\data");
                //sb.Append(k);
                //sb.Append(".xlsx");
                //excelFileName = sb.ToString();

                excelFileName = excelFileNames[k];

                inputexcel();

                if (Doc.Param.calFlag == 0)
                {

                    button2.Enabled = false;
                    BnB.BnBGc.BnBGCTree testTree = new BnB.BnBGc.BnBGCTree();

                    Tools.sw.Restart();
                    Tools.swp1.Restart();
                    Tools.swp2.Reset();
                    testTree.GetRoot();

                    testTree.Iterate();
                    Tools.sw.Stop();

                    label1.Text = testTree.BoundNode.value.ToString();
                    label2.Text = String.Join(",", testTree.Core.objvalues);

                    label4.Text = Tools.sw.Elapsed.ToString();
                    label5.Text = Tools.swp1.Elapsed.ToString();
                    label8.Text = Tools.swp2.Elapsed.ToString();

                    label10.Text = ((BnB.BnBGc.BnBGCNode)testTree.BoundNode).emsValues.Sum().ToString();


                    checkedListBox1.Items.Clear();
                    pattern1 = testTree.Core.ChoosenPattern;
                    for (int i = 0; i < pattern1.Count; i++)
                    {
                        checkedListBox1.Items.Add(pattern1[i], false);
                    }

                    checkedListBox2.Items.Clear();

                    pattern2 = testTree.Core.ChoosenPattern2;
                    for (int i = 0; i < pattern2.Count; i++)
                    {
                        checkedListBox2.Items.Add(pattern2[i], false);
                    }

                    button2.Enabled = true;

                    outputexcel();
                }

            }
        }

        private void button7_Click(object sender, EventArgs e)
        {
            string originfilename = excelFileNames[0];
            string destnyfilename;

            Application app = new Application();
            app.Application.Workbooks.Open(originfilename);

            Workbook wb = app.ActiveWorkbook;

            Workbook wb2;

            List<String> sheetsToCopy = new List<string>();
            sheetsToCopy.Add("OwnVessel");
            sheetsToCopy.Add("RentVessel");
            sheetsToCopy.Add("甘特");

            Worksheet sourcesheet;
            for (int k = 1; k < excelFileNames.Count; k++)
            {
                destnyfilename = excelFileNames[k];

                app.Application.Workbooks.Open(destnyfilename);
                wb2 = app.ActiveWorkbook;


                foreach (string sheetName in sheetsToCopy)
                {

                    sourcesheet = wb.Sheets[sheetName];

                    sourcesheet.Copy(After: wb2.Sheets[wb2.Sheets.Count]);
                }
                wb2.Save();
                wb2.Close();
            }

            wb.Close();

            app.Quit();

            app = null;

        }

        private void button8_Click(object sender, EventArgs e)
        {
            int tanshui = 0;


            if (comboBox1.SelectedItem == null)
            {
                tanshui = 0;
            }
            else
            {
                tanshui = int.Parse(comboBox1.SelectedItem.ToString());
            }

            Application app = new Application();
            Workbook wb;
            string filename;
            Worksheet sheetCnt;
            for (int k = 0; k < excelFileNames.Count; k++)
            {
                filename = excelFileNames[k];

                app.Application.Workbooks.Open(filename);
                wb = app.ActiveWorkbook;

                sheetCnt = wb.Sheets["Count"];


                ((Range)sheetCnt.Cells[8, 2]).Value = tanshui;
                wb.Save();
                wb.Close();
            }

            app.Quit();

            app = null;

        }

        private void button9_Click(object sender, EventArgs e)
        {

            string subfolderName;
            if (comboBox1.SelectedItem == null)
            {
                subfolderName = "tmp";
            }
            else
            {
                subfolderName = "碳税" + comboBox1.SelectedItem.ToString();
            }

            excelFileNames.Clear();
            StringBuilder sb = new StringBuilder();
            for (int k = 0; k < excelFileExts.Count; k++)
            {
                sb.Clear();
                sb.Append(excelFilePre);
                sb.Append(subfolderName);
                sb.Append(excelFileExts[k]);

                excelFileNames.Add(sb.ToString());
            }

            label17.Text = excelFileNames[0];

            button6.Enabled = true;
            button8.Enabled = true;
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

            string subfolderName;
            if (comboBox1.SelectedItem == null)
            {
                subfolderName = "tmp";
            }
            else
            {
                subfolderName = "碳税" + comboBox1.SelectedItem.ToString();
            }
            Form1.ActiveForm.Text = subfolderName;
        }

        private void button10_Click(object sender, EventArgs e)
        {

            Process[] procs = Process.GetProcessesByName("wps");

            foreach (Process pro in procs)
            {
                pro.Kill();//没有更好的方法,只有杀掉进程
            }
        }
    }
}
