using OfficeOpenXml;
using OfficeOpenXml.Style;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.IO;
using System.Linq;

namespace JC.Core.Infrastructure.Utilities
{
    public class EPPlusExcelExportHelper
    {
        public static string ExcelContentType
        {
            get
            {
                return "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
            }
        }

        /// <summary>
        /// List to DataTable
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="data"></param>
        /// <returns></returns>
        public static DataTable ListToDataTable<T>(List<T> data)
        {
            PropertyDescriptorCollection properties = TypeDescriptor.GetProperties(typeof(T));
            DataTable dataTable = new();
            for (int i = 0; i < properties.Count; i++)
            {
                PropertyDescriptor property = properties[i];
                dataTable.Columns.Add(property.Name, Nullable.GetUnderlyingType(property.PropertyType) ?? property.PropertyType);
            }
            object[] values = new object[properties.Count];
            foreach (T item in data)
            {
                for (int i = 0; i < values.Length; i++)
                {
                    values[i] = properties[i].GetValue(item);
                }
                dataTable.Rows.Add(values);
            }
            return dataTable;
        }

        /// <summary>
        ///  Export Excel
        /// </summary>
        /// <param name="dataTable">data source</param>
        /// <param name="heading">Workbook Worksheet</param>
        /// <param name="sheetName">表名</param>
        /// <param name="showSrNo">Whether to display the line number</param>
        /// <param name="columnsToTale">Columns to be exported</param>
        /// <returns></returns>
        public static byte[] ExportExcel(DataTable dataTable, string heading = "", string sheetName = "sheet1", bool showSrNo = false, params string[] columnsToTale)
        {
            byte[] reslut = null;
            using (ExcelPackage package = new())
            {
                ExcelWorksheet workSheet = package.Workbook.Worksheets.Add(string.Format("{0}数据", sheetName));
                int startRowFrom = string.IsNullOrEmpty(heading) ? 1 : 3;
                if (showSrNo)
                {
                    DataColumn dataColumn = dataTable.Columns.Add("#", typeof(int));
                    dataColumn.SetOrdinal(0);
                    int index = 1;
                    foreach (DataRow item in dataTable.Rows)
                    {
                        item[0] = index;
                        index++;
                    }
                }
                workSheet.Cells["A" + startRowFrom].LoadFromDataTable(dataTable, true);
                int columnIndex = 1;
                foreach (DataColumn item in dataTable.Columns)
                {
                    ExcelRange columnCells = workSheet.Cells[workSheet.Dimension.Start.Row, columnIndex, workSheet.Dimension.End.Row, columnIndex];
                    int maxLength = columnCells.Max(cell => cell.Value == null ? 1 : cell.Value.ToString().Count());
                    if (maxLength < 150)
                    {
                        workSheet.Column(columnIndex).AutoFit();
                    }
                    columnIndex++;
                }
                using (ExcelRange r = workSheet.Cells[startRowFrom, 1, startRowFrom, dataTable.Columns.Count])
                {
                    r.Style.Font.Color.SetColor(System.Drawing.Color.White);
                    r.Style.Font.Bold = true;
                    r.Style.Fill.PatternType = ExcelFillStyle.Solid;
                    r.Style.Fill.BackgroundColor.SetColor(System.Drawing.ColorTranslator.FromHtml("#3CB371")); // #1fb5ad #3CB371
                }
                using (ExcelRange r = workSheet.Cells[startRowFrom + 1, 1, startRowFrom + dataTable.Rows.Count, dataTable.Columns.Count])
                {
                    r.Style.Border.Top.Style = ExcelBorderStyle.Thin;
                    r.Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
                    r.Style.Border.Left.Style = ExcelBorderStyle.Thin;
                    r.Style.Border.Right.Style = ExcelBorderStyle.Thin;
                    r.Style.Border.Top.Color.SetColor(System.Drawing.Color.Black);
                    r.Style.Border.Bottom.Color.SetColor(System.Drawing.Color.Black);
                    r.Style.Border.Left.Color.SetColor(System.Drawing.Color.Black);
                    r.Style.Border.Right.Color.SetColor(System.Drawing.Color.Black);
                }
                for (int i = 0; i >= dataTable.Columns.Count - 1; i++)
                {
                    if (i == 0 && showSrNo)
                    {
                        continue;
                    }
                    if (!columnsToTale.Contains(dataTable.Columns[i].ColumnName))
                    {
                        workSheet.DeleteRow(i + 1);
                    }
                }
                if (!String.IsNullOrEmpty(heading))
                {
                    workSheet.Cells["A1"].Value = heading;
                    workSheet.Cells["A1"].Style.Font.Size = 20;
                    workSheet.InsertColumn(1, 1);
                    workSheet.InsertRow(1, 1);
                    workSheet.Column(1).Width = 5;
                }
                reslut = package.GetAsByteArray();
            }
            return reslut;
        }

