using System.Collections.Generic;
using System.Threading.Tasks;
using JC.Core.Infrastructure;
using JC.Core.Models;
using JC.Core.Models.Filters;
using HanSa.Core.Models.Sys;
using JC.Core.Data.Entity;

namespace JC.CoreInterfaces
{
    /// <summary>
    /// 用户契约
    /// </summary>
    public interface IUserService
    {

        /// <summary>
        /// 添加用户
        /// </summary>
        /// <param name="userAddDto">用户Dto</param>
        /// <param name="userName">操作人</param>
        /// <returns></returns>
        Task<string> AddAsync(UserAddDto userAddDto, string userName);

        /// <summary>
        /// 更新用户
        /// </summary>
        /// <param name="userUpdateDto">用户更新Dto</param>
        /// <returns></returns>
        Task<bool> UpdateAsync(UserUpdateDto userUpdateDto);

        /// <summary>
        /// 更新用户密码
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        Task<bool> UpdateUserPwdAsync(UserPwdDto dto);

        /// <summary>
        /// 根据主键查询模型
        /// </summary>
        /// <param name="id">主键</param>
        /// <returns></returns>
        Task<UserDto> FindAsync(string id);

        /// <summary>
        /// 根据钉钉上的用户Id查询模型
        /// </summary>
        /// <param name="DUserId">主键</param>
        /// <returns></returns>
        Task<UserDto> FindByDUserIdAsync(string DUserId);


        /// <summary>
        /// 登陆
        /// </summary>
        /// <param name="dto">登录信息</param>
        /// <returns></returns>
        Task<UserLoginDto> LoginAsync(LoginDto dto);


        /// <summary>
        /// 第三方登陆校验
        /// </summary>
        /// <param name="dto">登录信息</param>
        /// <returns></returns>
        Task<UserLoginDto> ThirdPartyLoginVerifyAsync(LoginDto dto, string secretKey);

        /// <summary>
        /// 批量删除
        /// </summary>
        /// <param name="ids">主键ID集合</param>
        /// <returns></returns>
        Task<bool> DeleteAsync(IEnumerable<string> ids);

        /// <summary>
        /// 用户角色授权
        /// </summary>
        /// <param name="userId">用户ID</param>
        /// <param name="roleId">角色ID</param>
        /// <returns></returns>
        Task<bool> GiveAsync(string userId, string roleId);

        /// <summary>
        /// 用户角色授权(钉钉)
        /// </summary>
        /// <param name="userId">用户ID</param>
        /// <param name="roleId">角色ID</param>
        /// <param name="userName">操作人</param>
        /// <returns></returns>
        Task<bool> GiveDingTalkAsync(string userId, string roleId,string userName);

        /// <summary>
        /// 用户角色取消
        /// </summary>
        /// <param name="userId">用户ID</param>
        /// <param name="roleId">角色ID</param>
        /// <returns></returns>
        Task<bool> CancelAsync(string userId, string roleId);

        /// <summary>
        /// 用户角色取消(钉钉)
        /// </summary>
        /// <param name="userId">用户ID</param>
        /// <param name="roleId">角色ID</param>
        /// <param name="userName">操作人</param>
        /// <returns></returns>
        Task<bool> CancelDingTalkAsync(string userId, string roleId, string userName);

        /// <summary>
        /// 分页搜索
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        Task<PagedResult<UserDto>> SearchAsync(UserFilters filters);

        /// <summary>
        /// 根据用户id查询是否拥有该菜单的权限
        /// </summary>
        /// <param name="userId">用户id</param>
        /// <returns></returns>
        Task<string[]> GetDingTalkAuthorityDataAsync(string userId);

        /// <summary>
        /// 是否拥有此权限
        /// </summary>
        /// <param name="userId">用户ID</param>
        /// <param name="url">url地址</param>
        /// <returns></returns>
        Task<bool> HasRightAsync(string userId, string url);

        /// <summary>
        /// 记录访问记录
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        Task<bool> VisitAsync(VisitDto dto);

        /// <summary>
        /// 检测是否存在用户名
        /// </summary>
        /// <param name="userId">用户ID，可以为空</param>
        /// <param name="loginName">用户名</param>
        /// <returns></returns>
        Task<bool> ExistsLoginNameAsync(string userId, string loginName);


        /// <summary>
        /// 分页搜索
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        Task<PagedResult<UserDto>> Search(BaseFilter filters);

        /// <summary>
        /// 校验密码是否正确
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="pwd"></param>
        /// <returns></returns>
        Task<bool> ExistsUserPwdAsync(string userId, string pwd);

        /// <summary>
        /// 获取组成员
        /// </summary>
        /// <param name="userId">用户ID</param>
        /// <returns></returns>
        Task<string[]> FindGroupUsersByUserId(string userId);

        /// <summary>
        /// 获取用户真实名称
        /// </summary>
        /// <param name="groupId">组ID</param>
        /// <returns></returns>
        Task<string[]> FindGroupUsersNameByUserId(string userId);

        /// <summary>
        /// 获取用户真实名称
        /// </summary>
        /// <param name="userIds">用户id集合</param>
        /// <returns></returns>
        Task<List<UserEntity>> GetUserByUserIds(List<string> userIds);
    }
}
