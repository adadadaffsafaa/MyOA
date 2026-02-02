using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using JC.Core.Data;
using JC.Core.Data.Entity;
using JC.Core.Infrastructure;
using JC.CoreInterfaces;
using JC.Core.Models;
using JC.Core.Models.Enum;
using JC.Core.Models.Filters;
using JC.Core.Infrastructure.Extentions;
using Microsoft.EntityFrameworkCore;
using System;
using JctsSafe.Core.Infrastructure.Utilities;
using HanSa.Core.Models.Sys;
using JC.Core.Interfaces;
using JC.Core.Data.Entity.DingTalkConfiguration;
using log4net;
using JC.Core.Infrastructure.Utilities;
using JC.Core.Data.Entity.Sys;

namespace JC.CoreServices.AppServices
{
    /// <summary>
    /// 用户实现类
    /// </summary>
    public class UserService : IUserService
    {
        private readonly MySQLContext _context;
        private readonly IMapper _mapper;
        private readonly IUsersGroupRelationService _usersGroupRelationService;
        private readonly ITGroupService _tGroupService;
        private ILog log = LogManager.GetLogger(Constants.Log4net.RepositoryName, Constants.Log4net.LoggerName);

        /// <summary>
        /// ctor
        /// </summary>
        /// <param name="context"></param>
        /// <param name="mapper"></param>
        public UserService(MySQLContext context, IMapper mapper, IUsersGroupRelationService usersGroupRelationService, ITGroupService tGroupService)
        {
            _mapper = mapper;
            _context = context;
            _usersGroupRelationService = usersGroupRelationService;
            _tGroupService = tGroupService;
        }

        /// <summary>
        /// 添加用户
        /// </summary>
        /// <param name="userAddDto">用户Dto</param>
        /// <param name="userName">操作人</param>
        /// <returns></returns>
        public async Task<string> AddAsync(UserAddDto userAddDto, string userName)
        {
            bool flag = false;
            string userId = "";

            using (Microsoft.EntityFrameworkCore.Storage.IDbContextTransaction transaction = _context.Database.BeginTransaction())
            {
                UserEntity entity = _mapper.Map<UserAddDto, UserEntity>(userAddDto);
                entity.Init();
                userId = entity.Id;

                entity.UserState = "在职";
                entity.Creator = userName;
                if (entity.UserRoles.AnyOne())
                {
                    entity.UserRoles.ForEach(r => r.UserId = entity.Id);
                }
                entity.Password = entity.Password.ToMd5();
                _context.Users.Add(entity);

                if (userAddDto.IsParticipateStats)
                {
                    UserChangeContentEntity userChangeContent = new();
                    userChangeContent.Init();
                    userChangeContent.Creator = userName;
                    userChangeContent.UserName = userAddDto.RealName;
                    userChangeContent.UserId = userId;
                    userChangeContent.DepartmentId = userAddDto.DepartmentId;
                    userChangeContent.StartTime = DateTime.Now;
                    userChangeContent.UserState = "在职";
                    var getDepartments = await _context.Departments.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == userAddDto.DepartmentId);
                    if(getDepartments != null)
                    {
                        userChangeContent.DepartmentName = getDepartments.Name;
                    }

                    _context.UserChangeContent.Add(userChangeContent);
                }

                flag = await _context.SaveChangesAsync() > 0;

                transaction.Commit();
            }

            return flag ? userId : string.Empty;
        }

