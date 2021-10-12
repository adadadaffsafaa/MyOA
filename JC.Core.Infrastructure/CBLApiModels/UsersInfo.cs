using System;

namespace JC.Core.Infrastructure.CBLApiModels
{
    public class UsersInfo
    {
        /// <summary>
        /// 用户记录唯一编码
        /// </summary>
        public string USER_ID
        {
            get;
            set;
        }

        /// <summary>
        /// 用户登陆名称
        /// </summary>
        public string USER_NAME
        {
            get;
            set;
        }

        /// <summary>
        /// 用户昵称
        /// </summary>
        public string USER_NICKNAME
        {
            get;
            set;
        }

        /// <summary>
        /// 用户登陆口令
        /// </summary>
        public string PasswordHash
        {
            get;
            set;
        }

        /// <summary>
        /// 密码校验位
        /// </summary>
        public string SecurityStamp
        {
            get;
            set;
        }

        /// <summary>
        /// 用户联系电话
        /// </summary>
        public string PhoneNumber
        {
            get;
            set;
        }

        /// <summary>
        /// 用户隶属客户编码
        /// </summary>
        public string CUSTOMER_ID
        {
            get;
            set;
        }

        /// <summary>
        /// 用户类型(0默认标准客户;1出租车客户;2公交车客户;3商砼（混泥土）客户)
        /// </summary>
        public int USER_TYPE
        {
            get;
            set;
        }

        /// <summary>
        /// 用户状态(0:正常状态;1锁定状态)
        /// </summary>
        public int USER_STATE
        {
            get;
            set;
        }

        /// <summary>
        /// 用户等级
        /// </summary>
        public int USER_LEVEL
        {
            get;
            set;
        }

        /// <summary>
        /// 用户邮箱
        /// </summary>
        public string Email
        {
            get;
            set;
        }

        /// <summary>
        /// 用户角色编号
        /// </summary>
        public string ROLE_ID
        {
            get;
            set;
        }

        /// <summary>
        /// 使用期限
        /// </summary>
        public DateTime? SERVICE_TIME
        {
            get;
            set;
        }

        /// <summary>
        /// 创建用户唯一编号
        /// </summary>
        public string CREATE_USER_ID
        {
            get;
            set;
        }

        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime? CREATE_TIME
        {
            get;
            set;
        }

        /// <summary>
        /// 修改时间
        /// </summary>
        public DateTime? UPDATE_TIME
        {
            get;
            set;
        }

        public string Permission
        {
            get;
            set;
        }

        public byte ISDEL
        {
            get;
            set;
        }
    }
}
