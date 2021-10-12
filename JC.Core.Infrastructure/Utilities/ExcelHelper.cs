using System;
using System.Collections.Generic;
using System.Text;
using System.IO;
using System.Data;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using NPOI.HSSF.UserModel;
using NPOI.SS.Util;

namespace Jcts.Core.Infrastructure.Utilities
{
    public class ExcelHelper
    {
        private string fileName; //文件名
        private IWorkbook workbook;
        private FileStream fs = null;
        private bool disposed;

        public ExcelHelper(string fileName)
        {
            this.fileName = fileName;
            disposed = false;
        }
        #region 将DataTable数据导入到excel中  
        /// <summary>
        /// 将DataTable数据导入到excel中
        /// </summary>
        /// <param name="data">要导入的数据</param>
        /// <param name="isColumnWritten">DataTable的列名是否要导入</param>
        /// <param name="sheetName">要导入的excel的sheet的名称</param>
        /// <returns>导入数据行数(包含列名那一行)</returns>
        public int DataTableToExcel(DataTable data, string sheetName, bool isColumnWritten, string screen)
        {
            int i = 0;
            int j = 0;
            int count = 0;
            ISheet sheet = null;
            //HSSFWorkbook hwb = new HSSFWorkbook();
            MemoryStream ms = new MemoryStream();
            //sheet = hwb.CreateSheet();//默认是sheet0

            fs = new FileStream(fileName, FileMode.OpenOrCreate, FileAccess.ReadWrite);

            if (fileName.IndexOf(".xlsx") > 0) // 2007版本
                workbook = new XSSFWorkbook();
            else if (fileName.IndexOf(".xls") > 0) // 2003版本
                workbook = new HSSFWorkbook();

            try
            {
                if (workbook != null)
                {
                    sheet = workbook.CreateSheet(sheetName);

                }
                else
                {
                    return -1;
                }

                if (isColumnWritten == true) //写入DataTable的列名
                {
                    IRow row0 = sheet.CreateRow(0);
                    ICell cel0 = row0.CreateCell(0);
                    cel0.SetCellValue(sheetName + "表");
                    sheet.AddMergedRegion(new CellRangeAddress(0, 0, 0, data.Columns.Count - 1));//合并列  该方法的参数次序是：开始行号，结束行号，开始列号，结束列号。
                    row0.Height = 30 * 30; //行高
                    cel0.CellStyle = HeadStyle(workbook);
                    IRow rowa = sheet.CreateRow(1);
                    rowa.Height = 20 * 30;
                    ICellStyle style = ColumnmaneStyle(workbook);
                    //ICell celjj ;
                    for (j = 0; j < data.Columns.Count; ++j)
                    {
                        ICell celjj = rowa.CreateCell(j);
                        celjj.SetCellValue(data.Columns[j].ColumnName.ToString());
                        celjj.CellStyle = style;
                        sheet.SetColumnWidth(j, 15 * 256);
                    }
                    sheet.SetColumnWidth(10, 25 * 256);
                    sheet.SetColumnWidth(11, 25 * 256);
                    sheet.SetColumnWidth(12, 25 * 256);
                    // string aaa = "A2:H2";
                    CellRangeAddress c = CellRangeAddress.ValueOf(screen);
                    sheet.SetAutoFilter(c);
                    count = 2;


                }
                else
                {
                    count = 0;
                }
                //IRow row;
                //IRow currentRow;
                // row = sheet.CreateRow(count);
                // row.Height = 30 * 20;
                ICellStyle cellStyle = AllStyle(workbook);
                for (i = 0; i < data.Rows.Count; ++i)
                {
                    IRow row = sheet.CreateRow(count);
                    row.Height = 30 * 20;
                    for (j = 0; j < data.Columns.Count; ++j)
                    {

                        ICell celj = row.CreateCell(j);
                        celj.SetCellValue(data.Rows[i][j].ToString());
                        celj.CellStyle = cellStyle;
                        int columnWidth = sheet.GetColumnWidth(j) / 256;
                        for (int rowNum = 1; rowNum <= sheet.LastRowNum; rowNum++)
                        {
                            IRow currentRow;
                            //当前行未被使用过
                            if (sheet.GetRow(rowNum) == null)
                            {
                                currentRow = sheet.CreateRow(rowNum);
                            }
                            else
                            {
                                currentRow = sheet.GetRow(rowNum);
                            }

                            if (currentRow.GetCell(j) != null)
                            {
                                ICell currentCell = currentRow.GetCell(j);
                                int length = Encoding.Default.GetBytes(currentCell.ToString()).Length;
                                if (columnWidth < length)
                                {
                                    columnWidth = length;
                                }
                                if (columnWidth > 26)
                                {
                                    columnWidth = 45;
                                }

                            }
                        }
                        sheet.SetColumnWidth(j, columnWidth * 256);
                        //if (j!=11)
                        //{
                        //    sheet.SetColumnWidth(j, columnWidth * 256);
                        //}
                        //else
                        //{
                        //    //sheet.SetColumnWidth(j, columnWidth*10);
                        //    sheet.SetColumnWidth(j, 45 * 256);
                        //}

                    }
                    ++count;
                }
                workbook.Write(fs); //写入到excel
                fs.Close();
                return count;
            }
            catch (Exception ex)
            {
                fs.Close();
                Console.WriteLine("Exception: " + ex.Message);
                return -1;
            }
        }


