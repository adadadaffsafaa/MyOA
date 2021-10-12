namespace JC.Core.Data.Entity.Api.Finance
{
    public class ServiceFeeCollectEntity
    {
        /// <summary>
        /// 入账业务员
        /// </summary>
        public string entrybusiness { get; set; }

        /// <summary>
        /// 客户管理系统的组成员id
        /// </summary>
        public string shouquanid { get; set; }

        /// <summary>
        /// 次月到期总数
        /// </summary>
        public int totalnextmonthexpirecost { get; set; }

        /// <summary>
        /// 已到期总数
        /// </summary>
        public int totalexpirecost { get; set; }
    }
}
