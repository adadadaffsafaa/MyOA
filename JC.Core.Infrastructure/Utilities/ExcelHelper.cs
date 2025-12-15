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
        /// 将DataTable数据导入到excel中
        /// </summary>
        /// <param name="data">要导入的数据</param>
        /// <param name="isColumnWritten">DataTable的列名是否要导入</param>
        /// <param name="sheetName">要导入的excel的sheet的名称</param>
        /// <returns>导入数据行数(包含列名那一行)</returns>
        public int DataTableToExcelCar(DataTable data, string sheetName, bool isColumnWritten, string screen, decimal? total, string chineseMoney, string name, string feeType)
        {
            int i;
            int j;
            int count;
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

                IRow row0 = sheet.CreateRow(0);
                ICell cel0 = row0.CreateCell(0);
                cel0.SetCellValue(sheetName);
                sheet.AddMergedRegion(new CellRangeAddress(0, 0, 0, data.Columns.Count - 1));//合并列  该方法的参数次序是：开始行号，结束行号，开始列号，结束列号。
                row0.Height = 30 * 30; //行高
                cel0.CellStyle = HeadStyle(workbook);

                ICell cel1i = row0.CreateCell(1);
                cel1i.CellStyle.BorderBottom = BorderStyle.Thin;
                cel1i.CellStyle.BorderLeft = BorderStyle.Thin;
                cel1i.CellStyle.BorderRight = BorderStyle.Thin;
                cel1i.CellStyle.BorderTop = BorderStyle.Thin;

                IRow rowAll = sheet.CreateRow(1);
                ICell celAll = rowAll.CreateCell(0);
                celAll.SetCellValue(DateTime.Now.ToString("yyyy") + "年所有车GPS到期明细");
                sheet.AddMergedRegion(new CellRangeAddress(1, 1, 0, data.Columns.Count - 1));//合并列  该方法的参数次序是：开始行号，结束行号，开始列号，结束列号。
                rowAll.Height = 20 * 30; //行高
                celAll.CellStyle = HeadStyle(workbook);

                IRow rowExplain = sheet.CreateRow(2);
                ICell celExplain = rowExplain.CreateCell(0);
                celExplain.SetCellValue(sheetName + "GPS系统" + feeType + "," + feeType + "明细如下：");
                sheet.AddMergedRegion(new CellRangeAddress(2, 2, 0, data.Columns.Count - 1));//合并列  该方法的参数次序是：开始行号，结束行号，开始列号，结束列号。
                rowExplain.Height = 20 * 30; //行高
                celExplain.CellStyle = HeadStyle(workbook);

                IRow rowa = sheet.CreateRow(3);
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
                // string aaa = "A2:H2";
                CellRangeAddress c = CellRangeAddress.ValueOf(screen);
                sheet.SetAutoFilter(c);
                count = 4;

                ICellStyle cellStyle = AllStyle(workbook);
                ICellStyle cellCarPay = AllCarPay(workbook);

                IRow row1 = sheet.CreateRow(data.Rows.Count + 4);
                ICell cel1a = row1.CreateCell(2);
                ICell cel1b = row1.CreateCell(8);
                ICell cel1c = row1.CreateCell(9);
                cel1a.SetCellValue("GPS系统" + feeType);
                cel1b.SetCellValue("小写:");
                cel1c.SetCellValue((int)total);
                sheet.AddMergedRegion(new CellRangeAddress(data.Rows.Count + 4, data.Rows.Count + 4, 2, 7));//合并列  该方法的参数次序是：开始行号，结束行号，开始列号，结束列号。
                sheet.AddMergedRegion(new CellRangeAddress(data.Rows.Count + 4, data.Rows.Count + 4, 9, 10));
                row1.Height = 15 * 30; //行高
                cel1a.CellStyle = HeadStyle(workbook);
                cel1b.CellStyle = HeadStyle(workbook);
                cel1c.CellStyle = HeadStyle(workbook);

                IRow row2 = sheet.CreateRow(data.Rows.Count + 5);
                ICell cel2 = row2.CreateCell(1);
                ICell cel2a = row2.CreateCell(8);
                ICell cel2b = row2.CreateCell(9);
                cel2a.SetCellValue("大写:");
                cel2.SetCellValue("注：1、平台账号：" + "　　　　　　　　　　　　　　　" + "; 开票:专票");
                cel2b.SetCellValue(chineseMoney);
                sheet.AddMergedRegion(new CellRangeAddress(data.Rows.Count + 5, data.Rows.Count + 5, 1, 7));//合并列  该方法的参数次序是：开始行号，结束行号，开始列号，结束列号。
                sheet.AddMergedRegion(new CellRangeAddress(data.Rows.Count + 5, data.Rows.Count + 5, 9, 10));
                row2.Height = 15 * 30; //行高
                cel2.CellStyle = HeadStyle(workbook);
                cel2a.CellStyle = HeadStyle(workbook);
                cel2b.CellStyle = HeadStyle(workbook);

                IRow row3 = sheet.CreateRow(data.Rows.Count + 7);
                ICell cel3a = row3.CreateCell(0);
                cel3a.SetCellValue("开户名称：海南佳创天狮科技有限公司");
                sheet.AddMergedRegion(new CellRangeAddress(data.Rows.Count + 7, data.Rows.Count + 7, 0, 10));//合并列  该方法的参数次序是：开始行号，结束行号，开始列号，结束列号。
                row3.Height = 15 * 30; //行高
                sheet.CreateRow(data.Rows.Count + 6).Height = 15 * 30;
                cel3a.CellStyle = cellCarPay;

                IRow row4 = sheet.CreateRow(data.Rows.Count + 8);
                ICell cel4a = row4.CreateCell(0);
                cel4a.SetCellValue("开户行：中国邮政银行丘海大道支行");
                sheet.AddMergedRegion(new CellRangeAddress(data.Rows.Count + 8, data.Rows.Count + 8, 0, 10));//合并列  该方法的参数次序是：开始行号，结束行号，开始列号，结束列号。
                row4.Height = 15 * 30; //行高
                cel4a.CellStyle = cellCarPay;

                IRow row5 = sheet.CreateRow(data.Rows.Count + 9);
                ICell cel5a = row5.CreateCell(0);
                cel5a.SetCellValue("账号：9460 05010046117918");
                sheet.AddMergedRegion(new CellRangeAddress(data.Rows.Count + 9, data.Rows.Count + 9, 0, 10));//合并列  该方法的参数次序是：开始行号，结束行号，开始列号，结束列号。
                row5.Height = 15 * 30; //行高
                cel5a.CellStyle = cellCarPay;

                IRow row6 = sheet.CreateRow(data.Rows.Count + 10);
                ICell cel6a = row6.CreateCell(0);
                cel6a.SetCellValue("业务联系人:" + name);
                sheet.AddMergedRegion(new CellRangeAddress(data.Rows.Count + 10, data.Rows.Count + 10, 0, 10));//合并列  该方法的参数次序是：开始行号，结束行号，开始列号，结束列号。
                row6.Height = 15 * 30; //行高
                cel6a.CellStyle = cellCarPay;

                IRow row7 = sheet.CreateRow(data.Rows.Count + 12);
                ICell cel7a = row7.CreateCell(6);
                cel7a.SetCellValue("海南佳创天狮科技有限公司");
                sheet.AddMergedRegion(new CellRangeAddress(data.Rows.Count + 12, data.Rows.Count + 12, 6, 10));//合并列  该方法的参数次序是：开始行号，结束行号，开始列号，结束列号。
                row7.Height = 15 * 30; //行高
                sheet.CreateRow(data.Rows.Count + 11).Height = 15 * 30;
                cel7a.CellStyle = cellStyle;

                IRow row8 = sheet.CreateRow(data.Rows.Count + 13);
                ICell cel8a = row8.CreateCell(6);
                cel8a.SetCellValue(DateTime.Now.ToString("D"));
                sheet.AddMergedRegion(new CellRangeAddress(data.Rows.Count + 13, data.Rows.Count + 13, 6, 10));//合并列  该方法的参数次序是：开始行号，结束行号，开始列号，结束列号。
                row8.Height = 15 * 30; //行高
                cel8a.CellStyle = cellStyle;

                for (i = 0; i < data.Rows.Count; ++i)
                {
                    IRow row = sheet.CreateRow(count);
                    row.Height = 20 * 20;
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
                        sheet.SetColumnWidth(j, 15 * 256);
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
                sheet.SetColumnWidth(10, 30 * 256);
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
        public ICellStyle AllCarPay(IWorkbook workbook)
        {
            ICellStyle tstyle = workbook.CreateCellStyle();//创建样式对象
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

        /// <summary>
        /// 验证导入的表列表头字段是否完全相同
        /// </summary>
        /// <param name="dt">导入表</param>
        /// <param name="columnString">验证的字段</param>
        /// <returns></returns>
        public static bool ColumnsEqulsColumnString(DataTable dt, string columnString)
        {
            bool flag = true;
            if (dt != null && !string.IsNullOrEmpty(columnString))
            {
                var dtColumnsStr = "";
                foreach(var item in dt.Columns)
                {
                    dtColumnsStr += item + ",";
                }

                if (dtColumnsStr != "")
                {
                    dtColumnsStr = dtColumnsStr.Remove(dtColumnsStr.LastIndexOf(","), 1);
                }

                if (!dtColumnsStr.Equals(columnString))
                {
                    flag = false;
                }

                return flag;
            }
            return false;
        }
        #endregion
    }
}