        /// <summary>
        /// 将DataTable数据导入到excel中
        /// </summary>
        /// <param name="data">要导入的数据</param>
        /// <param name="isColumnWritten">DataTable的列名是否要导入</param>
        /// <param name="sheetName">要导入的excel的sheet的名称</param>
        /// <returns>导入数据行数(包含列名那一行)</returns>
        public int DataTableToExcelct(DataTable data, string sheetName, bool isColumnWritten, string screen)
        {
            int i = 0;
            int j = 0;
            int count = 0;
            ISheet sheet = null;
            //HSSFWorkbook hwb = new HSSFWorkbook();
            MemoryStream ms = new MemoryStream();
            //sheet = hwb.CreateSheet();//默认是sheet0

            fs = new FileStream(fileName, FileMode.OpenOrCreate, FileAccess.ReadWrite);

            if (fileName.IndexOf(".xlsx") > 0) // 2007版本
                workbook = new XSSFWorkbook();
            else if (fileName.IndexOf(".xls") > 0) // 2003版本
                workbook = new HSSFWorkbook();

            try
            {
                if (workbook != null)
                {
                    sheet = workbook.CreateSheet(sheetName);

                }
                else
                {
                    return -1;
                }

                if (isColumnWritten == true) //写入DataTable的列名
                {
                    IRow row0 = sheet.CreateRow(0);
                    ICell cel0 = row0.CreateCell(0);
                    cel0.SetCellValue(sheetName + "表");
                    sheet.AddMergedRegion(new CellRangeAddress(0, 0, 0, data.Columns.Count - 1));//合并列  该方法的参数次序是：开始行号，结束行号，开始列号，结束列号。
                    row0.Height = 30 * 30; //行高
                    cel0.CellStyle = HeadStyle(workbook);
                    IRow row = sheet.CreateRow(1);
                    row.Height = 20 * 30;
                    for (j = 0; j < data.Columns.Count; ++j)
                    {
                        ICell celj = row.CreateCell(j);
                        celj.SetCellValue(data.Columns[j].ColumnName.ToString());
                        celj.CellStyle = ColumnmaneStylect(workbook);
                        sheet.SetColumnWidth(j, 15 * 256);
                    }
                    sheet.SetColumnWidth(10, 25 * 256);
                    sheet.SetColumnWidth(11, 25 * 256);
                    sheet.SetColumnWidth(12, 25 * 256);
                    // string aaa = "A2:H2";
                    CellRangeAddress c = CellRangeAddress.ValueOf(screen);
                    sheet.SetAutoFilter(c);
                    count = 2;


                }
                else
                {
                    count = 0;
                }

                for (i = 0; i < data.Rows.Count; ++i)
                {
                    IRow row = sheet.CreateRow(count);
                    row.Height = 30 * 20;
                    for (j = 0; j < data.Columns.Count; ++j)
                    {
                        ICell celj = row.CreateCell(j);
                        celj.SetCellValue(data.Rows[i][j].ToString());
                        celj.CellStyle = AllStylect(workbook);
                        int columnWidth = sheet.GetColumnWidth(j) / 256;
                        for (int rowNum = 1; rowNum <= sheet.LastRowNum; rowNum++)
                        {
                            IRow currentRow;
                            //当前行未被使用过
                            if (sheet.GetRow(rowNum) == null)
                            {
                                currentRow = sheet.CreateRow(rowNum);
                            }
                            else
                            {
                                currentRow = sheet.GetRow(rowNum);
                            }

                            if (currentRow.GetCell(j) != null)
                            {
                                ICell currentCell = currentRow.GetCell(j);
                                int length = Encoding.Default.GetBytes(currentCell.ToString()).Length;
                                if (columnWidth < length)
                                {
                                    columnWidth = length;
                                }
                            }
                        }
                        sheet.SetColumnWidth(j, columnWidth * 230);
                    }
                    ++count;
                }
                workbook.Write(fs); //写入到excel
                fs.Close();
                return count;
            }
            catch (Exception ex)
            {
                fs.Close();
                Console.WriteLine("Exception: " + ex.Message);
                return -1;
            }
        }

