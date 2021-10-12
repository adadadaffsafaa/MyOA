namespace JC.Core.Infrastructure.CBLApiModels
{
    public class MotorCade
    {
        /// <summary>
        /// 车队唯一编码
        /// </summary>
        public string MOTORCADE_ID
        {
            get;
            set;
        }

        /// <summary>
        /// 下发用户编码
        /// </summary>
        public string USER_ID
        {
            get;
            set;
        }

        /// <summary>
        /// 客户编码[隶属客户]
        /// </summary>
        public string CUSTOMER_ID
        {
            get;
            set;
        }

        /// <summary>
        /// 车队名称
        /// </summary>
        public string MOTORCADE_NAME
        {
            get;
            set;
        }

        /// <summary>
        /// 车队描述
        /// </summary>
        public string MOTORCADE_DESC
        {
            get;
            set;
        }
    }
}