        /// <summary>
        /// 更新用户
        /// </summary>
        /// <param name="userUpdateDto">用户更新Dto</param>
        /// <returns></returns>
        public async Task<bool> UpdateAsync(UserUpdateDto userUpdateDto)
        {
            bool flag = false;
            List<UserChangeContentEntity> uccAddList = new();//存储新增的用户变更记录表

            using (Microsoft.EntityFrameworkCore.Storage.IDbContextTransaction transaction = _context.Database.BeginTransaction())
            {
                try
                {
                    var entity = _context.Users.FirstOrDefault(u => !u.IsDeleted && u.Id == userUpdateDto.Id);
                    entity.LoginName = userUpdateDto.LoginName;
                    entity.RealName = userUpdateDto.RealName;
                    entity.Email = userUpdateDto.Email;
                    var oldDepartmentId = entity.DepartmentId; //记录旧部门
                    if (oldDepartmentId != userUpdateDto.DepartmentId)
                    {
                        UpdateUserChangeContentEndTimeAsync(entity.Id, userUpdateDto.DepartmentTime, false); //部门发生变化=>更新用户变更记录表数据
                        entity.DepartmentId = userUpdateDto.DepartmentId;

                        //部门发生变化并且还继续参与统计=>重新生成一条用户变更记录表数据
                        if (userUpdateDto.IsParticipateStats)
                        {
                            var userChangeContent = FillUserChangeContent(entity, userUpdateDto, userUpdateDto.DepartmentTime.Value);
                            uccAddList.Add(userChangeContent);
                        }
                    }
                    entity.IsAuthorizer = userUpdateDto.IsAuthorizer;
                    if (entity.IsParticipateStats != userUpdateDto.IsParticipateStats)
                    {
                        //状态发生改变=》将最后一条用户变更记录数据的结束时间变更为“开始/结束统计时间”
                        UpdateUserChangeContentEndTimeAsync(entity.Id, userUpdateDto.IsParticipateStatsTime, false);

                        //状态由否改为是并且部门没有发生改变=》新增一条用户变更记录数据，这里增加判断部门没有发生改变才新增是为了避免重复添加记录，因为上边的部门发生改变已经存储一条新的变更记录
                        if (userUpdateDto.IsParticipateStats && oldDepartmentId == userUpdateDto.DepartmentId)
                        {
                            var userChangeContent = FillUserChangeContent(entity, userUpdateDto, userUpdateDto.IsParticipateStatsTime.Value);
                            uccAddList.Add(userChangeContent);
                        }
                        entity.IsParticipateStats = userUpdateDto.IsParticipateStats;
                    }
                    entity.PostName = userUpdateDto.PostName;
                    entity.XJArea = userUpdateDto.XJArea;
                    entity.JFArea = userUpdateDto.JFArea;
                    entity.NotificationArea = userUpdateDto.NotificationArea;
                    entity.InstallMaintainArea = userUpdateDto.InstallMaintainArea;
                    entity.DataPermission = userUpdateDto.DataPermission;
                    if (entity.UserState != userUpdateDto.UserState)
                    {
                        entity.UserState = userUpdateDto.UserState;
                        string userId = entity.Id;
                        string updater = userUpdateDto.Updater;

                        if (entity.UserState == "离职")
                        {
                            UpdateUserChangeContentEndTimeAsync(entity.Id, userUpdateDto.DimissionTime, true); //由在职转为离职 =》将最后一条用户变更记录数据的结束时间变更为“离职时间”

                            const string companyUserId = "b1f9ec7e9a574147bd003a28e3a01115";
                            const string companyUserName = "公司";
                                
                            List<UserDimissionDataAlterEntity> userDimissionDataAlterEntitieList = new();

                            var basicInformationList = await _context.BasicInformation.Where(x => !x.IsDeleted && x.FirstSigner == entity.RealName).ToListAsync();
                            userDimissionUpdateBasicInformation(userDimissionDataAlterEntitieList, basicInformationList, updater, companyUserId, companyUserName, userId);

                            var installAccountsList = await _context.InstallAccount.Where(x => !x.IsDeleted && x.FirstSigner == entity.RealName).ToListAsync();
                            userDimissionUpdateInstallAccount(userDimissionDataAlterEntitieList, installAccountsList, updater, companyUserId, companyUserName, userId);

                            var customerArchivesList = await _context.CustomerArchives.Where(x => !x.IsDeleted && x.FirstSigner == entity.RealName).ToListAsync();
                            var customerArchivesChangeContentEntitieList = userDimissionUpdateCustomerArchives(userDimissionDataAlterEntitieList, customerArchivesList, updater, companyUserId, companyUserName, userId);

                            _context.BasicInformation.UpdateRange(basicInformationList);
                            _context.InstallAccount.UpdateRange(installAccountsList);
                            _context.CustomerArchives.UpdateRange(customerArchivesList);
                            _context.CustomerArchivesChangeContent.AddRange(customerArchivesChangeContentEntitieList);
                            _context.UserDimissionDataAlter.AddRange(userDimissionDataAlterEntitieList);
                        }
                        else if (entity.UserState == "在职")
                        {
                            var userChangeContent = FillUserChangeContent(entity, userUpdateDto, DateTime.Now); //状态由否改为是=》新增一条用户变更记录数据
                            uccAddList.Add(userChangeContent);

                            var userDimissionDataAlterEntitieList = await _context.UserDimissionDataAlter.Where(x => !x.IsDeleted && x.UserId == entity.Id).ToListAsync();
                            var customerArchivesIdArray = userDimissionDataAlterEntitieList.Where(x => x.Type == 0).Select(x => x.RelevancyTableId).ToArray();
                            var basicInformationIdArray = userDimissionDataAlterEntitieList.Where(x => x.Type == 1).Select(x => x.RelevancyTableId).ToArray();
                            var installAccountsIdArray = userDimissionDataAlterEntitieList.Where(x => x.Type == 2).Select(x => x.RelevancyTableId).ToArray();

                            var basicInformationList = await _context.BasicInformation.Where(x => !x.IsDeleted && basicInformationIdArray.Contains(x.Id)).ToDictionaryAsync(x => x.Id);
                            var installAccountsList = await _context.InstallAccount.Where(x => !x.IsDeleted && installAccountsIdArray.Contains(x.Id)).ToDictionaryAsync(x => x.Id);
                            var customerArchivesList = await _context.CustomerArchives.Where(x => !x.IsDeleted && customerArchivesIdArray.Contains(x.Id)).ToDictionaryAsync(x => x.Id);

                            List<CustomerArchivesEntity> updateCustomerArchivesList = new();
                            List<BasicInformationEntity> updateBasicInformationList = new();
                            List<InstallAccountEntity> updateInstallAccountsList = new();
                            List<CustomerArchivesChangeContentEntity> customerArchivesChangeContentEntitieList = new();

                            foreach (var item in userDimissionDataAlterEntitieList)
                            {
                                item.IsDeleted = true;
                                item.Updater = updater;
                                item.UpdateTime = DateTime.Now;

                                switch (item.Type)
                                {
                                    case 0: // 客户档案
                                        if (customerArchivesList.TryGetValue(item.RelevancyTableId, out var customer))
                                        {
                                            CustomerArchivesChangeContentEntity customerArchivesChangeContentEntitie = new();
                                            customerArchivesChangeContentEntitie.Id = Guid.NewGuid().ToString("N");
                                            customerArchivesChangeContentEntitie.Creator = updater;
                                            customerArchivesChangeContentEntitie.CreateDateTime = DateTime.Now;
                                            customerArchivesChangeContentEntitie.CustomerArchivesId = item.Id;
                                            var modifiedContent = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + " " + updater + "操作用户在职，第一签约人由 “" + customer.FirstSigner + "” 变更为 “" + item.AlterBeforeUserName + "”" + Environment.NewLine;
                                            customerArchivesChangeContentEntitie.ModifiedContent = modifiedContent;
                                            customerArchivesChangeContentEntitieList.Add(customerArchivesChangeContentEntitie);

                                            customer.FirstSigner = item.AlterBeforeUserName;
                                            customer.FirstSignerId = item.AlterBeforeUserId;
                                            updateCustomerArchivesList.Add(customer);
                                        }
                                        break;

                                    case 1: // 基本信息
                                        if (basicInformationList.TryGetValue(item.RelevancyTableId, out var basic))
                                        {
                                            var str = " 【" + DateTime.Now + "|" + updater + "操作用户在职|原第一签约人：" + basic.FirstSigner + "|新第一签约人：" + item.AlterBeforeUserName + "】" + "\n";
                                            basic.ModifiedContents = str + basic.ModifiedContents;
                                            basic.FirstSigner = item.AlterBeforeUserName;
                                            basic.FirstSignerId = item.AlterBeforeUserId;
                                            updateBasicInformationList.Add(basic);
                                        }
                                        break;

                                    case 2: // 安装账号
                                        if (installAccountsList.TryGetValue(item.RelevancyTableId, out var install))
                                        {
                                            var str = updater + DateTime.Now + "操作用户在职，第一签约人由 “" + install.FirstSigner + "” 变更为 “" + item.AlterBeforeUserName + "\n";
                                            install.Remarks = str + install.Remarks;
                                            install.FirstSigner = item.AlterBeforeUserName;
                                            install.FirstSignerId = item.AlterBeforeUserId;
                                            updateInstallAccountsList.Add(install);
                                        }
                                        break;
                                }
                            }

                            _context.CustomerArchivesChangeContent.AddRange(customerArchivesChangeContentEntitieList);
                            _context.UserDimissionDataAlter.UpdateRange(userDimissionDataAlterEntitieList);
                            _context.BasicInformation.UpdateRange(updateBasicInformationList);
                            _context.InstallAccount.UpdateRange(updateInstallAccountsList);
                            _context.CustomerArchives.UpdateRange(updateCustomerArchivesList);
                        }
                    }
                    entity.DimissionTime = entity.UserState == "在职" ? null : userUpdateDto.DimissionTime;
                    entity.BelongsKeyCustomersManger = userUpdateDto.BelongsKeyCustomersManger;
                    entity.BelongsKeyCustomersMangerId = userUpdateDto.BelongsKeyCustomersMangerId;
                    entity.DUserId = userUpdateDto.DUserId;
                    entity.Updater = userUpdateDto.Updater;
                    entity.UpdateTime = userUpdateDto.UpdateTime;
                    if (userUpdateDto.Password.IsNotBlank())
                    {
                        entity.Password = userUpdateDto.Password.ToMd5();
                    }

                    _context.UserChangeContent.AddRange(uccAddList);

                    flag = await _context.SaveChangesAsync() > 0;
                    transaction.Commit();
                }
                catch (Exception ex)
                {
                    var msg = ex.Message;
                    log.Error("UserService-Edit-Exception: " + ex);
                    return false;
                }
            }

            return flag;
        }

