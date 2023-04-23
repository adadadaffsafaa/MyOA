using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JC.Core.Data.Entity.Finance
{
    /// <summary>
    /// 修复基础资料数据库
    /// </summary>
    public class RepairBasicInformationEntity
    {

        /// <summary>
        /// Id
        /// </summary>
        [Description("id")]
        [MaxLength(20)]
        public string Id { get; set; }

        /// <summary>
        /// 车牌号
        /// </summary>
        [Description("车牌号")]
        [MaxLength(50)]
        public string CarNum { get; set; }

        /// <summary>
        /// 车载号（终端ID号）
        /// </summary>
        [Description("车载号")]
        [MaxLength(20)]
        public string TerminalID { get; set; }
    }
}