        /// <summary>
        ///  Export Excel
        /// </summary>
        /// <param name="dataTable">data source</param>
        /// <param name="fileInfo">fileInfo</param>
        /// <param name="heading">Workbook Worksheet</param>
        /// <param name="sheetName">表名</param>
        /// <param name="showSrNo">Whether to display the line number</param>
        /// <param name="columnsToTale">Columns to be exported</param>
        /// <returns></returns>
        public static bool ExportExcel(DataTable dataTable, FileInfo fileInfo, string heading = "", string sheetName = "sheet1", bool showSrNo = false, params string[] columnsToTale)
        {
            bool flag = false;
            try
            {
                using (ExcelPackage package = new(fileInfo))
                {
                    ExcelWorksheet workSheet = package.Workbook.Worksheets.Add(string.Format("{0}数据", sheetName));
                    int startRowFrom = string.IsNullOrEmpty(heading) ? 1 : 3;
                    if (showSrNo)
                    {
                        DataColumn dataColumn = dataTable.Columns.Add("#", typeof(int));
                        dataColumn.SetOrdinal(0);
                        int index = 1;
                        foreach (DataRow item in dataTable.Rows)
                        {
                            item[0] = index;
                            index++;
                        }
                    }
                    workSheet.Cells["A" + startRowFrom].LoadFromDataTable(dataTable, true);
                    int columnIndex = 1;
                    foreach (DataColumn item in dataTable.Columns)
                    {
                        ExcelRange columnCells = workSheet.Cells[workSheet.Dimension.Start.Row, columnIndex, workSheet.Dimension.End.Row, columnIndex];
                        int maxLength = columnCells.Max(cell => cell.Value == null ? 1 : cell.Value.ToString().Count());
                        if (maxLength < 150)
                        {
                            workSheet.Column(columnIndex).AutoFit();
                        }
                        columnIndex++;
                    }
                    using (ExcelRange r = workSheet.Cells[startRowFrom, 1, startRowFrom, dataTable.Columns.Count])
                    {
                        r.Style.Font.Color.SetColor(System.Drawing.Color.White);
                        r.Style.Font.Bold = true;
                        r.Style.Fill.PatternType = ExcelFillStyle.Solid;
                        r.Style.Fill.BackgroundColor.SetColor(System.Drawing.ColorTranslator.FromHtml("#3CB371")); // #1fb5ad #3CB371
                    }
                    using (ExcelRange r = workSheet.Cells[startRowFrom + 1, 1, startRowFrom + dataTable.Rows.Count, dataTable.Columns.Count])
                    {
                        r.Style.Border.Top.Style = ExcelBorderStyle.Thin;
                        r.Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
                        r.Style.Border.Left.Style = ExcelBorderStyle.Thin;
                        r.Style.Border.Right.Style = ExcelBorderStyle.Thin;
                        r.Style.Border.Top.Color.SetColor(System.Drawing.Color.Black);
                        r.Style.Border.Bottom.Color.SetColor(System.Drawing.Color.Black);
                        r.Style.Border.Left.Color.SetColor(System.Drawing.Color.Black);
                        r.Style.Border.Right.Color.SetColor(System.Drawing.Color.Black);
                    }
                    for (int i = 0; i >= dataTable.Columns.Count - 1; i++)
                    {
                        if (i == 0 && showSrNo)
                        {
                            continue;
                        }
                        if (!columnsToTale.Contains(dataTable.Columns[i].ColumnName))
                        {
                            workSheet.DeleteRow(i + 1);
                        }
                    }
                    if (!String.IsNullOrEmpty(heading))
                    {
                        workSheet.Cells["A1"].Value = heading;
                        workSheet.Cells["A1"].Style.Font.Size = 20;
                        workSheet.InsertColumn(1, 1);
                        workSheet.InsertRow(1, 1);
                        workSheet.Column(1).Width = 5;
                    }
                    package.Save();
                }

                flag = true;
            }
            catch (Exception ex)
            {
                flag = false;
            }

            return flag;
        }

        /// <summary>
        /// 导出入账申请表
        /// </summary>
        /// <param name="dataTable">data source</param>
        /// <param name="fileInfo">fileInfo</param>
        /// <param name="customerUnit">客户名称</param>
        /// <param name="feeType">收款类型</param>
        /// <param name="smallMoney">小写金额</param>
        /// <param name="bigMoney">大写金额</param>
        /// <param name="businessContacts">业务联系人</param>
        /// <param name="heading">Workbook Worksheet</param>
        /// <param name="sheetName">表名</param>
        /// <param name="showSrNo">Whether to display the line number</param>
        /// <param name="columnsToTale">Columns to be exported</param>
        /// <returns></returns>