        //用户离职更新基础资料
        private void userDimissionUpdateBasicInformation(List<UserDimissionDataAlterEntity> userDimissionDataAlterEntitieList, 
                                                         List<BasicInformationEntity> basicInformationList, 
                                                         string updater, 
                                                         string companyUserId,
                                                         string companyUserName, 
                                                         string userId)
        {
            foreach (var item in basicInformationList)
            {
                UserDimissionDataAlterEntity userDimissionDataAlterEntity = new();
                userDimissionDataAlterEntity.Type = 1;
                userDimissionDataAlterEntity.UserId = userId;
                userDimissionDataAlterEntity.RelevancyTableId = item.Id;
                userDimissionDataAlterEntity.AlterBeforeUserId = item.FirstSignerId;
                userDimissionDataAlterEntity.AlterBeforeUserName = item.FirstSigner;
                userDimissionDataAlterEntity.AlterAfterUserId = companyUserId;
                userDimissionDataAlterEntity.AlterAfterUserName = companyUserName;
                userDimissionDataAlterEntity.Creator = updater;
                userDimissionDataAlterEntity.Init();
                userDimissionDataAlterEntitieList.Add(userDimissionDataAlterEntity);

                var str = " 【" + DateTime.Now + "|" + updater + "操作用户离职|原第一签约人：" + item.FirstSigner + "|新第一签约人：" + companyUserName + "】" + "\n";
                item.ModifiedContents = str + item.ModifiedContents;
                item.FirstSigner = companyUserName;
                item.FirstSignerId = companyUserId;
            }
        }

