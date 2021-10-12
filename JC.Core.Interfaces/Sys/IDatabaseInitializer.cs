using System.Threading.Tasks;

namespace JC.CoreInterfaces
{
    /// <summary>
    /// 数据库初始化契约
    /// </summary>
    public interface IDatabaseInitService
    {
        /// <summary>
        /// 初始化数据库数据
        /// </summary>
        Task<bool> InitAsync();

        /// <summary>
        /// 初始化路径码
        /// </summary>
        Task<bool> InitPathCodeAsync();

        /// <summary>
        /// 初始化省市区数据
        /// </summary>
        /// <returns></returns>
        Task<bool> InitAreas();

        /// <summary>
        /// 初始化日志功能
        /// </summary>
        /// <returns></returns>
        Task<bool> InitLogging();


        /// <summary>
        /// 初始化表字段功能
        /// </summary>
        /// <returns></returns>
        Task<bool> InitTableField();

        /// <summary>
        /// 初始化日志功能
        /// </summary>
        /// <returns></returns>
        Task<bool> InitMemoryCache();
    }
}