        /// <summary>
        /// 大标题
        /// </summary>
        /// <param name="hwb"></param>
        /// <returns></returns>
        public ICellStyle HeadStyle(IWorkbook workbook)
        {
            ICellStyle tstyle = workbook.CreateCellStyle();//创建样式对象
            tstyle.Alignment = HorizontalAlignment.Center;
            tstyle.VerticalAlignment = VerticalAlignment.Center;
            IFont font = workbook.CreateFont(); //创建一个字体样式对象
            font.FontName = "宋体"; //和excel里面的字体对应
            //font.Color = new HSSFColor.Pink()();//颜色参考NPOI的颜色对照表(替换掉PINK())
            //font.IsItalic = true; //斜体
            font.FontHeightInPoints = 16;//字体大小
            font.Boldweight = short.MaxValue;//字体加粗
            tstyle.SetFont(font); //将字体样式赋给样式对象
            tstyle.BorderBottom = BorderStyle.Thin;
            tstyle.BorderLeft = BorderStyle.Thin;
            tstyle.BorderRight = BorderStyle.Thin;
            tstyle.BorderTop = BorderStyle.Thin;
            return tstyle;
        }

        /// <summary>
        /// 列名
        /// </summary>
        /// <param name="hwb"></param>
        /// <returns></returns>
        public ICellStyle ColumnmaneStyle(IWorkbook workbook)
        {
            ICellStyle tstyle = workbook.CreateCellStyle();//创建样式对象
            tstyle.Alignment = HorizontalAlignment.Center;
            tstyle.VerticalAlignment = VerticalAlignment.Center;
            IFont font = workbook.CreateFont(); //创建一个字体样式对象
            font.FontName = "宋体"; //和excel里面的字体对应
            //font.Color = new HSSFColor.Pink()();//颜色参考NPOI的颜色对照表(替换掉PINK())
            //font.IsItalic = true; //斜体
            font.FontHeightInPoints = 12;//字体大小
            font.Boldweight = short.MaxValue;//字体加粗
            tstyle.SetFont(font); //将字体样式赋给样式对象
            tstyle.BorderBottom = BorderStyle.Thin;
            tstyle.BorderLeft = BorderStyle.Thin;
            tstyle.BorderRight = BorderStyle.Thin;
            tstyle.BorderTop = BorderStyle.Thin;
            return tstyle;
        }

