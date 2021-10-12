using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace JC.Core.Models.logging
{
    public class OperateLogDto
    {
        /// <summary>
        /// 初始化一个<see cref="OperateLog"/>类型的新实例
        /// </summary>
        public OperateLogDto()
        {
            DataLogs = new List<DataLogDto>();
        }

        /// <summary>
        /// Id
        /// </summary>
        public string Id { get; set; }
        
        /// <summary>
        /// 获取或设置 执行的功能名称
        /// </summary>
        [StringLength(100)]
        public string FunctionName { get; set; }

        /// <summary>
        /// 获取或设置 操作人信息
        /// </summary>
        public UserDto Operator { get; set; }

        /// <summary>
        /// 操作人真实姓名
        /// </summary>
        public string OperatorName { get; set; }

        /// <summary>
        /// 操作IP
        /// </summary>
        public string OperatorIp { get; set; }

        /// <summary>
        /// 创建日期
        /// </summary>
        [Description("创建日期")]
        public DateTime CreateDateTime { get; set; }

        public String CreateDateTimeString { get; set; }

        /// <summary>
        /// 获取或设置 数据日志集合
        /// </summary>
        public virtual ICollection<DataLogDto> DataLogs { get; set; }
    }
}
