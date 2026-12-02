/************************************************************************************
 * Copyright (c) 2022  All Rights Reserved.
 * CLR版本： 4.0.30319.42000
 * 命名空间：BRX.DAL.RepDAL
 * 文件名：  RepSaveDAL
 * 版本号：  V1.0.0.0
 * 唯一标识：e5242da2-b62d-4b6c-8829-c014767ac13b
 * 创建人：  郝正强
 * 电子邮箱：88129312@qq.com
 * 创建时间：2022-4-21 14:12:47
 * 描述：
 * 报告导出。保存测试试验报告部分
 * ==================================================================================
 * 修改标记
 * 修改时间				    修改人			版本号			描述
 * 2022-4-21 13:28:13		郝正强			V1.0.0.0
 *
 ************************************************************************************/

using System;
using GalaSoft.MvvmLight;
using System.Windows;
using System.IO;
using BRX.Model.Enums;
using NPOI.SS.UserModel;
using NPOI.HSSF.UserModel;
using ControlzEx.Standard;

namespace BRX.DAL.RepDAL
{
    public partial class RepDAL : ObservableObject
    {
        private static ISheet GetSheetSafe(IWorkbook workbook, int sheetIndex)
        {
            if (workbook == null || sheetIndex < 0 || sheetIndex >= workbook.NumberOfSheets)
                return null;
            return workbook.GetSheetAt(sheetIndex);
        }

        private static IRow  GetOrCreateRow(ISheet sheet, int rowIndex)
        {
            if (sheet == null || rowIndex < 0)
                return null;
            return (IRow)(sheet.GetRow(rowIndex) ?? sheet.CreateRow(rowIndex));
        }

        private static ICell GetOrCreateCell(IRow  row, int cellIndex)
        {
            if (row == null || cellIndex < 0)
                return null;
            return (ICell)row.GetCell(cellIndex)?? (ICell)row.CreateCell(cellIndex);
        }

        /// <summary>
        /// 保存测试试验报告（2010）
        /// </summary>
        private void SaveBRXRPT_2010()
        {
            IWorkbook iWorkbookRPT;

            #region 用NPOI复制模板法

            ////打开模板文件
            //try
            //{
            //    FileStream sFormfile = new FileStream(RptFormFolder+ RptFormFile, FileMode.Open, FileAccess.Read, FileShare.None);
            //    iWorkbookRPT = WorkbookFactory.Create(sFormfile);
            //}
            //catch (Exception ex)
            //{
            //    MessageBox.Show(ex.Message+"\r\n导出报告失败！");
            //    return;
            //}
            ////复制模板文件内容
            //try
            //{
            //    int tempRPTSheets = iWorkbookRPT.NumberOfSheets;
            //    for (int i = 0; i < tempRPTSheets; ++i)
            //    {
            //        ISheet ish = iWorkbookRPT.GetSheetAt(i);
            //        ish.DisplayGridlines = true;
            //        ish.DisplayRowColHeadings = true;
            //    }
            //}
            //catch (Exception ex)
            //{
            //    MessageBox.Show(ex.Message + "\r\n导出报告失败！");
            //}

            #endregion


            //打开文件
            try
            {
                iWorkbookRPT = new HSSFWorkbook(new FileStream(Config.FormDir + Config.ExpRep10FormName, FileMode.Open, FileAccess.Read, FileShare.None));
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + "\r\n报告文件读取失败！");
                return;
            }

            #region 测试报告第1页
            try
            {
                int sheetIndex = iWorkbookRPT.GetSheetIndex("试验报告");
                ISheet sht0 = GetSheetSafe(iWorkbookRPT, sheetIndex);
                if (sht0 == null) return;
                string str = "";

                //单位名头
                IRow  row = (IRow )GetOrCreateRow(sht0,0);
                ICell cell = (ICell)GetOrCreateCell(row,0);
                cell.SetCellValue(Dev.CoName);
                //报告编号
                row = (IRow )GetOrCreateRow(sht0,2);
                cell = (ICell)GetOrCreateCell(row,3);
                cell.SetCellValue(ExpBRXDQ.RepNO);
                //报告日期
                cell = (ICell)GetOrCreateCell(row,15);
                cell.SetCellValue(ExpBRXDQ.RepTime.ToLongDateString());

                //试验编号
                row = (IRow )GetOrCreateRow(sht0,3);
                cell = (ICell)GetOrCreateCell(row,3);
                cell.SetCellValue(ExpBRXDQ.ExpNO);
                //检测日期
                cell = (ICell)GetOrCreateCell(row,15);
                cell.SetCellValue(ExpBRXDQ.CreatTime.ToLongDateString());
                //检测依据
                row = (IRow )GetOrCreateRow(sht0,4);
                cell = (ICell)GetOrCreateCell(row,3);
                if (Dev.IsStd2010)
                    str = "《GBT 5464-2010 建筑材料不燃性试验方法》";
                cell.SetCellValue(str);
                //检测单位
                row = (IRow )GetOrCreateRow(sht0,5);
                cell = (ICell)GetOrCreateCell(row,3);
                cell.SetCellValue(Dev.CoName);
                //实验室地址
                row = (IRow )GetOrCreateRow(sht0,6);
                cell = (ICell)GetOrCreateCell(row,3);
                cell.SetCellValue(Dev.LabAddr);
               //委托单位
                row = (IRow )GetOrCreateRow(sht0,7);
                cell = (ICell)GetOrCreateCell(row,3);
                cell.SetCellValue(ExpBRXDQ.WTDW);
                //委托单位地址
                row = (IRow )GetOrCreateRow(sht0,8);
                cell = (ICell)GetOrCreateCell(row,3);
                cell.SetCellValue(ExpBRXDQ.WTDWDZ);
                //生产厂家
                row = (IRow )GetOrCreateRow(sht0,9);
                cell = (ICell)GetOrCreateCell(row,3);
                cell.SetCellValue(ExpBRXDQ.SCCJ);
                //厂家厂址
                row = (IRow )GetOrCreateRow(sht0,10);
                cell = (ICell)GetOrCreateCell(row,3);
                cell.SetCellValue(ExpBRXDQ.CJCZ);

                //试样信息
                //样品名称
                row = (IRow )GetOrCreateRow(sht0,11);
                cell = (ICell)GetOrCreateCell(row,6);
                cell.SetCellValue(ExpBRXDQ.YPMC);
                //委托日期
                cell = (ICell)GetOrCreateCell(row,17);
                cell.SetCellValue(ExpBRXDQ.WTTime.ToLongDateString());
                //样品标识
                row = (IRow )GetOrCreateRow(sht0,12);
                cell = (ICell)GetOrCreateCell(row,6);
                cell.SetCellValue(ExpBRXDQ.ZPBS);
                //样品编号
                cell = (ICell)GetOrCreateCell(row,17);
                cell.SetCellValue(ExpBRXDQ.YPNO);
                //密度
                row = (IRow )GetOrCreateRow(sht0,13);
                cell = (ICell)GetOrCreateCell(row,6);
                cell.SetCellValue(ExpBRXDQ.MD);
                //面密度
                cell = (ICell)GetOrCreateCell(row,13);
                cell.SetCellValue(ExpBRXDQ.MMD);
                //厚度
                cell = (ICell)GetOrCreateCell(row,20);
                cell.SetCellValue(ExpBRXDQ.HD);
                //结构
                row = (IRow )GetOrCreateRow(sht0,14);
                cell = (ICell)GetOrCreateCell(row,6);
                cell.SetCellValue(ExpBRXDQ.JGXX);
                //状态调节信息
                row = (IRow )GetOrCreateRow(sht0,15);
                cell = (ICell)GetOrCreateCell(row,6);
                cell.SetCellValue(ExpBRXDQ.ZTTJ);
                //抽样程序
                row = (IRow )GetOrCreateRow(sht0,16);
                cell = (ICell)GetOrCreateCell(row,6);
                cell.SetCellValue(ExpBRXDQ.CYCX);

                //汇总测试数据
                for (int i = 0; i < 5; i++)
                {
                    row = (IRow )GetOrCreateRow(sht0,18+i);
                    //炉内温升
                    cell = (ICell)GetOrCreateCell(row,3);
                    cell.SetCellValue(ExpBRXDQ.SpList[i].TUp1);
                    //试样中心温升
                    cell = (ICell)GetOrCreateCell(row,6);
                    cell.SetCellValue(ExpBRXDQ.SpList[i].TscUp);
                    //试样表面温升
                    cell = (ICell)GetOrCreateCell(row,9);
                    cell.SetCellValue(ExpBRXDQ.SpList[i].TssUp);
                    //试样初始质量
                    cell = (ICell)GetOrCreateCell(row,12);
                    cell.SetCellValue(ExpBRXDQ.SpList[i].WeightBefore);
                    //试验后质量
                    cell = (ICell)GetOrCreateCell(row,15);
                    cell.SetCellValue(ExpBRXDQ.SpList[i].WeightFinal);
                    //质量损失率
                    cell = (ICell)GetOrCreateCell(row,18);
                    cell.SetCellValue(ExpBRXDQ.SpList[i].LostRatio);
                    //持续火焰总时长
                    cell = (ICell)GetOrCreateCell(row,21);
                    cell.SetCellValue(ExpBRXDQ.SpList[i].FireTimeSum);
                }

                if(Dev.EncryptRPT)
                    sht0.ProtectSheet("12345678");//设置密码保护
            }
            catch (Exception e)
            {
                MessageBox.Show(e.Message + "\r\n导出报告第1页失败！");
                throw;
            }