        //用户离职更新新装挂账
        private void userDimissionUpdateInstallAccount(List<UserDimissionDataAlterEntity> userDimissionDataAlterEntitieList,
                                                       List<InstallAccountEntity> installAccountsList, 
                                                       string updater, 
                                                       string companyUserId, 
                                                       string companyUserName, 
                                                       string userId)
        {

            foreach (var item in installAccountsList)
            {
                UserDimissionDataAlterEntity userDimissionDataAlterEntity = new();
                userDimissionDataAlterEntity.Type = 2;
                userDimissionDataAlterEntity.UserId = userId;
                userDimissionDataAlterEntity.RelevancyTableId = item.Id;
                userDimissionDataAlterEntity.AlterBeforeUserId = item.FirstSignerId;
                userDimissionDataAlterEntity.AlterBeforeUserName = item.FirstSigner;
                userDimissionDataAlterEntity.AlterAfterUserId = companyUserId;
                userDimissionDataAlterEntity.AlterAfterUserName = companyUserName;
                userDimissionDataAlterEntity.Creator = updater;
                userDimissionDataAlterEntity.Init();
                userDimissionDataAlterEntitieList.Add(userDimissionDataAlterEntity);

                var str = updater + DateTime.Now + "操作用户离职，第一签约人由 “" + item.FirstSigner + "” 变更为 “" + companyUserName + "\n";
                item.Remarks = str + item.Remarks;
                item.FirstSigner = companyUserName;
                item.FirstSignerId = companyUserId;
            }
        }

        //用户离职更新客户档案
        private List<CustomerArchivesChangeContentEntity> userDimissionUpdateCustomerArchives(List<UserDimissionDataAlterEntity> userDimissionDataAlterEntitieList,
                                                                                                          List<CustomerArchivesEntity> customerArchivesList,
                                                                                                          string updater, 
                                                                                                          string companyUserId, 
                                                                                                          string companyUserName, 
                                                                                                          string userId)
        {

            List<CustomerArchivesChangeContentEntity> customerArchivesChangeContentEntitieList = new();
            foreach (var item in customerArchivesList)
            {
                UserDimissionDataAlterEntity userDimissionDataAlterEntity = new();
                userDimissionDataAlterEntity.Type = 0;
                userDimissionDataAlterEntity.UserId = userId;
                userDimissionDataAlterEntity.RelevancyTableId = item.Id;
                userDimissionDataAlterEntity.AlterBeforeUserId = item.FirstSignerId;
                userDimissionDataAlterEntity.AlterBeforeUserName = item.FirstSigner;
                userDimissionDataAlterEntity.AlterAfterUserId = companyUserId;
                userDimissionDataAlterEntity.AlterAfterUserName = companyUserName;
                userDimissionDataAlterEntity.Creator = updater;
                userDimissionDataAlterEntity.Init();
                userDimissionDataAlterEntitieList.Add(userDimissionDataAlterEntity);

                CustomerArchivesChangeContentEntity customerArchivesChangeContentEntitie = new();
                customerArchivesChangeContentEntitie.Id = Guid.NewGuid().ToString("N");
                customerArchivesChangeContentEntitie.Creator = updater;
                customerArchivesChangeContentEntitie.CreateDateTime = DateTime.Now;
                customerArchivesChangeContentEntitie.CustomerArchivesId = item.Id;
                var modifiedContent = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + " " + updater + "操作用户离职，第一签约人由 “" + item.FirstSigner + "” 变更为 “" + companyUserName + "”" + Environment.NewLine;
                customerArchivesChangeContentEntitie.ModifiedContent = modifiedContent;
                customerArchivesChangeContentEntitieList.Add(customerArchivesChangeContentEntitie);

                item.FirstSigner = companyUserName;
                item.FirstSignerId = companyUserId;
            }

            return customerArchivesChangeContentEntitieList;
        }

        /// <summary>
        /// 更新用户变更记录表数据
        /// </summary>
        /// <param name="userId">用户表id</param>
        /// <param name="endTime">结束时间</param>
        /// <param name="isUserState">是否更新用户状态</param>
        /// <returns></returns>
        public void UpdateUserChangeContentEndTimeAsync(string userId, DateTime? endTime, bool isUserState)
        {
            var userChangeContent = _context.UserChangeContent.Where(x => !x.IsDeleted).OrderByDescending(x => x.StartTime).FirstOrDefault(x => x.UserId == userId);
            if (userChangeContent != null && userChangeContent.EndTime == null)
            {
                userChangeContent.EndTime = endTime;
                if (isUserState)
                {
                    userChangeContent.UserState = "离职";
                }
            }
        }

        /// <summary>
        /// 填充用户变更记录表数据
        /// </summary>
        /// <param name="entity">用户表数据</param>
        /// <param name="dto">前端返回模型</param>
        /// <param name="startTime">开始时间</param>
        /// <returns></returns>
        public UserChangeContentEntity FillUserChangeContent(UserEntity entity, UserUpdateDto dto, DateTime startTime)
        {
            var userChangeContent = GetUserChangeContentEntity(entity, dto);
            userChangeContent.StartTime = startTime;
            return userChangeContent;
        }


        /// <summary>
        /// 返回用户变更记录实体
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        private UserChangeContentEntity GetUserChangeContentEntity(UserEntity entity, UserUpdateDto dto)
        {
            UserChangeContentEntity ucce = new();
            ucce.Init();
            ucce.UserId = entity.Id;
            ucce.UserName = entity.RealName;
            ucce.Creator = dto.Updater;
            ucce.UserState = dto.UserState;
            ucce.DepartmentId = dto.DepartmentId;
            var getDepartments = _context.Departments.FirstOrDefault(x => !x.IsDeleted && x.Id == dto.DepartmentId);
            if (getDepartments != null)
            {
                ucce.DepartmentName = getDepartments.Name;
            }

            var qeruyUsersGroup = (from u in _context.UsersGroupRelation
                                   join t in _context.TGroup
                                   on u.GroupId equals t.Id
                                   where !u.IsDeleted && !t.IsDeleted && u.UsersId == entity.Id
                                   select new
                                   {
                                       u.UsersId,
                                       u.GroupId,
                                       t.GroupName
                                   }).FirstOrDefault();

            if (qeruyUsersGroup != null)
            {
                ucce.GroupId = qeruyUsersGroup.GroupId;
                ucce.GroupName = qeruyUsersGroup.GroupName;
            }

            return ucce;
        }

