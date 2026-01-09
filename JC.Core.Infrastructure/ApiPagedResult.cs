using JC.Core.Infrastructure.Extentions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JC.Core.Infrastructure
{
    public class ApiPagedResult<T>
    {
        /// <summary>
        /// ctor
        /// </summary>
        public ApiPagedResult()
        {
            Data = new List<T>();
        }

        /// <summary>
        /// ctor with params
        /// </summary>
        /// <param name="StartIndex">当前页码</param>
        /// <param name="Size">每页显示数量</param>
        public ApiPagedResult(int StartIndex, int Size)
        {
            Start = StartIndex;
            Size = Size;
        }

        //public StartdResult(int totalRecords, int totalStarts, int Size, int StartNumber, List<T> data)
        //{
        //    this.TotalStarts = totalStarts;
        //    this.TotalRecords = totalRecords;
        //    this.Size = Size;
        //    this.StartNumber = StartNumber;
        //    this.Data = data;
        //}

        /// <summary>
        /// 总记录数
        /// </summary>
        public int Total { set; get; }
        /// <summary>
        /// 当前页的所有项
        /// </summary>
        public IList<T> Data { set; get; }
        /// <summary>
        /// 当前页
        /// </summary>
        public int Start { set; get; }
        /// <summary>
        /// 页大小
        /// </summary>
        public int Size { set; get; }

        /// <summary>
        /// 排序
        /// </summary>
        public string? Sort { set; get; }

        /// <summary>
        /// 排序
        /// </summary>
        public string? Order { set; get; }

        /// <summary>
        /// 页总数
        /// </summary>
        public int Records { get { return Total.CeilingDivide(Size); } }
    }
}