            #endregion


            #region 测试报告第2页
            try
            {
                int sheetIndex = iWorkbookRPT.GetSheetIndex("试验数据");
                ISheet sht0 = GetSheetSafe(iWorkbookRPT, sheetIndex);
                if (sht0 == null) return;
                string str;

                IRow  row = (IRow )GetOrCreateRow(sht0,0);
                ICell cell = (ICell)GetOrCreateCell(row,0);
              
                //各试样检测数据计算结果
                for (int i = 0; i < 5; i++)
                {
                    row = (IRow )GetOrCreateRow(sht0,3 + i);
                    //炉内，初始温度
                    cell = (ICell)GetOrCreateCell(row,2);
                    cell.SetCellValue(ExpBRXDQ.SpList[i].TStart1);
                    //炉内，最终温度
                    cell = (ICell)GetOrCreateCell(row,4);
                    cell.SetCellValue(ExpBRXDQ.SpList[i].TFinal1);
                    //炉内，温升
                    cell = (ICell)GetOrCreateCell(row,6);
                    cell.SetCellValue(ExpBRXDQ.SpList[i].TUp1);
                    //炉内，最高温度
                    cell = (ICell)GetOrCreateCell(row,8);
                    cell.SetCellValue(ExpBRXDQ.SpList[i].TMax1);
                    //火焰持续时间总计
                    cell = (ICell)GetOrCreateCell(row,10);
                    cell.SetCellValue(ExpBRXDQ.SpList[i].FireTimeSum);

                    //初始质量
                    cell = (ICell)GetOrCreateCell(row,12);
                    cell.SetCellValue(ExpBRXDQ.SpList[i].WeightBefore);
                    //试验后质量
                    cell = (ICell)GetOrCreateCell(row,14);
                    cell.SetCellValue(ExpBRXDQ.SpList[i].WeightFinal);
                    //质量损失率
                    cell = (ICell)GetOrCreateCell(row,16);
                    cell.SetCellValue(ExpBRXDQ.SpList[i].LostRatio);

                    //附加热电偶
                    cell = (ICell)GetOrCreateCell(row,18);
                    str = ExpBRXDQ.UseAddT ? "√" : "×";
                    cell.SetCellValue(str);
                    //试样中心，温升
                    cell = (ICell)GetOrCreateCell(row,20);
                    cell.SetCellValue(ExpBRXDQ.SpList[i].TscUp);
                    //试样中心，最终温度
                    cell = (ICell)GetOrCreateCell(row,22);
                    cell.SetCellValue(ExpBRXDQ.SpList[i].TscFinal);
                    //试样中心，最高温度
                    cell = (ICell)GetOrCreateCell(row,24);
                    cell.SetCellValue(ExpBRXDQ.SpList[i].TscMax);
                    //试样表面，温升
                    cell = (ICell)GetOrCreateCell(row,26);
                    cell.SetCellValue(ExpBRXDQ.SpList[i].TssUp);
                    //试样表面，最终温度
                    cell = (ICell)GetOrCreateCell(row,28);
                    cell.SetCellValue(ExpBRXDQ.SpList[i].TssFinal);
                    //试样表面，最高温度
                    cell = (ICell)GetOrCreateCell(row,30);
                    cell.SetCellValue(ExpBRXDQ.SpList[i].TssMax);
                }

                if(Dev.EncryptRPT)
                    sht0.ProtectSheet("12345678");//设置密码保护
            }
            catch (Exception e)
            {
                MessageBox.Show(e.Message + "\r\n导出报告第1页失败！");
                throw;
            }

            #endregion


            #region 测试报告第3-7页

            int indexStyle = iWorkbookRPT.GetSheetIndex("试样1");
            ISheet shtStyle = GetSheetSafe(iWorkbookRPT, indexStyle);
            if (shtStyle == null) return;
            IRow  row0;
            ICell cell0;
            
