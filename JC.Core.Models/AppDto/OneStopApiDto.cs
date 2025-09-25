using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JC.Core.Models.AppDto
{
    public class OneStopApiDto
    {
        /// <summary>
        /// 主键
        /// </summary>
        [Display(Name = "主键")]
        public String Id { get; set; }

        /// <summary>
        /// id集合
        /// </summary>
        [Display(Name = "id集合")]
        public List<String> IdList { get; set; }

        /// <summary>
        /// 创建人
        /// </summary>
        [Display(Name = "创建人")]
        public String Creator { get; set; }

        /// <summary>
        /// 一站式类型（1-过户、2-从业资格证、3-工商营业执照、4-年检、5-年审）
        /// </summary>
        [Display(Name = "一站式类型（1-过户、2-从业资格证、3-工商营业执照、4-年检、5-年审）")]
        public int OneStopType { get; set; }

        /// <summary>
        /// 所属人
        /// </summary>
        [Display(Name = "所属人")]
        public String BelongingBusiness { get; set; }

        /// <summary>
        /// 车牌号
        /// </summary>
        [Display(Name = "车牌号")]
        public String CarNum { get; set; }

        /// <summary>
        /// 名称
        /// </summary>
        [Display(Name = "名称")]
        public String Name { get; set; }

        /// <summary>
        /// 入账时间
        /// </summary>
        [Display(Name = "入账时间")]
        public DateTime EntryTime { get; set; }

        /// <summary>
        /// 入账金额
        /// </summary>
        [Display(Name = "入账金额")]
        public decimal EntryMoney { get; set; }

        /// <summary>
        /// 入账方式
        /// </summary>
        [Display(Name = "入账方式")]
        public String EntryType { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        [Display(Name = "备注")]
        public String Remarks { get; set; }

        /// <summary>
        /// 实际收款人
        /// </summary>
        [Display(Name = "实际收款人")]
        public String RealityCollectionPeople { get; set; }

        /// <summary>
        /// 保险系统id
        /// </summary>
        [Display(Name = "保险系统id")]
        public String InsurancePlatformId { get; set; }

        /// <summary>
        /// 账号
        /// </summary>
        [Display(Name = "账号")]
        public String LoginName { get; set; }

        /// <summary>
        /// 密码
        /// </summary>
        [Display(Name = "密码")]
        public String Password { get; set; }

        /// <summary>
        /// 密钥
        /// </summary>
        [Display(Name = "密钥")]
        public String Keys { get; set; }

    }
}