        /// <summary>
        /// 列名
        /// </summary>
        /// <param name="hwb"></param>
        /// <returns></returns>
        public ICellStyle ColumnmaneStylect(IWorkbook workbook)
        {
            ICellStyle tstyle = workbook.CreateCellStyle();//创建样式对象
            tstyle.Alignment = HorizontalAlignment.Center;
            tstyle.VerticalAlignment = VerticalAlignment.Center;
            IFont font = workbook.CreateFont(); //创建一个字体样式对象
            font.FontName = "宋体"; //和excel里面的字体对应
            //font.Color = new HSSFColor.Pink()();//颜色参考NPOI的颜色对照表(替换掉PINK())
            //font.IsItalic = true; //斜体
            font.FontHeightInPoints = 8;//字体大小
            font.Boldweight = short.MaxValue;//字体加粗
            tstyle.SetFont(font); //将字体样式赋给样式对象
            tstyle.BorderBottom = BorderStyle.Thin;
            tstyle.BorderLeft = BorderStyle.Thin;
            tstyle.BorderRight = BorderStyle.Thin;
            tstyle.BorderTop = BorderStyle.Thin;
            return tstyle;
        }

        /// <summary>
        /// 单元格
        /// </summary>
        /// <param name="hwb"></param>
        /// <returns></returns>
        public ICellStyle AllStyle(IWorkbook workbook)
        {
            ICellStyle tstyle = workbook.CreateCellStyle();//创建样式对象
            tstyle.Alignment = HorizontalAlignment.Center;
            tstyle.VerticalAlignment = VerticalAlignment.Center;
            IFont font = workbook.CreateFont(); //创建一个字体样式对象
            font.FontName = "宋体"; //和excel里面的字体对应
            //font.Color = new HSSFColor.Pink()();//颜色参考NPOI的颜色对照表(替换掉PINK())
            //font.IsItalic = true; //斜体
            font.FontHeightInPoints = 10;//字体大小
            //font.Boldweight = short.MaxValue;//字体加粗
            tstyle.SetFont(font); //将字体样式赋给样式对象
            tstyle.WrapText = true;//自动换行 
            tstyle.BorderBottom = BorderStyle.Thin;
            tstyle.BorderLeft = BorderStyle.Thin;
            tstyle.BorderRight = BorderStyle.Thin;
            tstyle.BorderTop = BorderStyle.Thin;
            return tstyle;
        }

        /// <summary>
        /// 单元格
        /// </summary>
        /// <param name="hwb"></param>
        /// <returns></returns>
        public ICellStyle AllStylect(IWorkbook workbook)
        {
            ICellStyle tstyle = workbook.CreateCellStyle();//创建样式对象
            tstyle.Alignment = HorizontalAlignment.Center;
            tstyle.VerticalAlignment = VerticalAlignment.Center;
            IFont font = workbook.CreateFont(); //创建一个字体样式对象
            font.FontName = "宋体"; //和excel里面的字体对应
            //font.Color = new HSSFColor.Pink()();//颜色参考NPOI的颜色对照表(替换掉PINK())
            //font.IsItalic = true; //斜体
            font.FontHeightInPoints = 10;//字体大小
            //font.Boldweight = short.MaxValue;//字体加粗
            tstyle.SetFont(font); //将字体样式赋给样式对象
            tstyle.WrapText = true;//自动换行 
            tstyle.BorderBottom = BorderStyle.Thin;
            tstyle.BorderLeft = BorderStyle.Thin;
            tstyle.BorderRight = BorderStyle.Thin;
            tstyle.BorderTop = BorderStyle.Thin;
            return tstyle;
        }