            ICellStyle style0 = (ICellStyle)iWorkbookRPT.CreateCellStyle();
            ICellStyle style1 = (ICellStyle)iWorkbookRPT.CreateCellStyle();
            ICellStyle style2 = (ICellStyle)iWorkbookRPT.CreateCellStyle();
            ICellStyle style3 = (ICellStyle)iWorkbookRPT.CreateCellStyle();
            ICellStyle style4 = (ICellStyle)iWorkbookRPT.CreateCellStyle();
            ICellStyle style5 = (ICellStyle)iWorkbookRPT.CreateCellStyle();
            ICellStyle style6 = (ICellStyle)iWorkbookRPT.CreateCellStyle();
            ICellStyle style7 = (ICellStyle)iWorkbookRPT.CreateCellStyle();

            IDataFormat dataformat = iWorkbookRPT.CreateDataFormat();

            row0 = (IRow )GetOrCreateRow(shtStyle,2);

            cell0 = (ICell)GetOrCreateCell(row0,0);
            style0.CloneStyleFrom(cell0.CellStyle);

            cell0 = (ICell)GetOrCreateCell(row0,1);
            style1.CloneStyleFrom(cell0.CellStyle);
            style2.DataFormat = dataformat.GetFormat("yyyy-MM-DD hh:mm:ss");

            cell0 = (ICell)GetOrCreateCell(row0,2);
            style2.CloneStyleFrom(cell0.CellStyle);

            cell0 = (ICell)GetOrCreateCell(row0,3);
            style3.CloneStyleFrom(cell0.CellStyle);
            style3.DataFormat = dataformat.GetFormat("0.00");

            cell0 = (ICell)GetOrCreateCell(row0,4);
            style4.CloneStyleFrom(cell0.CellStyle);
            style4.DataFormat = dataformat.GetFormat("0.00");

            cell0 = (ICell)GetOrCreateCell(row0,5);
            style5.CloneStyleFrom(cell0.CellStyle);
            style5.DataFormat = dataformat.GetFormat("0.00");

            cell0 = (ICell)GetOrCreateCell(row0,6);
            style6.CloneStyleFrom(cell0.CellStyle);
 
            cell0 = (ICell)GetOrCreateCell(row0,7);
            style7.CloneStyleFrom(cell0.CellStyle);

            for (int spNum = 1; spNum <= 5; spNum++)
            {
                try
                {
                    string sheetName = "试样" + spNum.ToString();
                    int sheetIndex = iWorkbookRPT.GetSheetIndex(sheetName);

                    ISheet sht = GetSheetSafe(iWorkbookRPT, sheetIndex);
                    if (sht == null) continue;
                    string str;

                    IRow  row = (IRow )GetOrCreateRow(sht,0);
                    ICell cell = (ICell)GetOrCreateCell(row,0);

                    if ((ExpBRXDQ.SpList[spNum - 1].RecList_All != null) && (ExpBRXDQ.SpList[spNum - 1].RecList_All.Count > 0))
                    {
                        //导出所有记录
                        int rowNum = 0;
                        for (int i = 0; i < ExpBRXDQ.SpList[spNum - 1].RecList_All.Count; i++)
                        {
                            rowNum = i + 2;
                            row = (IRow )GetOrCreateRow(sht,rowNum);
                            //序号
                            cell = (ICell)GetOrCreateCell(row,0);
                            cell.SetCellValue(ExpBRXDQ.SpList[spNum - 1].RecList_All[i].No);
                            cell.CellStyle = style0;
                            //采样时间
                            cell = (ICell)GetOrCreateCell(row,1);
                            cell.SetCellValue(ExpBRXDQ.SpList[spNum - 1].RecList_All[i].RecTime);
                            cell.CellStyle = style1;
                            //试验阶段
                            cell = (ICell)GetOrCreateCell(row,2);
                            switch (ExpBRXDQ.SpList[spNum - 1].RecList_All[i].Stage)
                            {
                                case Enums.TestStage.TCtl_Stage:
                                    str = "控温阶段";
                                    break;
                                case Enums.TestStage.Test_Stage:
                                    str = "测试阶段";
                                    break;
                                case Enums.TestStage.TestEnd_Stage:
                                    str = "测试完成";
                                    break;
                                default:
                                    str = "等待阶段";
                                    break;
                            }
                            cell.SetCellValue(str);
                            cell.CellStyle = style2;
                            //炉内温度
                            cell = (ICell)GetOrCreateCell(row,3);
                            cell.SetCellValue(ExpBRXDQ.SpList[spNum - 1].RecList_All[i].T1);
                            cell.CellStyle = style3;
                            //试样中心温度
                            cell = (ICell)GetOrCreateCell(row,4);
                            cell.SetCellValue(ExpBRXDQ.SpList[spNum - 1].RecList_All[i].Tsc);
                            cell.CellStyle = style4;
                            //试样表面温度
                            cell = (ICell)GetOrCreateCell(row,5);
                            cell.SetCellValue(ExpBRXDQ.SpList[spNum - 1].RecList_All[i].Tss);
                            cell.CellStyle = style5;
                            //有火焰
                            cell = (ICell)GetOrCreateCell(row,6); 
                            str = ExpBRXDQ.SpList[spNum - 1].RecList_All[i].IsFired ? "√" : "×";
                            cell.SetCellValue(str);
                            cell.CellStyle = style6;
                            //备注
                            cell = (ICell)GetOrCreateCell(row,7);
                            str = "";
                            cell.SetCellValue(str);
                            cell.CellStyle = style7;
                        }

                        ////单独导出30min试验记录
                        //int rowNumStart = rowNum + 1;
                        //for (int i = 0; i < ExpBRXDQ.SpList[spNum - 1].RecList_Test.Count; i++)
                        //{
                        //    rowNum = i + rowNumStart;
                        //    row = (IRow )GetOrCreateRow(sht,rowNum);
                        //    //序号
                        //    cell = (ICell)GetOrCreateCell(row,0);
                        //    cell.SetCellValue(ExpBRXDQ.SpList[spNum - 1].RecList_Test[i].No);
                        //    cell.CellStyle = style0;
                        //    //采样时间
                        //    cell = (ICell)GetOrCreateCell(row,1);
                        //    cell.SetCellValue(ExpBRXDQ.SpList[spNum - 1].RecList_Test[i].RecTime);
                        //    cell.CellStyle = style1;
                        //    //试验阶段
                        //    cell = (ICell)GetOrCreateCell(row,2);
                        //    switch (ExpBRXDQ.SpList[spNum - 1].RecList_Test[i].Stage)
                        //    {
                        //        case Enums.TestStage.TCtl_Stage:
                        //            str = "控温阶段";
                        //            break;
                        //        case Enums.TestStage.Test_Stage:
                        //            str = "测试阶段";
                        //            break;
                        //        case Enums.TestStage.TestEnd_Stage:
                        //            str = "测试完成";
                        //            break;
                        //        default:
                        //            str = "等待阶段";
                        //            break;
                        //    }
                        //    cell.SetCellValue(str);
                        //    cell.CellStyle = style2;
                        //    //炉内温度
                        //    cell = (ICell)GetOrCreateCell(row,3);
                        //    cell.SetCellValue(ExpBRXDQ.SpList[spNum - 1].RecList_Test[i].T1);
                        //    cell.CellStyle = style3;
                        //    //试样中心温度
                        //    cell = (ICell)GetOrCreateCell(row,4);
                        //    cell.SetCellValue(ExpBRXDQ.SpList[spNum - 1].RecList_Test[i].Tsc);
                        //    cell.CellStyle = style4;
                        //    //试样表面温度
                        //    cell = (ICell)GetOrCreateCell(row,5);
                        //    cell.SetCellValue(ExpBRXDQ.SpList[spNum - 1].RecList_Test[i].Tss);
                        //    cell.CellStyle = style5;
                        //    //有火焰
                        //    cell = (ICell)GetOrCreateCell(row,6);
                        //    str = ExpBRXDQ.SpList[spNum - 1].RecList_Test[i].IsFired ? "√" : "×";
                        //    cell.SetCellValue(str);
                        //    cell.CellStyle = style6;
                        //    //备注
                        //    cell = (ICell)GetOrCreateCell(row,7);
                        //    str = "";
                        //    cell.SetCellValue(str);
                        //    cell.CellStyle = style7;
                        //}
                    }

                    if (Dev.EncryptRPT)
                        sht.ProtectSheet("12345678");//设置密码保护
                }
                catch (Exception e)
                {
                    MessageBox.Show(e.Message + "\r\n试样" + spNum + "数据失败！");
                    throw;
                }

            }
            #endregion