        /// <summary>
        /// 更新用户密码
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        public async Task<bool> UpdateUserPwdAsync(UserPwdDto dto)
        {
            var entity = _context.Users.FirstOrDefault(u => !u.IsDeleted && u.Id == dto.Id);
            entity.Password = dto.Password.ToMd5();
            return await _context.SaveChangesAsync() > 0;
        }

        /// <summary>
        /// 根据主键查询模型
        /// </summary>
        /// <param name="id">主键</param>
        /// <returns></returns>
        public async Task<UserDto> FindAsync(string id)
        {
            var entity = await _context.Users.FirstOrDefaultAsync(u => !u.IsDeleted && u.Id == id);
            var Department = await _context.Departments.FirstOrDefaultAsync(u => !u.IsDeleted && u.Id == entity.DepartmentId);
            //if (Department != null)
            //    entity.Department = Department;

            var dto = _mapper.Map<UserEntity, UserDto>(entity);
            if (Department != null)
            { dto.DepartmentName = Department.FullName; }


            return dto;
        }

        /// <summary>
        /// 根据钉钉上的用户Id查询模型
        /// </summary>
        /// <param name="DUserId">主键</param>
        /// <returns></returns>
        public async Task<UserDto> FindByDUserIdAsync(string DUserId)
        {
            UserDto dto = null;
            var entity = await _context.Users.FirstOrDefaultAsync(u =>!u.IsDeleted && u.DUserId == DUserId);
            if (null != entity)
            {
                var Department = await _context.Departments.FirstOrDefaultAsync(u =>!u.IsDeleted && u.Id == entity.DepartmentId);
                dto = _mapper.Map<UserEntity, UserDto>(entity);
                if (Department != null)
                {
                    dto.DepartmentName = Department.FullName;
                }
            }

            return dto;
        }

        /// <summary>
        /// 批量逻辑删除
        /// </summary>
        /// <param name="ids">主键ID集合</param>
        /// <returns></returns>
        public async Task<bool> DeleteAsync(IEnumerable<string> ids)
        {
            var entities = _context.Users.Where(item => !item.IsDeleted && ids.Contains(item.Id));
            entities.ForEach(item => item.IsDeleted = true);
            return await _context.SaveChangesAsync() > 0;
        }

        /// <summary>
        /// 登陆
        /// </summary>
        /// <param name="dto">登录信息</param>
        /// <returns></returns>
        public async Task<UserLoginDto> LoginAsync(LoginDto dto)
        {
            var reslt = new UserLoginDto();
            var logDbSet = _context.LoginLogs;
            var loginName = dto.LoginName.Trim();
            var entity = await _context.Users.FirstOrDefaultAsync(item => !item.IsDeleted && item.LoginName == loginName && item.IsDeleted == false && item.UserState == "在职");
            var loginLog = new LoginLogEntity
            {
                Id = Guid.NewGuid().ToString("N"),
                LoginName = dto.LoginName,
                IP = dto.LoginIP,
                CreateDateTime = DateTime.Now
            };
            if (entity == null)
            {
                reslt.Message = "账号不存在";
                reslt.Result = LoginResult.AccountNotExists;
                loginLog.UserId = string.Empty;
            }
            else
            {
                if (entity.Password == dto.Password.ToMd5())
                {
                    entity.OpenId = dto.OpenId;
                    reslt.LoginSuccess = true;
                    reslt.Message = "登陆成功";
                    reslt.Result = LoginResult.Success;
                    reslt.User = _mapper.Map<UserEntity, UserDto>(entity);
                    if (!string.IsNullOrEmpty(entity.DepartmentId))
                    {
                        var department = await _context.Departments.FirstOrDefaultAsync(item => !item.IsDeleted && item.Id == entity.DepartmentId);
                        reslt.User.DepartmentName = department.Name;
                    }
                }
                else
                {
                    reslt.Message = "登陆密码错误";
                    reslt.Result = LoginResult.WrongPassword;
                }
                loginLog.UserId = entity.Id;
            }
            loginLog.Message = reslt.Message;
            logDbSet.Add(loginLog);
            await _context.SaveChangesAsync();
            return reslt;
        }

        /// <summary>
        /// 第三方登陆校验
        /// </summary>
        /// <param name="dto">登录信息</param>
        /// <returns></returns>
        public async Task<UserLoginDto> ThirdPartyLoginVerifyAsync(LoginDto dto, string secretKey)
        {
            var reslt = new UserLoginDto();

            if (dto.LoginName.IsBlank() || dto.Password.IsBlank())
            {
                reslt.Message = "请填写账号密码";
                reslt.Result = LoginResult.WrongKeys;

                return reslt;
            }

            if (!secretKey.Equals(dto.Keys))
            {
                reslt.Message = "登陆密钥错误";
                reslt.Result = LoginResult.WrongKeys;

                return reslt;
            }

            var logDbSet = _context.LoginLogs;
            var loginName = dto.LoginName.Trim();
            var entity = await _context.Users.FirstOrDefaultAsync(item => !item.IsDeleted && item.LoginName == loginName && item.IsDeleted == false && item.UserState == "在职");
            var loginLog = new LoginLogEntity
            {
                Id = Guid.NewGuid().ToString("N"),
                LoginName = dto.LoginName,
                IP = dto.LoginIP,
                CreateDateTime = DateTime.Now
            };
            if (entity == null)
            {
                reslt.Message = "账号不存在";
                reslt.Result = LoginResult.AccountNotExists;
                loginLog.UserId = string.Empty;
            }
            else
            {
                if (entity.Password == dto.Password.ToMd5())
                {
                    entity.OpenId = dto.OpenId;
                    reslt.LoginSuccess = true;
                    reslt.Message = "登陆成功";
                    reslt.Result = LoginResult.Success;
                    reslt.User = _mapper.Map<UserEntity, UserDto>(entity);
                    if (!string.IsNullOrEmpty(entity.DepartmentId))
                    {
                        var department = await _context.Departments.FirstOrDefaultAsync(item => !item.IsDeleted && item.Id == entity.DepartmentId);
                        reslt.User.DepartmentName = department.Name;
                    }
                }
                else
                {
                    reslt.Message = "登陆密码错误";
                    reslt.Result = LoginResult.WrongPassword;
                }
                loginLog.UserId = entity.Id;
            }
            loginLog.Message = reslt.Message;
            logDbSet.Add(loginLog);
            await _context.SaveChangesAsync();
            return reslt;
        }

