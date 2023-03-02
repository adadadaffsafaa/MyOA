namespace JC.Core.Data.Entity.Api.Install
{
    /// <summary>
    /// 安装单汇总部门动态内容
    /// </summary>
    public class InstallGroupInfoApi
    {
        /// <summary>
        /// 业务员名称
        /// </summary>
        public string name { get; set; }

        /// <summary>
        /// 客户管理系统的组成员id
        /// </summary>
        public string shouquanid { get; set; }

        /// <summary>
        /// 业务员id
        /// </summary>
        public string bussinessId { get; set; }

        /// <summary>
        /// 已安装车辆数
        /// </summary>
        public int installcars { get; set; }
    }
}