            //数据最终导出
            try
            {
                iWorkbookRPT.GetCreationHelper().CreateFormulaEvaluator().EvaluateAll();        //强制更新公式
                FileStream streamRPT = File.OpenWrite(Config.RepDir + RptAimFile);
                iWorkbookRPT.Write(streamRPT);
                streamRPT.Flush();
                streamRPT.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + "\r\n导出报告失败！");
            }

            //打开报告所在文件夹
            System.Diagnostics.Process.Start("explorer.exe", Config.RepDir);
        }

        /// <summary>
        /// 保存测试试验报告（2026）
        /// </summary>
        private void SaveBRXRPT_2022()
        {
            IWorkbook iWorkbookRPT;

            #region 用NPOI复制模板法

            ////打开模板文件
            //try
            //{
            //    FileStream sFormfile = new FileStream(RptFormFolder+ RptFormFile, FileMode.Open, FileAccess.Read, FileShare.None);
            //    iWorkbookRPT = WorkbookFactory.Create(sFormfile);
            //}
            //catch (Exception ex)
            //{
            //    MessageBox.Show(ex.Message+"\r\n导出报告失败！");
            //    return;
            //}
            ////复制模板文件内容
            //try
            //{
            //    int tempRPTSheets = iWorkbookRPT.NumberOfSheets;
            //    for (int i = 0; i < tempRPTSheets; ++i)
            //    {
            //        ISheet ish = iWorkbookRPT.GetSheetAt(i);
            //        ish.DisplayGridlines = true;
            //        ish.DisplayRowColHeadings = true;
            //    }
            //}
            //catch (Exception ex)
            //{
            //    MessageBox.Show(ex.Message + "\r\n导出报告失败！");
            //}

            #endregion


            //打开文件
            try
            {
                iWorkbookRPT = new HSSFWorkbook(new FileStream(Config.FormDir + Config.ExpRep22FormName, FileMode.Open, FileAccess.Read, FileShare.None));
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + "\r\n报告文件读取失败！");
                return;
            }

            #region 测试报告第1页
            try
            {
                int sheetIndex = iWorkbookRPT.GetSheetIndex("试验报告");
                ISheet sht0 = GetSheetSafe(iWorkbookRPT, sheetIndex);
                if (sht0 == null) return;
                string str="";

                //单位名头
                IRow  row = (IRow )GetOrCreateRow(sht0,0);
                ICell cell = (ICell)GetOrCreateCell(row,0);
                cell.SetCellValue(Dev.CoName);
                //报告编号
                row = (IRow )GetOrCreateRow(sht0,2);
                cell = (ICell)GetOrCreateCell(row,3);
                cell.SetCellValue(ExpBRXDQ.RepNO);

                //试验编号
                row = (IRow )GetOrCreateRow(sht0,3);
                cell = (ICell)GetOrCreateCell(row,3);
                cell.SetCellValue(ExpBRXDQ.ExpNO);
                //检测日期
                cell = (ICell)GetOrCreateCell(row,15);
                cell.SetCellValue(ExpBRXDQ.CreatTime.ToLongDateString());
                //检测依据
                row = (IRow )GetOrCreateRow(sht0,4);
                cell = (ICell)GetOrCreateCell(row,3);
                if (Dev.IsStd2023)
                    str = "《GBT 5464-2026 建筑材料不燃性试验方法》";
                cell.SetCellValue(str);
                //检测单位
                row = (IRow )GetOrCreateRow(sht0,5);
                cell = (ICell)GetOrCreateCell(row,3);
                cell.SetCellValue(Dev.CoName);
                //实验室地址
                row = (IRow )GetOrCreateRow(sht0,6);
                cell = (ICell)GetOrCreateCell(row,3);
                cell.SetCellValue(Dev.LabAddr);
                //委托单位
                row = (IRow )GetOrCreateRow(sht0,7);
                cell = (ICell)GetOrCreateCell(row,3);
                cell.SetCellValue(ExpBRXDQ.WTDW);
                //委托日期
                cell = (ICell)GetOrCreateCell(row,15);
                cell.SetCellValue(ExpBRXDQ.WTTime.ToLongDateString());
                //委托单位地址
                row = (IRow )GetOrCreateRow(sht0,8);
                cell = (ICell)GetOrCreateCell(row,3);
                cell.SetCellValue(ExpBRXDQ.WTDWDZ);
                //生产厂家
                row = (IRow )GetOrCreateRow(sht0,9);
                cell = (ICell)GetOrCreateCell(row,3);
                cell.SetCellValue(ExpBRXDQ.SCCJ);
                //厂家厂址
                row = (IRow )GetOrCreateRow(sht0,10);
                cell = (ICell)GetOrCreateCell(row,3);
                cell.SetCellValue(ExpBRXDQ.CJCZ);


                //试样信息
                //样品名称
                row = (IRow )GetOrCreateRow(sht0,11);
                cell = (ICell)GetOrCreateCell(row,6);
                cell.SetCellValue(ExpBRXDQ.YPMC);
                //委托日期
                cell = (ICell)GetOrCreateCell(row,17);
                cell.SetCellValue(ExpBRXDQ.WTTime.ToLongDateString());
                //样品标识
                row = (IRow )GetOrCreateRow(sht0,12);
                cell = (ICell)GetOrCreateCell(row,6);
                cell.SetCellValue(ExpBRXDQ.ZPBS);
                //样品编号
                cell = (ICell)GetOrCreateCell(row,17);
                cell.SetCellValue(ExpBRXDQ.YPNO);
                //密度
                row = (IRow )GetOrCreateRow(sht0,13);
                cell = (ICell)GetOrCreateCell(row,6);
                cell.SetCellValue(ExpBRXDQ.MD);
                //面密度
                cell = (ICell)GetOrCreateCell(row,13);
                cell.SetCellValue(ExpBRXDQ.MMD);
                //厚度
                cell = (ICell)GetOrCreateCell(row,20);
                cell.SetCellValue(ExpBRXDQ.HD);
                //结构
                row = (IRow )GetOrCreateRow(sht0,14);
                cell = (ICell)GetOrCreateCell(row,6);
                cell.SetCellValue(ExpBRXDQ.JGXX);
                //状态调节信息
                row = (IRow )GetOrCreateRow(sht0,15);
                cell = (ICell)GetOrCreateCell(row,6);
                cell.SetCellValue(ExpBRXDQ.ZTTJ);
                //抽样程序
                row = (IRow )GetOrCreateRow(sht0,16);
                cell = (ICell)GetOrCreateCell(row,6);
                cell.SetCellValue(ExpBRXDQ.CYCX);

                ////试样信息
                ////样品标识
                //row = (IRow )GetOrCreateRow(sht0,11);
                //cell = (ICell)GetOrCreateCell(row,6);
                //cell.SetCellValue(ExpBRXDQ.ZPBS);
                ////密度
                //row = (IRow )GetOrCreateRow(sht0,12);
                //cell = (ICell)GetOrCreateCell(row,6);
                //cell.SetCellValue(ExpBRXDQ.MD);
                ////面密度
                //cell = (ICell)GetOrCreateCell(row,13);
                //cell.SetCellValue(ExpBRXDQ.MMD);
                ////厚度
                //cell = (ICell)GetOrCreateCell(row,20);
                //cell.SetCellValue(ExpBRXDQ.HD);
                ////结构
                //row = (IRow )GetOrCreateRow(sht0,13);
                //cell = (ICell)GetOrCreateCell(row,6);
                //cell.SetCellValue(ExpBRXDQ.JGXX);
                ////状态调节信息
                //row = (IRow )GetOrCreateRow(sht0,14);
                //cell = (ICell)GetOrCreateCell(row,6);
                //cell.SetCellValue(ExpBRXDQ.ZTTJ);
                ////抽样程序
                //row = (IRow )GetOrCreateRow(sht0,15);
                //cell = (ICell)GetOrCreateCell(row,6);
                //cell.SetCellValue(ExpBRXDQ.CYCX);

                //汇总测试数据
                for (int i = 0; i < 5; i++)
                {
                    row = (IRow )GetOrCreateRow(sht0,18 + i);
                    //炉内平均
                    cell = (ICell)GetOrCreateCell(row,3);
                    cell.SetCellValue(ExpBRXDQ.SpList[i].TUpAvg);
                    //试样中心温升
                    cell = (ICell)GetOrCreateCell(row,6);
                    cell.SetCellValue(ExpBRXDQ.SpList[i].TscUp);
                    //试样表面温升
                    cell = (ICell)GetOrCreateCell(row,9);
                    cell.SetCellValue(ExpBRXDQ.SpList[i].TssUp);
                    //试样初始质量
                    cell = (ICell)GetOrCreateCell(row,12);
                    cell.SetCellValue(ExpBRXDQ.SpList[i].WeightBefore);
                    //试验后质量
                    cell = (ICell)GetOrCreateCell(row,15);
                    cell.SetCellValue(ExpBRXDQ.SpList[i].WeightFinal);
                    //质量损失率
                    cell = (ICell)GetOrCreateCell(row,18);
                    cell.SetCellValue(ExpBRXDQ.SpList[i].LostRatio);
                    //持续火焰总时长
                    cell = (ICell)GetOrCreateCell(row,21);
                    cell.SetCellValue(ExpBRXDQ.SpList[i].FireTimeSum);
                }

                if (Dev.EncryptRPT)
                    sht0.ProtectSheet("12345678");//设置密码保护
            }
            catch (Exception e)
            {
                MessageBox.Show(e.Message + "\r\n导出报告第1页失败！");
                throw;
            }

            #endregion


            #region 测试报告第2页
            try
            {
                int sheetIndex = iWorkbookRPT.GetSheetIndex("试验数据");
                ISheet sht0 = GetSheetSafe(iWorkbookRPT, sheetIndex);
                if (sht0 == null) return;
                string str = "";

                IRow  row = (IRow )GetOrCreateRow(sht0,0);
                ICell cell = (ICell)GetOrCreateCell(row,0);

                //各试样检测数据计算结果
                for (int i = 0; i < 5; i++)
                {
                    row = (IRow )GetOrCreateRow(sht0,3 + i);
                    //炉内，初始温度1
                    cell = (ICell)GetOrCreateCell(row,1);
                    cell.SetCellValue(ExpBRXDQ.SpList[i].TStart1);
                    //炉内，初始温度2
                    cell = (ICell)GetOrCreateCell(row,2);
                    cell.SetCellValue(ExpBRXDQ.SpList[i].TStart2);
                    //炉内，初始平均
                    cell = (ICell)GetOrCreateCell(row,3);
                    cell.SetCellValue(ExpBRXDQ.SpList[i].TStartAvg);
                    //炉内，最终温度1
                    cell = (ICell)GetOrCreateCell(row,4);
                    cell.SetCellValue(ExpBRXDQ.SpList[i].TFinal1);
                    //炉内，最终温度2
                    cell = (ICell)GetOrCreateCell(row,5);
                    cell.SetCellValue(ExpBRXDQ.SpList[i].TFinal2);
                    //炉内，温升1
                    cell = (ICell)GetOrCreateCell(row,6);
                    cell.SetCellValue(ExpBRXDQ.SpList[i].TUp1);
                    //炉内，温升2
                    cell = (ICell)GetOrCreateCell(row,7);
                    cell.SetCellValue(ExpBRXDQ.SpList[i].TUp2);
                    //炉内，温升平均
                    cell = (ICell)GetOrCreateCell(row,8);
                    cell.SetCellValue(ExpBRXDQ.SpList[i].TUpAvg);
                    //炉内，最高温度1
                    cell = (ICell)GetOrCreateCell(row,9);
                    cell.SetCellValue(ExpBRXDQ.SpList[i].TMax1);
                    //炉内，最高温度2
                    cell = (ICell)GetOrCreateCell(row,10);
                    cell.SetCellValue(ExpBRXDQ.SpList[i].TMax2);
                    //火焰持续时间总计
                    cell = (ICell)GetOrCreateCell(row,11);
                    cell.SetCellValue(ExpBRXDQ.SpList[i].FireTimeSum);


                    row = (IRow )GetOrCreateRow(sht0,10 + i);
                    //初始质量
                    cell = (ICell)GetOrCreateCell(row,1);
                    cell.SetCellValue(ExpBRXDQ.SpList[i].WeightBefore);
                    //试验后质量
                    cell = (ICell)GetOrCreateCell(row,2);
                    cell.SetCellValue(ExpBRXDQ.SpList[i].WeightFinal);
                    //质量损失率
                    cell = (ICell)GetOrCreateCell(row,3);
                    cell.SetCellValue(ExpBRXDQ.SpList[i].LostRatio);

                    //附加热电偶
                    cell = (ICell)GetOrCreateCell(row,4);
                    str = ExpBRXDQ.UseAddT ? "√" : "×";
                    cell.SetCellValue(str);
                    //试样中心，温升
                    cell = (ICell)GetOrCreateCell(row,5);
                    cell.SetCellValue(ExpBRXDQ.SpList[i].TscUp);
                    //试样中心，最终温度
                    cell = (ICell)GetOrCreateCell(row,6);
                    cell.SetCellValue(ExpBRXDQ.SpList[i].TscFinal);
                    //试样中心，最高温度
                    cell = (ICell)GetOrCreateCell(row,7);
                    cell.SetCellValue(ExpBRXDQ.SpList[i].TscMax);
                    //试样表面，温升
                    cell = (ICell)GetOrCreateCell(row,8);
                    cell.SetCellValue(ExpBRXDQ.SpList[i].TssUp);
                    //试样表面，最终温度
                    cell = (ICell)GetOrCreateCell(row,9);
                    cell.SetCellValue(ExpBRXDQ.SpList[i].TssFinal);
                    //试样表面，最高温度
                    cell = (ICell)GetOrCreateCell(row,10);
                    cell.SetCellValue(ExpBRXDQ.SpList[i].TssMax);
                }

                if (Dev.EncryptRPT)
                    sht0.ProtectSheet("12345678");//设置密码保护
            }
            catch (Exception e)
            {
                MessageBox.Show(e.Message + "\r\n导出报告第1页失败！");
                throw;
            }

            #endregion


            #region 测试报告第3-7页

            int indexStyle = iWorkbookRPT.GetSheetIndex("试样1");
            ISheet shtStyle = GetSheetSafe(iWorkbookRPT, indexStyle);
            if (shtStyle == null) return;
            IRow  row0;
            ICell cell0;

            ICellStyle style0 = (ICellStyle)iWorkbookRPT.CreateCellStyle();
            ICellStyle style1 = (ICellStyle)iWorkbookRPT.CreateCellStyle();
            ICellStyle style2 = (ICellStyle)iWorkbookRPT.CreateCellStyle();
            ICellStyle style3 = (ICellStyle)iWorkbookRPT.CreateCellStyle();
            ICellStyle style4 = (ICellStyle)iWorkbookRPT.CreateCellStyle();
            ICellStyle style5 = (ICellStyle)iWorkbookRPT.CreateCellStyle();
            ICellStyle style6 = (ICellStyle)iWorkbookRPT.CreateCellStyle();
            ICellStyle style7 = (ICellStyle)iWorkbookRPT.CreateCellStyle();
            ICellStyle style8 = (ICellStyle)iWorkbookRPT.CreateCellStyle();

            IDataFormat dataformat = iWorkbookRPT.CreateDataFormat();

            row0 = (IRow )GetOrCreateRow(shtStyle,2);

            cell0 = (ICell)GetOrCreateCell(row0,0);
            style0.CloneStyleFrom(cell0.CellStyle);

            cell0 = (ICell)GetOrCreateCell(row0,1);
            style1.CloneStyleFrom(cell0.CellStyle);
            style2.DataFormat = dataformat.GetFormat("yyyy-MM-DD hh:mm:ss");

            cell0 = (ICell)GetOrCreateCell(row0,2);
            style2.CloneStyleFrom(cell0.CellStyle);

            cell0 = (ICell)GetOrCreateCell(row0,3);
            style3.CloneStyleFrom(cell0.CellStyle);
            style3.DataFormat = dataformat.GetFormat("0.00");

            cell0 = (ICell)GetOrCreateCell(row0,4);
            style4.CloneStyleFrom(cell0.CellStyle);
            style4.DataFormat = dataformat.GetFormat("0.00");

            cell0 = (ICell)GetOrCreateCell(row0,5);
            style5.CloneStyleFrom(cell0.CellStyle);
            style5.DataFormat = dataformat.GetFormat("0.00");

            cell0 = (ICell)GetOrCreateCell(row0,6);
            style6.CloneStyleFrom(cell0.CellStyle);
            style5.DataFormat = dataformat.GetFormat("0.00");

            cell0 = (ICell)GetOrCreateCell(row0,7);
            style7.CloneStyleFrom(cell0.CellStyle);

            cell0 = (ICell)GetOrCreateCell(row0,8);
            style8.CloneStyleFrom(cell0.CellStyle);

            for (int spNum = 1; spNum <= 5; spNum++)
            {
                try
                {
                    string sheetName = "试样" + spNum.ToString();
                    int sheetIndex = iWorkbookRPT.GetSheetIndex(sheetName);

                    ISheet sht = GetSheetSafe(iWorkbookRPT, sheetIndex);
                    if (sht == null) continue;
                    string str;

                    IRow  row = (IRow )GetOrCreateRow(sht,0);
                    ICell cell = (ICell)GetOrCreateCell(row,0);

                    if ((ExpBRXDQ.SpList[spNum - 1].RecList_Stb != null) && (ExpBRXDQ.SpList[spNum - 1].RecList_Stb.Count > 0))
                    {
                        int rowNum = 0;
                        for (int i = 0; i < ExpBRXDQ.SpList[spNum - 1].RecList_Stb.Count; i++)
                        {
                            rowNum = i + 2;
                            row = (IRow )GetOrCreateRow(sht,rowNum);
                            //序号
                            cell = (ICell)GetOrCreateCell(row,0);
                            cell.SetCellValue(ExpBRXDQ.SpList[spNum - 1].RecList_Stb[i].No);
                            cell.CellStyle = style0;
                            //采样时间
                            cell = (ICell)GetOrCreateCell(row,1);
                            cell.SetCellValue(ExpBRXDQ.SpList[spNum - 1].RecList_Stb[i].RecTime);
                            cell.CellStyle = style1;
                            //试验阶段
                            cell = (ICell)GetOrCreateCell(row,2);
                            switch (ExpBRXDQ.SpList[spNum - 1].RecList_Stb[i].Stage)
                            {
                                case Enums.TestStage.TCtl_Stage:
                                    str = "控温阶段";
                                    break;
                                case Enums.TestStage.Test_Stage:
                                    str = "测试阶段";
                                    break;
                                case Enums.TestStage.TestEnd_Stage:
                                    str = "测试完成";
                                    break;
                                default:
                                    str = "等待阶段";
                                    break;
                            }
                            cell.SetCellValue(str);
                            cell.CellStyle = style2;
                            //炉内温度1
                            cell = (ICell)GetOrCreateCell(row,3);
                            cell.SetCellValue(ExpBRXDQ.SpList[spNum - 1].RecList_Stb[i].T1);
                            cell.CellStyle = style3;
                            //炉内温度2
                            cell = (ICell)GetOrCreateCell(row,4);
                            cell.SetCellValue(ExpBRXDQ.SpList[spNum - 1].RecList_Stb[i].T2);
                            cell.CellStyle = style4;
                            //试样中心温度
                            cell = (ICell)GetOrCreateCell(row,5);
                            cell.SetCellValue(ExpBRXDQ.SpList[spNum - 1].RecList_Stb[i].Tsc);
                            cell.CellStyle = style5;
                            //试样表面温度
                            cell = (ICell)GetOrCreateCell(row,6);
                            cell.SetCellValue(ExpBRXDQ.SpList[spNum - 1].RecList_Stb[i].Tss);
                            cell.CellStyle = style6;
                            //有火焰
                            cell = (ICell)GetOrCreateCell(row,7);
                            str = ExpBRXDQ.SpList[spNum - 1].RecList_Stb[i].IsFired ? "√" : "×";
                            cell.SetCellValue(str);
                            cell.CellStyle = style7;
                            //备注
                            cell = (ICell)GetOrCreateCell(row,8);
                            str = "";
                            cell.SetCellValue(str);
                            cell.CellStyle = style8;
                        }

                        int rowNumStart = rowNum+1;
                        for (int i = 0; i < ExpBRXDQ.SpList[spNum - 1].RecList_Test.Count; i++)
                        {
                            rowNum = i + rowNumStart;
                            row = (IRow )GetOrCreateRow(sht,rowNum);
                            //序号
                            cell = (ICell)GetOrCreateCell(row,0);
                            cell.SetCellValue(ExpBRXDQ.SpList[spNum - 1].RecList_Test[i].No);
                            cell.CellStyle = style0;
                            //采样时间
                            cell = (ICell)GetOrCreateCell(row,1);
                            cell.SetCellValue(ExpBRXDQ.SpList[spNum - 1].RecList_Test[i].RecTime);
                            cell.CellStyle = style1;
                            //试验阶段
                            cell = (ICell)GetOrCreateCell(row,2);
                            switch (ExpBRXDQ.SpList[spNum - 1].RecList_Test[i].Stage)
                            {
                                case Enums.TestStage.TCtl_Stage:
                                    str = "控温阶段";
                                    break;
                                case Enums.TestStage.Test_Stage:
                                    str = "测试阶段";
                                    break;
                                case Enums.TestStage.TestEnd_Stage:
                                    str = "测试完成";
                                    break;
                                default:
                                    str = "等待阶段";
                                    break;
                            }
                            cell.SetCellValue(str);
                            cell.CellStyle = style2;
                            //炉内温度1
                            cell = (ICell)GetOrCreateCell(row,3);
                            cell.SetCellValue(ExpBRXDQ.SpList[spNum - 1].RecList_Test[i].T1);
                            cell.CellStyle = style3;
                            //炉内温度2
                            cell = (ICell)GetOrCreateCell(row,4);
                            cell.SetCellValue(ExpBRXDQ.SpList[spNum - 1].RecList_Test[i].T2);
                            cell.CellStyle = style4;
                            //试样中心温度
                            cell = (ICell)GetOrCreateCell(row,5);
                            cell.SetCellValue(ExpBRXDQ.SpList[spNum - 1].RecList_Test[i].Tsc);
                            cell.CellStyle = style5;
                            //试样表面温度
                            cell = (ICell)GetOrCreateCell(row,6);
                            cell.SetCellValue(ExpBRXDQ.SpList[spNum - 1].RecList_Test[i].Tss);
                            cell.CellStyle = style6;
                            //有火焰
                            cell = (ICell)GetOrCreateCell(row,7);
                            str = ExpBRXDQ.SpList[spNum - 1].RecList_Test[i].IsFired ? "√" : "×";
                            cell.SetCellValue(str);
                            cell.CellStyle = style7;
                            //备注
                            cell = (ICell)GetOrCreateCell(row,8);
                            str = "";
                            cell.SetCellValue(str);
                            cell.CellStyle = style8;
                        }
                    }

                    if (Dev.EncryptRPT)
                        sht.ProtectSheet("12345678");//设置密码保护
                }
                catch (Exception e)
                {
                    MessageBox.Show(e.Message + "\r\n试样" + spNum + "数据失败！");
                    throw;
                }

            }
            #endregion


            #region 测试报告第8-12页
            int[] rowQty = { 0, 0, 0, 0, 0, 0 };

            int indexStyle2 = iWorkbookRPT.GetSheetIndex("测试1");
            ISheet shtStyle2 = GetSheetSafe(iWorkbookRPT, indexStyle2);
            if (shtStyle2 == null) return;
            IRow  row02;
            ICell cell02;

            ICellStyle style20 = (ICellStyle)iWorkbookRPT.CreateCellStyle();
            ICellStyle style21 = (ICellStyle)iWorkbookRPT.CreateCellStyle();
            ICellStyle style22 = (ICellStyle)iWorkbookRPT.CreateCellStyle();
            ICellStyle style23 = (ICellStyle)iWorkbookRPT.CreateCellStyle();
            ICellStyle style24 = (ICellStyle)iWorkbookRPT.CreateCellStyle();
            ICellStyle style25 = (ICellStyle)iWorkbookRPT.CreateCellStyle();
            ICellStyle style26 = (ICellStyle)iWorkbookRPT.CreateCellStyle();
            ICellStyle style27 = (ICellStyle)iWorkbookRPT.CreateCellStyle();
            ICellStyle style28 = (ICellStyle)iWorkbookRPT.CreateCellStyle();

            IDataFormat dataformat2 = iWorkbookRPT.CreateDataFormat();

            row02 = (IRow )GetOrCreateRow(shtStyle,2);

            cell02 = (ICell)GetOrCreateCell(row02,0);
            style20.CloneStyleFrom(cell02.CellStyle);

            cell02 = (ICell)GetOrCreateCell(row02,1);
            style21.CloneStyleFrom(cell02.CellStyle);
            style21.DataFormat = dataformat2.GetFormat("0");

            cell02 = (ICell)GetOrCreateCell(row02,2);
            style22.CloneStyleFrom(cell02.CellStyle);

            cell02 = (ICell)GetOrCreateCell(row02,3);
            style23.CloneStyleFrom(cell02.CellStyle);
            style23.DataFormat = dataformat2.GetFormat("0.00");

            cell02 = (ICell)GetOrCreateCell(row02,4);
            style24.CloneStyleFrom(cell02.CellStyle);
            style24.DataFormat = dataformat2.GetFormat("0.00");

            cell02 = (ICell)GetOrCreateCell(row02,5);
            style25.CloneStyleFrom(cell02.CellStyle);
            style25.DataFormat = dataformat2.GetFormat("0.00");

            cell02 = (ICell)GetOrCreateCell(row02,6);
            style26.CloneStyleFrom(cell02.CellStyle);
            style25.DataFormat = dataformat2.GetFormat("0.00");

            cell02 = (ICell)GetOrCreateCell(row02,7);
            style27.CloneStyleFrom(cell02.CellStyle);

            cell02 = (ICell)GetOrCreateCell(row02,8);
            style28.CloneStyleFrom(cell02.CellStyle);

            for (int spNum = 1; spNum <= 5; spNum++)
            {
                try
                {
                    string sheetName = "测试" + spNum.ToString();
                    int sheetIndex = iWorkbookRPT.GetSheetIndex(sheetName);

                    ISheet sht = GetSheetSafe(iWorkbookRPT, sheetIndex);
                    if (sht == null) continue;
                    string str;

                    IRow  row = (IRow )GetOrCreateRow(sht,0);
                    ICell cell = (ICell)GetOrCreateCell(row,0);

                    if ((ExpBRXDQ.SpList[spNum - 1].RecList_Stb != null) && (ExpBRXDQ.SpList[spNum - 1].RecList_Stb.Count > 0))
                    {
                        int rowNum = 0;   
                        int rowNumStart = rowNum + 2;

                        DateTime startTime = DateTime.MinValue;
                        if (ExpBRXDQ.SpList[spNum - 1].RecList_Test.Count > 0)
                            startTime = ExpBRXDQ.SpList[spNum - 1].RecList_Test[0].RecTime;

                        for (int i = 0; i < ExpBRXDQ.SpList[spNum - 1].RecList_Test.Count; i++)
                        {
                            rowNum = i + rowNumStart;
                            row = (IRow )GetOrCreateRow(sht,rowNum);
                            //序号
                            cell = (ICell)GetOrCreateCell(row,0);
                            cell.SetCellValue(i+1);
                            cell.CellStyle = style20;
                            //时间
                            cell = (ICell)GetOrCreateCell(row,1);
                            cell.SetCellValue((ExpBRXDQ.SpList[spNum - 1].RecList_Test[i].RecTime- startTime).TotalSeconds);
                            cell.CellStyle = style21;                          

                            //炉内温度1
                            cell = (ICell)GetOrCreateCell(row,2);
                            cell.SetCellValue(ExpBRXDQ.SpList[spNum - 1].RecList_Test[i].T1);
                            cell.CellStyle = style23;
                            //炉内温度2
                            cell = (ICell)GetOrCreateCell(row,3);
                            cell.SetCellValue(ExpBRXDQ.SpList[spNum - 1].RecList_Test[i].T2);
                            cell.CellStyle = style24;
                            //试样中心温度
                            cell = (ICell)GetOrCreateCell(row,4);
                            cell.SetCellValue(ExpBRXDQ.SpList[spNum - 1].RecList_Test[i].Tsc);
                            cell.CellStyle = style25;
                            //试样表面温度
                            cell = (ICell)GetOrCreateCell(row,5);
                            cell.SetCellValue(ExpBRXDQ.SpList[spNum - 1].RecList_Test[i].Tss);
                            cell.CellStyle = style26;
                            //有火焰
                            cell = (ICell)GetOrCreateCell(row,6);
                            str = ExpBRXDQ.SpList[spNum - 1].RecList_Test[i].IsFired ? "√" : "×";
                            cell.SetCellValue(str);
                            cell.CellStyle = style27;
                            //备注
                            cell = (ICell)GetOrCreateCell(row,7);
                            str = "";
                            cell.SetCellValue(str);
                            cell.CellStyle = style28;

                            rowQty[spNum - 1]++;
                        }
                    }

                    if (Dev.EncryptRPT)
                        sht.ProtectSheet("12345678");//设置密码保护
                }
                catch (Exception e)
                {
                    MessageBox.Show(e.Message + "\r\n试样" + spNum + "数据失败！");
                    throw;
                }

            }
            #endregion


            #region 曲线页
            try
            {
                int sheetIndex13 = iWorkbookRPT.GetSheetIndex("曲线图");
                ISheet sht13 = GetSheetSafe(iWorkbookRPT, sheetIndex13);
                if (sht13 == null) return;

                IRow  row = (IRow )GetOrCreateRow(sht13,0);
                ICell cell = (ICell)GetOrCreateCell(row,0);
                cell.SetCellValue(rowQty[0]);

                cell = (ICell)GetOrCreateCell(row,1);
                cell.SetCellValue(rowQty[1]);

                cell = (ICell)GetOrCreateCell(row,2);
                cell.SetCellValue(rowQty[2]);

                cell = (ICell)GetOrCreateCell(row,3);
                cell.SetCellValue(rowQty[3]);

                cell = (ICell)GetOrCreateCell(row,4);
                cell.SetCellValue(rowQty[4]);

                if (Dev.EncryptRPT)
                    sht13.ProtectSheet("12345678");//设置密码保护
            }
            catch (Exception e)
            {
                MessageBox.Show(e.Message + "\r\n导出报告第1页失败！");
                throw;
            }

            #endregion

            //数据最终导出
            try
            {
                //   iWorkbookRPT.GetCreationHelper().CreateFormulaEvaluator().EvaluateAll();        //强制更新公式
                FileStream streamRPT = File.OpenWrite(Config.RepDir + RptAimFile);
                iWorkbookRPT.Write(streamRPT);
                streamRPT.Flush();
                streamRPT.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + "\r\n导出报告失败！");
            }

            //打开报告所在文件夹
            System.Diagnostics.Process.Start("explorer.exe", Config.RepDir);
        }
    }
}