        /// <summary>
        /// 用户角色授权
        /// </summary>
        /// <param name="userId">用户ID</param>
        /// <param name="roleId">角色ID</param>
        /// <returns></returns>
        public async Task<bool> GiveAsync(string userId, string roleId)
        {
            if (await _context.UserRoles.AnyAsync(item => item.UserId == userId && item.RoleId == roleId))
                return true;
            _context.UserRoles.Add(new UserRoleEntity
            {
                Id = Guid.NewGuid().ToString("N"),
                UserId = userId,
                RoleId = roleId
            });
            return await _context.SaveChangesAsync() > 0;
        }

        /// <summary>
        /// 用户角色授权（钉钉）
        /// </summary>
        /// <param name="userId">用户ID</param>
        /// <param name="roleId">角色ID</param>
        /// <param name="userName">操作人</param>
        /// <returns></returns>
        public async Task<bool> GiveDingTalkAsync(string userId, string roleId, string userName)
        {
            if (await _context.DingTalkUserRoles.AnyAsync(item => !item.IsDeleted  && item.UserId == userId && item.DingTalkRoleId == roleId))
                return true;
            _context.DingTalkUserRoles.Add(new DingTalkUserRolesEntity
            {
                Id = Guid.NewGuid().ToString("N"),
                Creator = userName,
                CreateDateTime = DateTime.Now,
                UserId = userId,
                DingTalkRoleId = roleId
            });
            return await _context.SaveChangesAsync() > 0;
        }

        /// <summary>
        /// 用户角色取消
        /// </summary>
        /// <param name="userId">用户ID</param>
        /// <param name="roleId">角色ID</param>
        /// <returns></returns>
        public async Task<bool> CancelAsync(string userId, string roleId)
        {
            var userRole = await _context.UserRoles.FirstOrDefaultAsync(item => item.UserId == userId && item.RoleId == roleId);
            _context.UserRoles.Remove(userRole);
            return await _context.SaveChangesAsync() > 0;
        }

        /// <summary>
        /// 用户角色取消（钉钉）
        /// </summary>
        /// <param name="userId">用户ID</param>
        /// <param name="roleId">角色ID</param>
        /// <param name="userName">操作人</param>
        /// <returns></returns>
        public async Task<bool> CancelDingTalkAsync(string userId, string roleId, string userName)
        {
            var dingTalkUserRoles = await _context.DingTalkUserRoles.FirstOrDefaultAsync(item => !item.IsDeleted  && item.UserId == userId && item.DingTalkRoleId == roleId);
           if(dingTalkUserRoles != null)
            {
                dingTalkUserRoles.IsDeleted = true;
                dingTalkUserRoles.Updater = userName;
                dingTalkUserRoles.UpdateTime = DateTime.Now;
            }
            return await _context.SaveChangesAsync() > 0;
        }