        #endregion
        #region 从excel导入
        /// <summary>
        /// 将excel中的数据导入到DataTable中
        /// </summary>
        /// <param name="fileName">文件名</param>
        /// <param name="sheetName">excel工作薄sheet的名称</param>
        /// <param name="isFirstRowColumn">第一行是否是DataTable的列名</param>
        /// <param name="Sfile">文件流</param>
        /// <returns>返回的DataTable</returns>
        public static DataTable ExcelToDataTable(string fileName, string sheetName, bool isFirstRowColumn, Stream Sfile)
        {
            ISheet sheet = null;
            DataTable data = new DataTable();
            int startRow = 0;
            try
            {
                //fs = new FileStream(fileName, FileMode.Open, FileAccess.Read);
                if (fileName.IndexOf(".xlsx") > 0) // 2007版本
                {
                    XSSFWorkbook xSSFWorkbook = new XSSFWorkbook(Sfile);
                    if (sheetName != null)
                    {
                        sheet = xSSFWorkbook.GetSheet(sheetName);
                        if (sheet == null) //如果没有找到指定的sheetName对应的sheet，则尝试获取第一个sheet
                        {
                            sheet = xSSFWorkbook.GetSheetAt(0);
                        }
                    }
                    else
                    {
                        sheet = xSSFWorkbook.GetSheetAt(0);
                    }
                }


                else if (fileName.IndexOf(".xls") > 0) // 2003版本
                {
                    HSSFWorkbook hSSFWorkbook = new HSSFWorkbook(Sfile);
                    if (sheetName != null)
                    {
                        sheet = hSSFWorkbook.GetSheet(sheetName);
                        if (sheet == null) //如果没有找到指定的sheetName对应的sheet，则尝试获取第一个sheet
                        {
                            sheet = hSSFWorkbook.GetSheetAt(0);
                        }
                    }
                    else
                    {
                        sheet = hSSFWorkbook.GetSheetAt(0);
                    }
                }

                if (sheet != null)
                {
                    var name = sheet.SheetName;

                    IRow firstRow = sheet.GetRow(1);
                    int cellCount = firstRow.LastCellNum; //    

                    if (isFirstRowColumn)
                    {
                        for (int i = firstRow.FirstCellNum; i < cellCount; ++i)
                        {
                            ICell cell = firstRow.GetCell(i);
                            if (cell != null)
                            {
                                string cellValue = cell.StringCellValue;
                                if (cellValue != "")
                                {
                                    DataColumn column = new DataColumn(cellValue);
                                    data.Columns.Add(column);
                                }
                            }
                        }
                        startRow = sheet.FirstRowNum + 1;
                    }
                    else
                    {
                        startRow = sheet.FirstRowNum;
                    }

                    //最后一行的标号
                    int rowCount = sheet.LastRowNum;
                    //第一行的标号

                    for (int i = startRow; i <= rowCount; ++i)
                    {
                        IRow row = sheet.GetRow(i);
                        if (row == null) continue; //没有数据的行默认是null　　　　　　　

                        DataRow dataRow = data.NewRow();
                        for (int j = row.FirstCellNum; j < data.Columns.Count; ++j)
                        {
                            if (row.GetCell(j) != null) //同理，没有数据的单元格都默认是null
                                dataRow[j] = row.GetCell(j).ToString();
                        }
                        data.Rows.Add(dataRow);
                    }
                }

                return data;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Exception: " + ex.Message);
                return null;
            }
        }
        #endregion
        #region 判断导入excel列字段是否符合

        /// <summary>
        /// 验证加油记录表列表字段  间隔符用英文，
        /// </summary>
        /// <param name="dt">导入表</param>
        /// <param name="columnString">验证的字段</param>
        /// <returns></returns>
        public static bool ContainAllColumns(DataTable dt, string columnString)
        {
            bool flag = true;
            if (dt != null && !string.IsNullOrEmpty(columnString))
            {
                string[] list = columnString.Split(',');
                foreach (string str in list)
                {
                    if (!(string.IsNullOrEmpty(str) || dt.Columns.Contains(str)))
                    {
                        flag = false;
                    }
                }
                return flag;
            }
            return flag = false;
        }
        #endregion
    }
}