        public static bool ExportPaymentExcel(DataTable dataTable, FileInfo fileInfo, string customerUnit,string feeType, decimal smallMoney, string bigMoney, string businessContacts, string heading = "", string sheetName = "sheet1", bool showSrNo = false, params string[] columnsToTale)
        {
            bool flag = false;
            try
            {
                using (ExcelPackage package = new(fileInfo))
                {
                    ExcelWorksheet workSheet = package.Workbook.Worksheets.Add(string.Format("{0}数据", sheetName));
                    int startRowFrom = string.IsNullOrEmpty(heading) ? 6 : 9;
                    if (showSrNo)
                    {
                        DataColumn dataColumn = dataTable.Columns.Add("#", typeof(int));
                        dataColumn.SetOrdinal(0);
                        int index = 1;
                        foreach (DataRow item in dataTable.Rows)
                        {
                            item[0] = index;
                            index++;
                        }
                    }
                    workSheet.Cells["A" + startRowFrom].LoadFromDataTable(dataTable, true);
                    int columnIndex = 1;
                    foreach (DataColumn item in dataTable.Columns)
                    {
                        ExcelRange columnCells = workSheet.Cells[workSheet.Dimension.Start.Row, columnIndex, workSheet.Dimension.End.Row, columnIndex];
                        int maxLength = columnCells.Max(cell => cell.Value == null ? 1 : cell.Value.ToString().Count());
                        if (maxLength < 150)
                        {
                            workSheet.Column(columnIndex).AutoFit();
                        }
                        columnIndex++;
                    }
                    using (ExcelRange r = workSheet.Cells[startRowFrom, 1, startRowFrom, dataTable.Columns.Count])
                    {
                        r.Style.Font.Color.SetColor(System.Drawing.Color.White);
                        r.Style.Font.Bold = true;
                        r.Style.Fill.PatternType = ExcelFillStyle.Solid;
                        r.Style.Fill.BackgroundColor.SetColor(System.Drawing.ColorTranslator.FromHtml("#3CB371")); // #1fb5ad #3CB371
                    }
                    using (ExcelRange r = workSheet.Cells[startRowFrom + 1, 1, startRowFrom + dataTable.Rows.Count, dataTable.Columns.Count])
                    {
                        r.Style.Border.Top.Style = ExcelBorderStyle.Thin;
                        r.Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
                        r.Style.Border.Left.Style = ExcelBorderStyle.Thin;
                        r.Style.Border.Right.Style = ExcelBorderStyle.Thin;
                        r.Style.Border.Top.Color.SetColor(System.Drawing.Color.Black);
                        r.Style.Border.Bottom.Color.SetColor(System.Drawing.Color.Black);
                        r.Style.Border.Left.Color.SetColor(System.Drawing.Color.Black);
                        r.Style.Border.Right.Color.SetColor(System.Drawing.Color.Black);
                    }
                    for (int i = 0; i >= dataTable.Columns.Count - 1; i++)
                    {
                        if (i == 0 && showSrNo)
                        {
                            continue;
                        }
                        if (!columnsToTale.Contains(dataTable.Columns[i].ColumnName))
                        {
                            workSheet.DeleteRow(i + 1);
                        }
                    }
                    if (!String.IsNullOrEmpty(heading))
                    {
                        workSheet.Cells["A1"].Value = heading;
                        workSheet.Cells["A1"].Style.Font.Size = 20;
                        workSheet.InsertColumn(1, 1);
                        workSheet.InsertRow(1, 1);
                        workSheet.Column(1).Width = 5;
                    }
                    var dataTableNum = dataTable.Rows.Count;

                    workSheet.Cells["A1:M2"].Value = customerUnit;
                    workSheet.Cells["A1:M2"].Style.Font.Size = 16;//字体大小
                    workSheet.Cells["A1:M2"].Merge = true; //合并单元格
                    workSheet.Cells["A1:M2"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;//设置水平居中
                    workSheet.InsertColumn(1, 0);//插入列号，第一个参数为要插入到第几列，第二行参数为要插入几列
                    workSheet.InsertRow(1, 0);//插入行号，第一个参数为要插入到第几行，第二行参数为要插入几行

                    workSheet.Cells["A3:M3"].Value = DateTime.Now.ToString("yyyy") + "年所有车GPS到期明细表";
                    workSheet.Cells["A3:M3"].Style.Font.Size = 11;//字体大小
                    workSheet.Cells["A3:M3"].Merge = true; //合并单元格
                    workSheet.Cells["A3:M3"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;//设置水平居中
                    workSheet.InsertColumn(2, 0);//插入列号，第一个参数为要插入到第几列，第二行参数为要插入几列
                    workSheet.InsertRow(2, 0);//插入行号，第一个参数为要插入到第几行，第二行参数为要插入几行

                    workSheet.Cells["A4:M5"].Value = "    " + customerUnit + "GPS系统" + feeType + "，" + feeType + "明细如下：";
                    workSheet.Cells["A4:M5"].Style.Font.Size = 11; //字体大小
                    workSheet.Cells["A4:M5"].Merge = true; //合并单元格
                    workSheet.Cells["A4:M5"].Style.VerticalAlignment = ExcelVerticalAlignment.Center;//设置垂直居中
                    workSheet.InsertColumn(3, 0);//插入列号，第一个参数为要插入到第几列，第二行参数为要插入几列
                    workSheet.InsertRow(3, 0);//插入行号，第一个参数为要插入到第几行，第二行参数为要插入几行
                    
                    workSheet.Cells["C" + (dataTableNum + 7) + ":J" + (dataTableNum + 7)].Value = "GPS系统" + feeType;
                    workSheet.Cells["C" + (dataTableNum + 7) + ":J" + (dataTableNum + 7)].Style.Font.Size = 11;//字体大小
                    workSheet.Cells["C" + (dataTableNum + 7) + ":J" + (dataTableNum + 7)].Merge = true; //合并单元格
                    workSheet.Cells["C" + (dataTableNum + 7) + ":J" + (dataTableNum + 7)].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;//设置水平居中
                    workSheet.InsertColumn(dataTableNum + 7, 0);//插入列号，第一个参数为要插入到第几列，第二行参数为要插入几列
                    workSheet.InsertRow(dataTableNum + 7, 0);//插入行号，第一个参数为要插入到第几行，第二行参数为要插入几行

                    workSheet.Cells["K" + (dataTableNum + 7)].Value = "小写：";
                    workSheet.Cells["K" + (dataTableNum + 7)].Style.Font.Size = 11;//字体大小
                    workSheet.Cells["K" + (dataTableNum + 7)].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;//设置水平居中
                    workSheet.InsertColumn(dataTableNum + 7, 0);//插入列号，第一个参数为要插入到第几列，第二行参数为要插入几列
                    workSheet.InsertRow(dataTableNum + 7, 0);//插入行号，第一个参数为要插入到第几行，第二行参数为要插入几行

                    workSheet.Cells["L" + (dataTableNum + 7) + ":M" + (dataTableNum + 7)].Value = smallMoney;
                    workSheet.Cells["L" + (dataTableNum + 7) + ":M" + (dataTableNum + 7)].Style.Font.Size = 11;//字体大小
                    workSheet.Cells["L" + (dataTableNum + 7) + ":M" + (dataTableNum + 7)].Merge = true; //合并单元格
                    workSheet.Cells["L" + (dataTableNum + 7) + ":M" + (dataTableNum + 7)].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;//设置水平居中
                    workSheet.InsertColumn(dataTableNum + 7, 0);//插入列号，第一个参数为要插入到第几列，第二行参数为要插入几列
                    workSheet.InsertRow(dataTableNum + 7, 0);//插入行号，第一个参数为要插入到第几行，第二行参数为要插入几行

                    workSheet.Cells["C" + (dataTableNum + 8) + ":J" + (dataTableNum + 8)].Value = "注：1、平台账号：　　　　　　　　　　　　　　；开票：专票";
                    workSheet.Cells["C" + (dataTableNum + 8) + ":J" + (dataTableNum + 8)].Style.Font.Size = 11;//字体大小
                    workSheet.Cells["C" + (dataTableNum + 8) + ":J" + (dataTableNum + 8)].Merge = true; //合并单元格
                    workSheet.Cells["C" + (dataTableNum + 8) + ":J" + (dataTableNum + 8)].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;//设置水平居中
                    workSheet.InsertColumn(dataTableNum + 8, 0);//插入列号，第一个参数为要插入到第几列，第二行参数为要插入几列
                    workSheet.InsertRow(dataTableNum + 8, 0);//插入行号，第一个参数为要插入到第几行，第二行参数为要插入几行

                    workSheet.Cells["K" + (dataTableNum + 8)].Value = "大写：";
                    workSheet.Cells["K" + (dataTableNum + 8)].Style.Font.Size = 11;//字体大小
                    workSheet.Cells["K" + (dataTableNum + 8)].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;//设置水平居中
                    workSheet.InsertColumn(dataTableNum + 8, 0);//插入列号，第一个参数为要插入到第几列，第二行参数为要插入几列
                    workSheet.InsertRow(dataTableNum + 8, 0);//插入行号，第一个参数为要插入到第几行，第二行参数为要插入几行

                    workSheet.Cells["L" + (dataTableNum + 8) + ":M" + (dataTableNum + 8)].Value = bigMoney;
                    workSheet.Cells["L" + (dataTableNum + 8) + ":M" + (dataTableNum + 8)].Style.Font.Size = 11;//字体大小
                    workSheet.Cells["L" + (dataTableNum + 8) + ":M" + (dataTableNum + 8)].Merge = true; //合并单元格
                    workSheet.Cells["L" + (dataTableNum + 8) + ":M" + (dataTableNum + 8)].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;//设置水平居中
                    workSheet.InsertColumn(dataTableNum + 8, 0);//插入列号，第一个参数为要插入到第几列，第二行参数为要插入几列
                    workSheet.InsertRow(dataTableNum + 8, 0);//插入行号，第一个参数为要插入到第几行，第二行参数为要插入几行

                    workSheet.Cells["A" + (dataTableNum + 10) + ":M" + (dataTableNum + 10)].Value = "开户名称：海南佳创天狮科技有限公司";
                    workSheet.Cells["A" + (dataTableNum + 10) + ":M" + (dataTableNum + 10)].Style.Font.Size = 11;//字体大小
                    workSheet.Cells["A" + (dataTableNum + 10) + ":M" + (dataTableNum + 10)].Merge = true; //合并单元格
                    workSheet.Cells["A" + (dataTableNum + 10) + ":M" + (dataTableNum + 10)].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                    workSheet.InsertColumn(dataTableNum + 10, 0);//插入列号，第一个参数为要插入到第几列，第二行参数为要插入几列
                    workSheet.InsertRow(dataTableNum + 10, 0);//插入行号，第一个参数为要插入到第几行，第二行参数为要插入几行

                    workSheet.Cells["A" + (dataTableNum + 11) + ":M" + (dataTableNum + 11)].Value = "开户行：中国邮政银行丘海大道支行";
                    workSheet.Cells["A" + (dataTableNum + 11) + ":M" + (dataTableNum + 11)].Style.Font.Size = 11;//字体大小
                    workSheet.Cells["A" + (dataTableNum + 11) + ":M" + (dataTableNum + 11)].Merge = true; //合并单元格
                    workSheet.Cells["A" + (dataTableNum + 11) + ":M" + (dataTableNum + 11)].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                    workSheet.InsertColumn(dataTableNum + 11, 0);//插入列号，第一个参数为要插入到第几列，第二行参数为要插入几列
                    workSheet.InsertRow(dataTableNum + 11, 0);//插入行号，第一个参数为要插入到第几行，第二行参数为要插入几行

                    workSheet.Cells["A" + (dataTableNum + 12) + ":M" + (dataTableNum + 12)].Value = "账号：9460 05010046117918";
                    workSheet.Cells["A" + (dataTableNum + 12) + ":M" + (dataTableNum + 12)].Style.Font.Size = 11;//字体大小
                    workSheet.Cells["A" + (dataTableNum + 12) + ":M" + (dataTableNum + 12)].Merge = true; //合并单元格
                    workSheet.Cells["A" + (dataTableNum + 12) + ":M" + (dataTableNum + 12)].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                    workSheet.InsertColumn(dataTableNum + 12, 0);//插入列号，第一个参数为要插入到第几列，第二行参数为要插入几列
                    workSheet.InsertRow(dataTableNum + 12, 0);//插入行号，第一个参数为要插入到第几行，第二行参数为要插入几行

                    workSheet.Cells["A" + (dataTableNum + 13) + ":M" + (dataTableNum + 13)].Value = "业务联系人：" + businessContacts;
                    workSheet.Cells["A" + (dataTableNum + 13) + ":M" + (dataTableNum + 13)].Style.Font.Size = 11;//字体大小
                    workSheet.Cells["A" + (dataTableNum + 13) + ":M" + (dataTableNum + 13)].Merge = true; //合并单元格
                    workSheet.Cells["A" + (dataTableNum + 13) + ":M" + (dataTableNum + 13)].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                    workSheet.InsertColumn(dataTableNum + 13, 0);//插入列号，第一个参数为要插入到第几列，第二行参数为要插入几列
                    workSheet.InsertRow(dataTableNum + 13, 0);//插入行号，第一个参数为要插入到第几行，第二行参数为要插入几行

                    workSheet.Cells["I" + (dataTableNum + 15) + ":M" + (dataTableNum + 15)].Value = "海南佳创天狮科技有限公司";
                    workSheet.Cells["I" + (dataTableNum + 15) + ":M" + (dataTableNum + 15)].Style.Font.Size = 11;//字体大小
                    workSheet.Cells["I" + (dataTableNum + 15) + ":M" + (dataTableNum + 15)].Merge = true; //合并单元格
                    workSheet.Cells["I" + (dataTableNum + 15) + ":M" + (dataTableNum + 15)].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    workSheet.InsertColumn(dataTableNum + 15, 0);//插入列号，第一个参数为要插入到第几列，第二行参数为要插入几列
                    workSheet.InsertRow(dataTableNum + 15, 0);//插入行号，第一个参数为要插入到第几行，第二行参数为要插入几行

                    workSheet.Cells["I" + (dataTableNum + 16) + ":M" + (dataTableNum + 16)].Value = DateTime.Now.ToString("yyyy年MM月dd日");
                    workSheet.Cells["I" + (dataTableNum + 16) + ":M" + (dataTableNum + 16)].Style.Font.Size = 11;//字体大小
                    workSheet.Cells["I" + (dataTableNum + 16) + ":M" + (dataTableNum + 16)].Merge = true; //合并单元格
                    workSheet.Cells["I" + (dataTableNum + 16) + ":M" + (dataTableNum + 16)].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    workSheet.InsertColumn(dataTableNum + 16, 0);//插入列号，第一个参数为要插入到第几列，第二行参数为要插入几列
                    workSheet.InsertRow(dataTableNum + 16, 0);//插入行号，第一个参数为要插入到第几行，第二行参数为要插入几行
                   
                    package.Save();
                }

                flag = true;
            }
            catch (Exception ex)
            {
                flag = false;
            }

            return flag;
        }

        /// <summary>
        /// 导出付款申请表
        /// </summary>
        /// <param name="dataTable">data source</param>
        /// <param name="fileInfo">fileInfo</param>
        /// <param name="customerUnit">客户名称</param>
        /// <param name="feeType">收款类型</param>
        /// <param name="smallMoney">小写金额</param>
        /// <param name="bigMoney">大写金额</param>
        /// <param name="businessContacts">业务联系人</param>
        /// <param name="heading">Workbook Worksheet</param>
        /// <param name="sheetName">表名</param>
        /// <param name="showSrNo">Whether to display the line number</param>
        /// <param name="columnsToTale">Columns to be exported</param>
        /// <returns></returns>

        public static bool ExportPaymentRequestExcel(DataTable dataTable, FileInfo fileInfo, string customerUnit, string feeType, decimal smallMoney, string bigMoney, string businessContacts, string heading = "", string sheetName = "sheet1", bool showSrNo = false, params string[] columnsToTale)
        {
            bool flag = false;
            try
            {
                using (ExcelPackage package = new(fileInfo))
                {
                    ExcelWorksheet workSheet = package.Workbook.Worksheets.Add(string.Format("{0}数据", sheetName));
                    int startRowFrom = string.IsNullOrEmpty(heading) ? 6 : 9;
                    if (showSrNo)
                    {
                        DataColumn dataColumn = dataTable.Columns.Add("#", typeof(int));
                        dataColumn.SetOrdinal(0);
                        int index = 1;
                        foreach (DataRow item in dataTable.Rows)
                        {
                            item[0] = index;
                            index++;
                        }
                    }
                    workSheet.Cells["A" + startRowFrom].LoadFromDataTable(dataTable, true);
                    int columnIndex = 1;
                    foreach (DataColumn item in dataTable.Columns)
                    {
                        ExcelRange columnCells = workSheet.Cells[workSheet.Dimension.Start.Row, columnIndex, workSheet.Dimension.End.Row, columnIndex];
                        int maxLength = columnCells.Max(cell => cell.Value == null ? 1 : cell.Value.ToString().Count());
                        if (maxLength < 150)
                        {
                            workSheet.Column(columnIndex).AutoFit();
                        }
                        columnIndex++;
                    }
                    using (ExcelRange r = workSheet.Cells[startRowFrom, 1, startRowFrom, dataTable.Columns.Count])
                    {
                        r.Style.Font.Color.SetColor(System.Drawing.Color.White);
                        r.Style.Font.Bold = true;
                        r.Style.Fill.PatternType = ExcelFillStyle.Solid;
                        r.Style.Fill.BackgroundColor.SetColor(System.Drawing.ColorTranslator.FromHtml("#3CB371")); // #1fb5ad #3CB371
                    }
                    using (ExcelRange r = workSheet.Cells[startRowFrom + 1, 1, startRowFrom + dataTable.Rows.Count, dataTable.Columns.Count])
                    {
                        r.Style.Border.Top.Style = ExcelBorderStyle.Thin;
                        r.Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
                        r.Style.Border.Left.Style = ExcelBorderStyle.Thin;
                        r.Style.Border.Right.Style = ExcelBorderStyle.Thin;
                        r.Style.Border.Top.Color.SetColor(System.Drawing.Color.Black);
                        r.Style.Border.Bottom.Color.SetColor(System.Drawing.Color.Black);
                        r.Style.Border.Left.Color.SetColor(System.Drawing.Color.Black);
                        r.Style.Border.Right.Color.SetColor(System.Drawing.Color.Black);
                    }
                    for (int i = 0; i >= dataTable.Columns.Count - 1; i++)
                    {
                        if (i == 0 && showSrNo)
                        {
                            continue;
                        }
                        if (!columnsToTale.Contains(dataTable.Columns[i].ColumnName))
                        {
                            workSheet.DeleteRow(i + 1);
                        }
                    }
                    if (!String.IsNullOrEmpty(heading))
                    {
                        workSheet.Cells["A1"].Value = heading;
                        workSheet.Cells["A1"].Style.Font.Size = 20;
                        workSheet.InsertColumn(1, 1);
                        workSheet.InsertRow(1, 1);
                        workSheet.Column(1).Width = 5;
                    }
                    var dataTableNum = dataTable.Rows.Count;
                    int lastCol = dataTable.Columns.Count;
                    string lastColLetter = GetExcelColumnName(lastCol);

                    workSheet.Cells[$"A1:{lastColLetter}2"].Value = customerUnit;
                    workSheet.Cells[$"A1:{lastColLetter}2"].Merge = true;
                    workSheet.Cells[$"A1:{lastColLetter}2"].Style.Font.Size = 16;
                    workSheet.Cells[$"A1:{lastColLetter}2"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    workSheet.InsertColumn(1, 0);//插入列号，第一个参数为要插入到第几列，第二行参数为要插入几列
                    workSheet.InsertRow(1, 0);//插入行号，第一个参数为要插入到第几行，第二行参数为要插入几行

                    workSheet.Cells[$"A3:{lastColLetter}3"].Value = DateTime.Now.ToString("yyyy") + "年所有车GPS到期明细表";
                    workSheet.Cells[$"A3:{lastColLetter}3"].Merge = true;
                    workSheet.Cells[$"A3:{lastColLetter}3"].Style.Font.Size = 11;
                    workSheet.Cells[$"A3:{lastColLetter}3"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    workSheet.InsertColumn(2, 0);//插入列号，第一个参数为要插入到第几列，第二行参数为要插入几列
                    workSheet.InsertRow(2, 0);//插入行号，第一个参数为要插入到第几行，第二行参数为要插入几行

                    workSheet.Cells[$"A4:{lastColLetter}5"].Value = $"    {customerUnit}GPS系统{feeType}，{feeType}明细如下：";
                    workSheet.Cells[$"A4:{lastColLetter}5"].Merge = true;
                    workSheet.Cells[$"A4:{lastColLetter}5"].Style.Font.Size = 11;
                    workSheet.Cells[$"A4:{lastColLetter}5"].Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                    workSheet.InsertColumn(3, 0);//插入列号，第一个参数为要插入到第几列，第二行参数为要插入几列
                    workSheet.InsertRow(3, 0);//插入行号，第一个参数为要插入到第几行，第二行参数为要插入几行

                    workSheet.Cells["B" + (dataTableNum + 7) + ":E" + (dataTableNum + 7)].Value = "GPS系统" + feeType;
                    workSheet.Cells["B" + (dataTableNum + 7) + ":E" + (dataTableNum + 7)].Style.Font.Size = 11;//字体大小
                    workSheet.Cells["B" + (dataTableNum + 7) + ":E" + (dataTableNum + 7)].Merge = true; //合并单元格
                    workSheet.Cells["B" + (dataTableNum + 7) + ":E" + (dataTableNum + 7)].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;//设置水平居中
                    workSheet.InsertColumn(dataTableNum + 7, 0);//插入列号，第一个参数为要插入到第几列，第二行参数为要插入几列
                    workSheet.InsertRow(dataTableNum + 7, 0);//插入行号，第一个参数为要插入到第几行，第二行参数为要插入几行

                    workSheet.Cells["F" + (dataTableNum + 7)].Value = "小写：";
                    workSheet.Cells["F" + (dataTableNum + 7)].Style.Font.Size = 11;//字体大小
                    workSheet.Cells["F" + (dataTableNum + 7)].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;//设置水平居中
                    workSheet.InsertColumn(dataTableNum + 7, 0);//插入列号，第一个参数为要插入到第几列，第二行参数为要插入几列
                    workSheet.InsertRow(dataTableNum + 7, 0);//插入行号，第一个参数为要插入到第几行，第二行参数为要插入几行

                    workSheet.Cells[$"G{dataTableNum + 7}:{lastColLetter}{dataTableNum + 7}"].Value = smallMoney;
                    workSheet.Cells[$"G{dataTableNum + 7}:{lastColLetter}{dataTableNum + 7}"].Style.Font.Size = 11;//字体大小
                    workSheet.Cells[$"G{dataTableNum + 7}:{lastColLetter}{dataTableNum + 7}"].Merge = true; //合并单元格
                    workSheet.Cells[$"G{dataTableNum + 7}:{lastColLetter}{dataTableNum + 7}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;//设置水平居中
                    workSheet.InsertColumn(dataTableNum + 7, 0);//插入列号，第一个参数为要插入到第几列，第二行参数为要插入几列
                    workSheet.InsertRow(dataTableNum + 7, 0);//插入行号，第一个参数为要插入到第几行，第二行参数为要插入几行

                    workSheet.Cells["B" + (dataTableNum + 8) + ":E" + (dataTableNum + 8)].Value = "注：1、平台账号：　　　；开票：专票";
                    workSheet.Cells["B" + (dataTableNum + 8) + ":E" + (dataTableNum + 8)].Style.Font.Size = 11;//字体大小
                    workSheet.Cells["B" + (dataTableNum + 8) + ":E" + (dataTableNum + 8)].Merge = true; //合并单元格
                    workSheet.Cells["B" + (dataTableNum + 8) + ":E" + (dataTableNum + 8)].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;//设置水平居中
                    workSheet.InsertColumn(dataTableNum + 8, 0);//插入列号，第一个参数为要插入到第几列，第二行参数为要插入几列
                    workSheet.InsertRow(dataTableNum + 8, 0);//插入行号，第一个参数为要插入到第几行，第二行参数为要插入几行

                    workSheet.Cells["F" + (dataTableNum + 8)].Value = "大写：";
                    workSheet.Cells["F" + (dataTableNum + 8)].Style.Font.Size = 11;//字体大小
                    workSheet.Cells["F" + (dataTableNum + 8)].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;//设置水平居中
                    workSheet.InsertColumn(dataTableNum + 8, 0);//插入列号，第一个参数为要插入到第几列，第二行参数为要插入几列
                    workSheet.InsertRow(dataTableNum + 8, 0);//插入行号，第一个参数为要插入到第几行，第二行参数为要插入几行

                    workSheet.Cells[$"G{dataTableNum + 8}:{lastColLetter}{dataTableNum + 8}"].Value = bigMoney;
                    workSheet.Cells[$"G{dataTableNum + 8}:{lastColLetter}{dataTableNum + 8}"].Style.Font.Size = 11;//字体大小
                    workSheet.Cells[$"G{dataTableNum + 8}:{lastColLetter}{dataTableNum + 8}"].Merge = true; //合并单元格
                    workSheet.Cells[$"G{dataTableNum + 8}:{lastColLetter}{dataTableNum + 8}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;//设置水平居中
                    workSheet.InsertColumn(dataTableNum + 8, 0);//插入列号，第一个参数为要插入到第几列，第二行参数为要插入几列
                    workSheet.InsertRow(dataTableNum + 8, 0);//插入行号，第一个参数为要插入到第几行，第二行参数为要插入几行

                    workSheet.Cells[$"A{dataTableNum + 10}:{lastColLetter}{dataTableNum + 10}"].Value = "开户名称：海南佳创天狮科技有限公司";
                    workSheet.Cells[$"A{dataTableNum + 10}:{lastColLetter}{dataTableNum + 10}"].Style.Font.Size = 11;//字体大小
                    workSheet.Cells[$"A{dataTableNum + 10}:{lastColLetter}{dataTableNum + 10}"].Merge = true; //合并单元格
                    workSheet.Cells[$"A{dataTableNum + 10}:{lastColLetter}{dataTableNum + 10}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                    workSheet.InsertColumn(dataTableNum + 10, 0);//插入列号，第一个参数为要插入到第几列，第二行参数为要插入几列
                    workSheet.InsertRow(dataTableNum + 10, 0);//插入行号，第一个参数为要插入到第几行，第二行参数为要插入几行

                    workSheet.Cells[$"A{dataTableNum + 11}:{lastColLetter}{dataTableNum + 11}"].Value = "开户行：中国邮政银行丘海大道支行";
                    workSheet.Cells[$"A{dataTableNum + 11}:{lastColLetter}{dataTableNum + 11}"].Style.Font.Size = 11;//字体大小
                    workSheet.Cells[$"A{dataTableNum + 11}:{lastColLetter}{dataTableNum + 11}"].Merge = true; //合并单元格
                    workSheet.Cells[$"A{dataTableNum + 11}:{lastColLetter}{dataTableNum + 11}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                    workSheet.InsertColumn(dataTableNum + 11, 0);//插入列号，第一个参数为要插入到第几列，第二行参数为要插入几列
                    workSheet.InsertRow(dataTableNum + 11, 0);//插入行号，第一个参数为要插入到第几行，第二行参数为要插入几行

                    workSheet.Cells[$"A{dataTableNum + 12}:{lastColLetter}{dataTableNum + 12}"].Value = "账号：9460 05010046117918";
                    workSheet.Cells[$"A{dataTableNum + 12}:{lastColLetter}{dataTableNum + 12}"].Style.Font.Size = 11;//字体大小
                    workSheet.Cells[$"A{dataTableNum + 12}:{lastColLetter}{dataTableNum + 12}"].Merge = true; //合并单元格
                    workSheet.Cells[$"A{dataTableNum + 12}:{lastColLetter}{dataTableNum + 12}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                    workSheet.InsertColumn(dataTableNum + 12, 0);//插入列号，第一个参数为要插入到第几列，第二行参数为要插入几列
                    workSheet.InsertRow(dataTableNum + 12, 0);//插入行号，第一个参数为要插入到第几行，第二行参数为要插入几行

                    workSheet.Cells[$"A{dataTableNum + 13}:{lastColLetter}{dataTableNum + 13}"].Value = "业务联系人：" + businessContacts;
                    workSheet.Cells[$"A{dataTableNum + 13}:{lastColLetter}{dataTableNum + 13}"].Style.Font.Size = 11;//字体大小
                    workSheet.Cells[$"A{dataTableNum + 13}:{lastColLetter}{dataTableNum + 13}"].Merge = true; //合并单元格
                    workSheet.Cells[$"A{dataTableNum + 13}:{lastColLetter}{dataTableNum + 13}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                    workSheet.InsertColumn(dataTableNum + 13, 0);//插入列号，第一个参数为要插入到第几列，第二行参数为要插入几列
                    workSheet.InsertRow(dataTableNum + 13, 0);//插入行号，第一个参数为要插入到第几行，第二行参数为要插入几行

                    workSheet.Cells["A" + (dataTableNum + 15) + ":C" + (dataTableNum + 15)].Value = "海南佳创天狮科技有限公司(盖章)";
                    workSheet.Cells["A" + (dataTableNum + 15) + ":C" + (dataTableNum + 15)].Style.Font.Size = 11;//字体大小
                    workSheet.Cells["A" + (dataTableNum + 15) + ":C" + (dataTableNum + 15)].Merge = true; //合并单元格
                    workSheet.Cells["A" + (dataTableNum + 15) + ":C" + (dataTableNum + 15)].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    workSheet.InsertColumn(dataTableNum + 15, 0);//插入列号，第一个参数为要插入到第几列，第二行参数为要插入几列
                    workSheet.InsertRow(dataTableNum + 16, 0);//插入行号，第一个参数为要插入到第几行，第二行参数为要插入几行

                    workSheet.Cells[$"F{dataTableNum + 15}:{lastColLetter}{dataTableNum + 15}"].Value = customerUnit + "(盖章)";
                    workSheet.Cells[$"F{dataTableNum + 15}:{lastColLetter}{dataTableNum + 15}"].Style.Font.Size = 11;//字体大小
                    workSheet.Cells[$"F{dataTableNum + 15}:{lastColLetter}{dataTableNum + 15}"].Merge = true; //合并单元格
                    workSheet.Cells[$"F{dataTableNum + 15}:{lastColLetter}{dataTableNum + 15}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    workSheet.InsertColumn(dataTableNum + 15, 0);//插入列号，第一个参数为要插入到第几列，第二行参数为要插入几列
                    workSheet.InsertRow(dataTableNum + 15, 0);//插入行号，第一个参数为要插入到第几行，第二行参数为要插入几行

                    workSheet.Cells["A" + (dataTableNum + 16) + ":C" + (dataTableNum + 16)].Value = DateTime.Now.ToString("yyyy年MM月dd日");
                    workSheet.Cells["A" + (dataTableNum + 16) + ":C" + (dataTableNum + 16)].Style.Font.Size = 11;//字体大小
                    workSheet.Cells["A" + (dataTableNum + 16) + ":C" + (dataTableNum + 16)].Merge = true; //合并单元格
                    workSheet.Cells["A" + (dataTableNum + 16) + ":C" + (dataTableNum + 16)].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    workSheet.InsertColumn(dataTableNum + 16, 0);//插入列号，第一个参数为要插入到第几列，第二行参数为要插入几列
                    workSheet.InsertRow(dataTableNum + 17, 0);//插入行号，第一个参数为要插入到第几行，第二行参数为要插入几行

                    workSheet.Cells[$"F{dataTableNum + 16}:{lastColLetter}{dataTableNum + 16}"].Value = DateTime.Now.ToString("yyyy年MM月dd日");
                    workSheet.Cells[$"F{dataTableNum + 16}:{lastColLetter}{dataTableNum + 16}"].Style.Font.Size = 11;//字体大小
                    workSheet.Cells[$"F{dataTableNum + 16}:{lastColLetter}{dataTableNum + 16}"].Merge = true; //合并单元格
                    workSheet.Cells[$"F{dataTableNum + 16}:{lastColLetter}{dataTableNum + 16}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    workSheet.InsertColumn(dataTableNum + 16, 0);//插入列号，第一个参数为要插入到第几列，第二行参数为要插入几列
                    workSheet.InsertRow(dataTableNum + 16, 0);//插入行号，第一个参数为要插入到第几行，第二行参数为要插入几行

                    package.Save();
                }

                flag = true;
            }
            catch (Exception ex)
            {
                flag = false;
            }

            return flag;
        }

        private static string GetExcelColumnName(int columnNumber)
        {
            string columnName = "";
            while (columnNumber > 0)
            {
                int modulo = (columnNumber - 1) % 26;
                columnName = Convert.ToChar('A' + modulo) + columnName;
                columnNumber = (columnNumber - modulo) / 26;
            }
            return columnName;
        }

        /// <summary>
        ///  Export Excel
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="data"></param>
        /// <param name="heading"></param>
        /// <param name="sheetName"></param>
        /// <param name="isShowSlNo"></param>
        /// <param name="ColumnsToTake"></param>
        /// <returns></returns>
        public static byte[] ExportExcel<T>(List<T> data, string heading = "", string sheetName = "sheet1", bool isShowSlNo = false, params string[] ColumnsToTake)
        {
            return ExportExcel(ListToDataTable<T>(data), heading, sheetName, isShowSlNo, ColumnsToTake);
        }

        /// <summary>
        /// 根据文件路径名称，读取 Excel 文件,返回 Table 表数据
        /// </summary>
        /// <param name="filePathName">文件路径名称</param>
        /// <returns></returns>
        public static DataTable ImportExcel(string filePathName)
        {
            DataTable dt = new();
            DataColumn dc = new();
            using var package = new ExcelPackage(new FileInfo(filePathName));
            var sheet = package.Workbook.Worksheets[0];
            var colCount = sheet.Dimension.End.Column;
            var rowCount = sheet.Dimension.End.Row;

            for (int r = sheet.Dimension.Start.Row; r <= rowCount; r++)
            {
                if (r == 1)
                {
                    for (int j = sheet.Dimension.Start.Column; j <= colCount; j++)
                    {
                        var value = sheet.GetValue<string>(r, j);
                        dc = new DataColumn(value, typeof(string));
                        dt.Columns.Add(dc);
                    }
                }
                else
                {
                    DataRow vRow = dt.NewRow();
                    for (int c = sheet.Dimension.Start.Column; c <= colCount; c++)
                    {
                        var value = sheet.GetValue<string>(r, c);

                        if (value != null)
                        {
                            vRow[c-1] = value;
                        }
                    }
                    dt.Rows.Add(vRow);
                }
            }

            return dt;
        }
    }
}