        /// <summary>
        /// 分页搜索
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        public async Task<PagedResult<UserDto>> SearchAsync(UserFilters filters)
        {
            if (filters == null)
                return new PagedResult<UserDto>(1, 0);

            var query = _context.Users.Where(item => !item.IsDeleted);

            if (filters.keywords.IsNotBlank())
            {
                query = query.Where(x => x.LoginName.Contains(filters.keywords) || x.RealName.Contains(filters.keywords));
            }

            PagedResult<UserDto> queryList = new();

            if (String.IsNullOrEmpty(filters.sidx))
            {
                queryList = await query.OrderByDescending(x => x.CreateDateTime)
                .Select(x => new UserDto
                {
                    Id = x.Id,
                    LoginName = x.LoginName,
                    RealName = x.RealName,
                    UserState = x.UserState,
                    Email = x.Email,
                    DepartmentName = x.Department.FullName,
                    UserStateTimeStr = x.CreateDateTime.ToString("yyyy-MM-dd") + " - " + (x.DimissionTime != null ? x.DimissionTime.Value.ToString("yyyy-MM-dd") : "至今"),
                    PostName = x.PostName,
                    IsParticipateStatsStr = x.IsParticipateStats ? "是" : "否",
                    DataPermission = x.DataPermission,
                }).PagingAsync(filters.page, filters.rows);
            }
            else
            {
                if (filters.sord.Equals("asc"))
                {
                    queryList = await query.OrderBy(x => ToolUtil.GetPropertyValue(x, filters.sidx.Substring(0, 1).ToUpper() + filters.sidx.Substring(1)))
                    .Select(x => new UserDto
                    {
                        Id = x.Id,
                        LoginName = x.LoginName,
                        RealName = x.RealName,
                        UserState = x.UserState,
                        DepartmentName = x.Department.FullName,
                        UserStateTimeStr = x.CreateDateTime.ToString("yyyy-MM-dd") + "-" + (x.DimissionTime != null ? x.DimissionTime.Value.ToString("yyyy-MM-dd") : ""),
                        PostName = x.PostName,
                        IsParticipateStatsStr = x.IsParticipateStats ? "是" : "否",
                        DataPermission = x.DataPermission,
                    }).PagingAsync(filters.page, filters.rows);
                }
                else
                {
                    queryList = await query.OrderByDescending(x => ToolUtil.GetPropertyValue(x, filters.sidx.Substring(0, 1).ToUpper() + filters.sidx.Substring(1)))
                    .Select(x => new UserDto
                    {
                        Id = x.Id,
                        LoginName = x.LoginName,
                        RealName = x.RealName,
                        DepartmentName = x.Department.FullName,
                        UserStateTimeStr = x.CreateDateTime.ToString("yyyy-MM-dd") + "-" + (x.DimissionTime != null ? x.DimissionTime.Value.ToString("yyyy-MM-dd") : ""),
                        PostName = x.PostName,
                        IsParticipateStatsStr = x.IsParticipateStats ? "是" : "否",
                        DataPermission = x.DataPermission,
                    }).PagingAsync(filters.page, filters.rows);
                }
            }

            //获取分页后的用户id，只查找分页后的用户小组信息，而不是查询所有小组信息避免卡顿
            var queryIdArray = queryList.rows.Select(x => x.Id).ToArray();

            var qeruyUsersGroupList = await (from u in _context.UsersGroupRelation
                                             join t in _context.TGroup
                                             on u.GroupId equals t.Id
                                             where !u.IsDeleted && !t.IsDeleted && queryIdArray.Contains(u.UsersId)
                                             select new
                                             {
                                                 u.UsersId,
                                                 t.GroupName
                                             }).ToListAsync();
            foreach (var item in queryList.rows)
            {
                var qeruyUsersGroup = qeruyUsersGroupList.FirstOrDefault(x => x.UsersId == item.Id); //找到用户对应的小组，赋值小组名称
                if (qeruyUsersGroup != null)
                {
                    item.GroupName = qeruyUsersGroup.GroupName;
                }
            }

            return queryList;
        }

        /// <summary>
        /// 是否拥有此权限
        /// </summary>
        /// <param name="userId">用户ID</param>
        /// <param name="url">url地址</param>
        /// <returns></returns>
        public async Task<bool> HasRightAsync(string userId, string url)
        {
            var menus = _context.Menus;
            var userRoles = _context.UserRoles;
            var roleMenus = _context.RoleMenus;
            var query = menus.Where(item => !item.IsDeleted);
            var roleIds = await userRoles.Where(item => item.UserId == userId)
                .Select(item => item.RoleId).ToListAsync();
            var menuIds = await roleMenus.Where(item => roleIds.Contains(item.RoleId))
                .Select(item => item.MenuId)
                .ToListAsync();
            return await query.AnyAsync(x => menuIds.Contains(x.Id) && url.StartsWith(x.Url));
        }

        /// <summary>
        /// 记录访问记录
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        public async Task<bool> VisitAsync(VisitDto dto)
        {
            var entity = _mapper.Map<VisitDto, PageViewEntity>(dto);
            entity.Init();
            _context.PageViews.Add(entity);
            return await _context.SaveChangesAsync() > 0;
        }

        /// <summary>
        /// 检测是否存在用户名
        /// </summary>
        /// <param name="userId">用户ID，可以为空</param>
        /// <param name="loginName">用户名</param>
        /// <returns></returns>
        public async Task<bool> ExistsLoginNameAsync(string userId, string loginName)
        {
            var query = _context.Users.Where(u => !u.IsDeleted && u.LoginName == loginName)
                .WhereIf(userId.IsNotBlank(), u => u.Id != userId);
            return await query.AnyAsync();
        }

        public async Task<PagedResult<UserDto>> Search(BaseFilter filters)
        {
            if (filters == null)
                return new PagedResult<UserDto>();

            var query = _context.Users.Where(item => !item.IsDeleted)
                    .WhereIf(filters.keywords.IsNotBlank(),
                        x => x.RealName.Contains(filters.keywords) || x.LoginName.Contains(filters.keywords));

            if (filters.keywords.IsNotBlank())
            {
                query = query.Where(x => x.LoginName.Contains(filters.keywords) || x.RealName.Contains(filters.keywords));
            }

            if (String.IsNullOrEmpty(filters.sidx))
            {
                return await query.OrderByDescending(x => x.CreateDateTime)
                .Select(x => new UserDto
                {
                    Id = x.Id,
                    LoginName = x.LoginName,
                    RealName = x.RealName,
                    Email = x.Email,
                    DepartmentName = x.Department.FullName,
                    CreateDateTime = x.CreateDateTime
                }).PagingAsync(filters.page, filters.rows);
            }
            else
            {
                if (filters.sord.Equals("asc"))
                {
                    return await query.OrderBy(x => ToolUtil.GetPropertyValue(x, filters.sidx.Substring(0, 1).ToUpper() + filters.sidx.Substring(1)))
                    .Select(x => new UserDto
                    {
                        Id = x.Id,
                        LoginName = x.LoginName,
                        RealName = x.RealName,
                        DepartmentName = x.Department.FullName,
                        CreateDateTime = x.CreateDateTime
                    }).PagingAsync(filters.page, filters.rows);
                }
                else
                {
                    return await query.OrderByDescending(x => ToolUtil.GetPropertyValue(x, filters.sidx.Substring(0, 1).ToUpper() + filters.sidx.Substring(1)))
                    .Select(x => new UserDto
                    {
                        Id = x.Id,
                        LoginName = x.LoginName,
                        RealName = x.RealName,
                        DepartmentName = x.Department.FullName,
                        CreateDateTime = x.CreateDateTime
                    }).PagingAsync(filters.page, filters.rows);
                }

            }
        }

