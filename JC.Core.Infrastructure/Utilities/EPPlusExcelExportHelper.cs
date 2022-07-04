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