        /// <summary>
        /// 校验密码是否正确
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="pwd"></param>
        /// <returns></returns>
        public async Task<bool> ExistsUserPwdAsync(string userId, string pwd)
        {
            var pwdmd5 = pwd.ToMd5();
            var query = _context.Users.Where(u => !u.IsDeleted && u.Id == userId && u.Password == pwdmd5);
            return await query.AnyAsync();
        }

        /// <summary>
        /// 获取组成员
        /// </summary>
        /// <param name="userId">用户ID</param>
        /// <returns></returns>
        public async Task<string[]> FindGroupUsersByUserId(string userId)
        {
            var user = await _context.Users.FirstOrDefaultAsync(x => x.Id == userId);
            if (user != null && user.DataPermission.IsNotBlank())
            {
                var dataPermission = user.DataPermission;
                switch (dataPermission)
                {
                    case "个人权限":
                        return new[] { userId };
                    case "组权限":
                        var groupId0 = await _usersGroupRelationService.FindGroupIdByUserId(userId);
                        if (groupId0 == null || groupId0.All(string.IsNullOrEmpty))
                            return null;

                        // 查找子组
                        var groupId1 = await _tGroupService.FindGroupIdByParentGroupId(groupId0);
                        if (groupId1 != null && groupId1.Any(x => !string.IsNullOrEmpty(x)))
                            groupId0 = groupId0.Concat(groupId1).ToArray();

                        var groupId2 = await _tGroupService.FindGroupIdByParentGroupId(groupId1);
                        if (groupId2 != null && groupId2.Any(x => !string.IsNullOrEmpty(x)))
                            groupId0 = groupId0.Concat(groupId2).ToArray();

                        // 查找所有组下的用户
                        return await _usersGroupRelationService.FindUserIdByGroupId(groupId0);
                    case "管理权限":
                        var allGroupIds = await _tGroupService.GetAllGroupIdsAsync();
                        // 2️⃣ 查找所有组成员
                        return await _usersGroupRelationService.FindUserIdByGroupId(allGroupIds);

                    default:
                        return null;
                }
                
            }

            return null;
        }

        /// <summary>
        /// 获取组成员(真实名称)
        /// </summary>
        /// <param name="userId">用户ID</param>
        /// <returns></returns>
        public async Task<string[]> FindGroupUsersNameByUserId(string userId)
        {
            string[] groupId0;
            string[] groupId1;
            string[] groupId2;
            groupId0 = await _usersGroupRelationService.FindGroupIdByUserId(userId);
            if (null != groupId0 && !groupId0.Any(x => string.IsNullOrEmpty(x)))
            {
                groupId1 = await _tGroupService.FindGroupIdByParentGroupId(groupId0);
                if (null != groupId1 && !groupId1.Any(x => string.IsNullOrEmpty(x)))
                {
                    groupId0 = groupId0.Concat(groupId1).ToArray();
                    groupId2 = await _tGroupService.FindGroupIdByParentGroupId(groupId1);
                    if (null != groupId2 && !groupId2.Any(x => string.IsNullOrEmpty(x)))
                    {
                        groupId0 = groupId0.Concat(groupId2).ToArray();
                    }
                }

                return await _usersGroupRelationService.FindUsersNameByUserId(groupId0);
            }

            return null;
        }

        /// <summary>
        /// 根据用户id查询是否拥有该菜单的权限
        /// </summary>
        /// <param name="userId">用户名</param>
        /// <returns></returns>
        public async Task<string[]> GetDingTalkAuthorityDataAsync(string userId)
        {
            var queryDingTalkUserRolesList = await _context.DingTalkUserRoles
                                               .Where(x => !x.IsDeleted && x.UserId == userId)
                                               .ToListAsync();

            var dingTalkRoleIdArray = queryDingTalkUserRolesList.Select(x => x.DingTalkRoleId).ToArray();

            // 使用 HashSet 进行更快的查找
            var dingTalkRoleIdHashSet = new HashSet<string>(dingTalkRoleIdArray);

            // 合并 LINQ 查询以提高性能
            var query = await (from d in _context.DingTalkMenus
                               join r in _context.DingTalkRolesMenus
                               on d.Id equals r.DingTalkMenuId
                               where !d.IsDeleted && !r.IsDeleted && dingTalkRoleIdHashSet.Contains(r.DingTalkRoleId)
                               select new
                               {
                                   d.Url
                               })
                              .GroupBy(x => x.Url)
                              .Select(x => x.Key)
                              .ToArrayAsync();

            return query;
        }

        /// <summary>
        /// 根据用户id集合获取用户
        /// </summary>
        /// <param name="userIds">用户id集合</param>
        /// <returns></returns>
        public async Task<List<UserEntity>> GetUserByUserIds(List<string> userIds)
        {
            if (userIds == null || userIds.Count <= 0)
                return new List<UserEntity>();

            var userList = await _context.Users.Where(x => userIds.Contains(x.Id)).ToListAsync();

            return userList;
        }
    }
}
