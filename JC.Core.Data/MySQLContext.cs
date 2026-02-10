/*******************************************************************************
* Copyright (C) Jcts.Com
* 
* Author: zj.feng
* Create Date: 2018/3/21
* Description: Automated building by service@jcts.com 
* 
* Revision History:
* Date         Author               Description
*
*********************************************************************************/

using JC.Core.Data.Configurations;
using JC.Core.Data.Entity;
using JC.Core.Data.Entity.logging;
using JC.CoreInterfaces.Logging;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.Extensions.Caching.Memory;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using JC.Core.Data.Entity.Sys;
using JC.Core.Data.Entity.XJData;
using JC.Core.Data.Entity.SMS;
using System.ComponentModel;
using JC.Core.Data.Entity.Install;
using JC.Core.Data.Entity.Finance;
using JC.Core.Data.Entity.OtherTasks;
using log4net;
using JC.Core.Infrastructure.Utilities;
using JC.Core.Data.Entity.Customer;
using JC.Core.Data.Entity.OneStop;
using JC.Core.Data.Entity.TechnicalServiceCommission;
using JC.Core.Data.Entity.DingTalkConfiguration;
using JC.Core.Data.Entity.DailySummary;
using JC.Core.Data.Entity.Prove;
using JC.Core.Data.Entity.TimingStorageTask.DataAnalyse;
using System.Text.RegularExpressions;
using JC.Core.Data.Entity.CarDataLibrary;
using JC.Core.Data.Entity.Notifications;
using JC.Core.Data.Entity.AbnormalDaily;

namespace JC.Core.Data
{
    /// <summary>
    /// MySQLContext
    /// </summary>
    public class MySQLContext : DbContext
    {
        private IMemoryCache _cache;
        private IDataLogCache _dataCache;
        private ILog log = LogManager.GetLogger(Constants.Log4net.RepositoryName, Constants.Log4net.LoggerName);
        
        /// <summary>
        /// 是否重新抛出异常，默认为true，让上层处理异常
        /// </summary>
        public bool RethrowExceptions { get; set; } = true;

        /// <summary>
        /// 设置异常处理模式
        /// </summary>
        /// <param name="rethrowExceptions">是否重新抛出异常</param>
        public void SetExceptionHandlingMode(bool rethrowExceptions)
        {
            RethrowExceptions = rethrowExceptions;
        }


        /// <summary>
        /// MysSQLContext
        /// </summary>
        public MySQLContext(DbContextOptions<MySQLContext> options, IMemoryCache cache, IDataLogCache dataCache) :
            base(options)
        {
            _cache = cache;
            _dataCache = dataCache;
        }

        /// <summary>
        /// OnModelCreating
        /// </summary>
        /// <param name="modelBuilder"></param>
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            //添加FluentAPI配置
            var typesToRegister = typeof(SystemConfigConfiguration).Assembly.GetTypes().Where(q => q.GetInterface(typeof(IEntityTypeConfiguration<>).FullName) != null);

            foreach (var type in typesToRegister)
            {
                dynamic configurationInstance = Activator.CreateInstance(type);
                modelBuilder.ApplyConfiguration(configurationInstance);
            }
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
        }

        public override int SaveChanges()
        {
            int count = 0;
            try
            {
                count = base.SaveChanges();
            }
            catch (Exception ex)
            {
                // 记录异常日志
                log.Error("SaveChanges 操作失败", ex);
                
                // 根据配置决定是否重新抛出异常
                if (RethrowExceptions)
                {
                    throw;
                }
            }
            return count;
        }

        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default(CancellationToken))
        {
            int count = 0;
            //记录实体操作日志
            List<DataLogEntity> logs = new List<DataLogEntity>();

            try
            {
                var addEntries = ChangeTracker
                                .Entries().Where(x => x.State == EntityState.Added);
                var modifiedEntries = ChangeTracker
                                .Entries().Where(x => x.State == EntityState.Modified);
                var deleteEntries = ChangeTracker
                                .Entries().Where(x => x.State == EntityState.Deleted);
                foreach (var entry in addEntries)
                {
                    var cached = false;
                    Console.WriteLine("测试添加结果==================" + entry.Entity.GetType());
                    _cache.TryGetValue(entry.Entity.GetType().ToString(), out cached);
                    Console.WriteLine("测试添加结果==================" + cached);
                    if (cached)
                    {
                        Console.WriteLine("测试提交添加==================" + entry.Entity.GetType());
                        //GetAddedLog(entry);//添加操作不记录到操作日记
                    }


                }
                foreach (var entry in modifiedEntries)
                {
                    var cached = false;
                    _cache.TryGetValue(entry.Entity.GetType().ToString(), out cached);
                    if (cached)
                    {
                        Console.WriteLine("测试提交修改==================" + entry.Entity.GetType());
                        GetModifiedLog(entry);
                    }
                }
                foreach (var entry in deleteEntries)
                {
                    var cached = false;
                    _cache.TryGetValue(entry.Entity.GetType().ToString(), out cached);
                    if (cached)
                    {
                        Console.WriteLine("测试提交删除==================" + entry.Entity.GetType());
                        GetDeletedLog(entry);

                    }
                }
                count = await base.SaveChangesAsync();
            }
            catch (DbUpdateException dbEx)
            {
                // 记录异常日志
                log.Error("SaveChangesAsync 操作失败", dbEx);

                if (RethrowExceptions)
                {
                    throw;
                }
            }
            catch (Exception ex)
            {
                // 记录异常日志
                log.Error("SaveChangesAsync 操作失败", ex);
                
                // 根据配置决定是否重新抛出异常
                if (RethrowExceptions)
                {
                    throw;
                }
            }
            return count;
        }

        /// <summary>
        /// 获取添加数据的日志信息
        /// </summary>
        /// <param name="entry"></param>
        private void GetAddedLog(EntityEntry entry)
        {
            var entityName = "";
            _cache.TryGetValue(entry.Entity.GetType().ToString() + "-Name", out entityName);
            DataLogEntity dataLog = new DataLogEntity();
            dataLog.Init();
            dataLog.Name = entityName;
            dataLog.OperateType = 10;
            dataLog.EntityName = entry.Entity.GetType().ToString();
            Type t = entry.Entity.GetType();
            PropertyInfo[] zh = t.GetProperties();
            dataLog.LogItems = new List<DataLogItemEntity>();
            for (int i = 0; i < entry.CurrentValues.Properties.Count; i++)
            {
                if (entry.CurrentValues.Properties[i].Name.Equals("Id"))
                {
                    dataLog.EntityKey = entry.CurrentValues[entry.CurrentValues.Properties[i].Name].ToString();
                }
                Console.WriteLine(entry.CurrentValues.Properties[i].Name + "==================");
                Console.WriteLine(entry.CurrentValues[entry.CurrentValues.Properties[i].Name]);
                object value = entry.CurrentValues[entry.CurrentValues.Properties[i].Name];
                try
                {
                    DataLogItemEntity logItem = new DataLogItemEntity()
                    {
                        Field = entry.CurrentValues.Properties[i].Name,
                        //FieldName = entry.CurrentValues.Properties[i].PropertyInfo.ToString(),
                        NewValue = value == null ? null : entry.CurrentValues[entry.CurrentValues.Properties[i].Name].ToString(),
                        DataType = value == null ? null : entry.CurrentValues.Properties[i].GetType().ToString()
                    };
                    foreach (var item in zh)
                    {
                        if (item.Name.Equals(logItem.Field))
                        {
                            //获取属性的描述
                            Object[] obs = item.GetCustomAttributes(typeof(DescriptionAttribute), false);
                            foreach (DescriptionAttribute record in obs)
                            {
                                logItem.FieldName = record.Description;
                                //Console.WriteLine("类型：{0}", record.Description);

                            }
                        }
                    }
                    logItem.Init();
                    dataLog.LogItems.Add(logItem);
                }
                catch (Exception ex)
                {
                    Console.WriteLine("错误提示：==========" + ex.ToString());
                }
            }
            _dataCache.AddDataLog(dataLog);
        }

        /// <summary>
        /// 获取修改数据的日志信息
        /// </summary>
        /// <param name="entry"></param>
        private void GetModifiedLog(EntityEntry entry)
        {
            var entityName = "";
            _cache.TryGetValue(entry.Entity.GetType().ToString() + "-Name", out entityName);
            DataLogEntity dataLog = new DataLogEntity();
            dataLog.Init();
            dataLog.Name = entityName;
            dataLog.OperateType = 20;
            dataLog.EntityName = entry.Entity.GetType().ToString();
            Type t = entry.Entity.GetType();
            PropertyInfo[] zh = t.GetProperties();
            dataLog.LogItems = new List<DataLogItemEntity>();

            for (int i = 0; i < entry.CurrentValues.Properties.Count; i++)
            {
                if (entry.CurrentValues.Properties[i].Name.Equals("Id"))
                {
                    dataLog.EntityKey = entry.CurrentValues[entry.CurrentValues.Properties[i].Name].ToString();
                }
                Console.WriteLine(entry.CurrentValues.Properties[i].Name + "==================");
                Console.WriteLine(entry.CurrentValues[entry.CurrentValues.Properties[i].Name]);
                object currentValues = entry.CurrentValues[entry.CurrentValues.Properties[i].Name];
                object originalValues = entry.OriginalValues[entry.OriginalValues.Properties[i].Name];
                try
                {
                    DataLogItemEntity logItem = new DataLogItemEntity()
                    {
                        Field = entry.CurrentValues.Properties[i].Name,
                        NewValue = currentValues == null ? null : entry.CurrentValues[entry.CurrentValues.Properties[i].Name].ToString(),
                        DataType = currentValues == null ? null : entry.CurrentValues.Properties[i].GetType().ToString(),
                        OriginalValue = originalValues == null ? null : entry.OriginalValues[entry.OriginalValues.Properties[i].Name].ToString()
                    };
                    //值有变化才记录日记
                    if (logItem.OriginalValue != logItem.NewValue)
                    {
                        foreach (var item in zh)
                        {
                            if (item.Name.Equals(logItem.Field))
                            {
                                //获取属性的描述
                                Object[] obs = item.GetCustomAttributes(typeof(DescriptionAttribute), false);
                                foreach (DescriptionAttribute record in obs)
                                {
                                    logItem.FieldName = record.Description;
                                }
                            }
                        }
                        logItem.Init();
                        dataLog.LogItems.Add(logItem);
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("错误提示：==========" + ex.ToString());
                }
            }
            _dataCache.AddDataLog(dataLog);
        }

        /// <summary>
        /// 获取删除数据的日志信息
        /// </summary>
        /// <param name="entry"></param>
        private void GetDeletedLog(EntityEntry entry)
        {
            var entityName = "";
            _cache.TryGetValue(entry.Entity.GetType().ToString() + "-Name", out entityName);
            DataLogEntity dataLog = new DataLogEntity();
            dataLog.Init();
            dataLog.Name = entityName;
            dataLog.OperateType = 30;
            dataLog.EntityName = entry.Entity.GetType().ToString();
            Type t = entry.Entity.GetType();
            PropertyInfo[] zh = t.GetProperties();
            dataLog.LogItems = new List<DataLogItemEntity>();
            for (int i = 0; i < entry.CurrentValues.Properties.Count; i++)
            {
                if (entry.CurrentValues.Properties[i].Name.Equals("Id"))
                {
                    dataLog.EntityKey = entry.CurrentValues[entry.CurrentValues.Properties[i].Name].ToString();
                }
                Console.WriteLine(entry.CurrentValues.Properties[i].Name + "==================");
                Console.WriteLine(entry.CurrentValues[entry.CurrentValues.Properties[i].Name]);
                object value = entry.CurrentValues[entry.CurrentValues.Properties[i].Name];
                try
                {
                    DataLogItemEntity logItem = new DataLogItemEntity()
                    {
                        Field = entry.CurrentValues.Properties[i].Name,
                        //FieldName = entry.CurrentValues.Properties[i].PropertyInfo.ToString(),
                        NewValue = value == null ? null : entry.CurrentValues[entry.CurrentValues.Properties[i].Name].ToString(),
                        DataType = value == null ? null : entry.CurrentValues.Properties[i].GetType().ToString()
                    };
                    foreach (var item in zh)
                    {
                        if (item.Name.Equals(logItem.Field))
                        {
                            //获取属性的描述
                            Object[] obs = item.GetCustomAttributes(typeof(DescriptionAttribute), false);
                            foreach (DescriptionAttribute record in obs)
                            {
                                logItem.FieldName = record.Description;
                                //Console.WriteLine("类型：{0}", record.Description);

                            }
                        }
                    }
                    logItem.Init();
                    dataLog.LogItems.Add(logItem);
                }
                catch (Exception ex)
                {
                    Console.WriteLine("错误提示：==========" + ex.ToString());
                }
            }
            _dataCache.AddDataLog(dataLog);
        }



        #region DbSets

        /// <summary>
        /// 用户
        /// </summary>
        public DbSet<UserEntity> Users { get; set; }

        /// <summary>
        /// 用户离职资料变更
        /// </summary>
        public DbSet<UserDimissionDataAlterEntity> UserDimissionDataAlter { get; set; }

        /// <summary>
        /// 角色
        /// </summary>
        public DbSet<RoleEntity> Roles { get; set; }

        /// <summary>
        /// 菜单
        /// </summary>
        public DbSet<MenuEntity> Menus { get; set; }

        /// <summary>
        /// 用户角色关系
        /// </summary>
        public DbSet<UserRoleEntity> UserRoles { get; set; }

        /// <summary>
        /// 角色菜单关系
        /// </summary>
        public DbSet<RoleMenuEntity> RoleMenus { get; set; }

        /// <summary>
        /// 路径码
        /// </summary>
        public DbSet<PathCodeEntity> PathCodes { get; set; }

        /// <summary>
        /// 页面访问记录
        /// </summary>
        public DbSet<PageViewEntity> PageViews { get; set; }

        /// <summary>
        /// 登录日志
        /// </summary>
        public DbSet<LoginLogEntity> LoginLogs { get; set; }

        /// <summary>
        /// 系统配置
        /// </summary>
        public DbSet<SystemConfigEntity> SystemConfigs { get; set; }

        /// <summary>
        /// 区域
        /// </summary>
        public DbSet<AreaEntity> Areas { get; set; }

        /// <summary>
        /// 区域分配
        /// </summary>
        public DbSet<DistributionAreaEntity> DistributionArea { get; set; }


        /// <summary>
        /// 巡检用户
        /// </summary>
        public DbSet<XJUserEntity> XJUser { get; set; }

        /// <summary>
        /// 巡检数据
        /// </summary>
        public DbSet<XJDataEntity> XJData { get; set; }

        /// <summary>
        /// 异常车辆
        /// </summary>
        public DbSet<CarAbnormalEntity> CarAbnormal { get; set; }

        /// <summary>
        /// 车辆巡检设置异常时间
        /// </summary>
        public DbSet<CarXJAbnormalTimeEntity> CarXJAbnormalTime { get; set; }

        /// <summary>
        /// 车辆资料
        /// </summary>
        public DbSet<CarInfoEntity> CarInfo { get; set; }

        /// <summary>
        /// 车队资料
        /// </summary>
        public DbSet<MotorCadeInfoEntity> MotorCadeInfo { get; set; }

        /// <summary>
        /// 客户分类
        /// </summary>
        public DbSet<CostomerTypeEntity> CostomerType { get; set; }

        /// <summary>
        /// 公司
        /// </summary>
        public DbSet<DepartmentEntity> Departments { get; set; }


        /// <summary>
        /// 字典组
        /// </summary>
        public DbSet<TypeGroupEntity> TypeGroup { get; set; }

        /// <summary>
        /// 字典
        /// </summary>
        public DbSet<TypeEntity> Type { get; set; }

        /// <summary>
        /// 系统-数据日志信息
        /// </summary>
        public DbSet<DataLogEntity> DataLog { get; set; }

        /// <summary>
        /// 系统-操作日志明细信息
        /// </summary>
        public DbSet<DataLogItemEntity> DataLogItem { get; set; }

        /// <summary>
        /// 操作日志信息类
        /// </summary>
        public DbSet<OperateLogEntity> OperateLog { get; set; }

        /// <summary>
        /// 实体类——实体信息
        /// </summary>
        public DbSet<EntityInfoEntity> EntityInfo { get; set; }

        /// <summary>
        /// 实体类——功能信息
        /// </summary>
        public DbSet<FunctionEntity> Function { get; set; }

        /// <summary>
        /// 实体类——技术心得
        /// </summary>
        public DbSet<ShareMessEntity> ShareMess { get; set; }

        /// <summary>
        /// 实体类——车辆审核
        /// </summary>
        public DbSet<admCarEntity> admCar { get; set; }

        /// <summary>
        /// 实体类——联系人历史
        /// </summary>
        public DbSet<HistoryContactsEntity> HistoryContacts { get; set; }

        /// <summary>
        /// 实体类——维护数据
        /// </summary>
        public DbSet<MaintainDataEntity> MaintainData { get; set; }

        /// <summary>
        /// 实体类——历史巡检数据
        /// </summary>
        public DbSet<HistoryXJDataEntity> HistoryXJData { get; set; }

        /// <summary>
        /// 实体类——历史维护数据
        /// </summary>
        public DbSet<HistoryMaintainDataEntity> HistoryMaintainData { get; set; }

        /// <summary>
        /// 实体类——历史正常巡检记录
        /// </summary>
        public DbSet<HistoryXJNormalEntity> HistoryXJNormal { get; set; }

        /// <summary>
        /// 实体类——维护单异常记录
        /// </summary>
        public DbSet<AbnormalRecordEntity> AbnormalRecord { get; set; }

        /// <summary>
        /// 实体类——车辆安装异常记录
        /// </summary>
        public DbSet<InstallAbnormalRecordEntity> InstallAbnormalRecord { get; set; }

        /// <summary>
        /// 实体类——巡检车辆的故障描述
        /// </summary>
        public DbSet<FaultDescriptionEntity> FaultDescription { get; set; }

        /// <summary>
        /// 测试实体
        /// </summary>
        public DbSet<SMSDataEntity> SMSData { get; set; }

        /// <summary>
        /// 油检车辆
        /// </summary>
        public DbSet<YjCarEntity> YjCar { get; set; }

        /// <summary>
        /// 油检异常
        /// </summary>
        public DbSet<OilAbnormalEntity> OilAbnormal { get; set; }

        //--------------------OA新装模块---------------------
        /// <summary>
        /// 实体类——新装单
        /// </summary>
        public DbSet<InstallEntity> Install { get; set; }

        /// <summary>
        /// 实体类——新装单的配件
        /// </summary>
        public DbSet<partsEntity> parts { get; set; }

        /// <summary>
        /// 实体类——仓库Sim表
        /// </summary>
        public DbSet<CKSIMInfoEntity> CKSIMInfo { get; set; }
        //--------------------OA新装模块---------------------

        /// <summary>
        /// 实体类——组表
        /// </summary>
        public DbSet<TGroupEntity> TGroup { get; set; }

        /// <summary>
        /// 实体类——用户组表
        /// </summary>
        public DbSet<UsersGroupRelationEntity> UsersGroupRelation { get; set; }

        /// <summary>
        /// 实体类——基础资料表
        /// </summary>
        public DbSet<BasicInformationEntity> BasicInformation { get; set; }

        /// <summary>
        /// 实体类——新装挂账表
        /// </summary>
        public DbSet<InstallAccountEntity> InstallAccount { get; set; }

        /// <summary>
        /// 实体类——新装回款表
        /// </summary>
        public DbSet<InstallPaymentEntity> InstallPayment { get; set; }

        /// <summary>
        /// 实体类——服务费收款记录表
        /// </summary>
        public DbSet<ServiceFeeRecordsEntity> ServiceFeeRecords { get; set; }

        /// <summary>
        /// 实体类——回款表
        /// </summary>
        public DbSet<CollectionEntity> Collection { get; set; }

        /// <summary>
        /// 实体类——提成表
        /// </summary>
        public DbSet<CommissionEntity> Commission { get; set; }

        /// <summary>
        /// 实体类——新装批量挂账记录表
        /// </summary>
        public DbSet<InstallBatchAccountEntity> InstallBatchAccount { get; set; }

        /// <summary>
        /// 实体类——新装批量回款记录表
        /// </summary>
        public DbSet<InstallBatchPaymentEntity> InstallBatchPayment { get; set; }

        /// <summary>
        /// 实体类——服务费批量收款记录表
        /// </summary>
        public DbSet<ServiceFeeBatchPaymentEntity> ServiceFeeBatchPayment { get; set; }

        /// <summary>
        /// 实体类——实体字段表
        /// </summary>
        public DbSet<ClassFieldEntity> ClassField { get; set; }

        /// <summary>
        /// 实体类——用户实体字段表
        /// </summary>
        public DbSet<UserClassFieldEntity> UserClassField { get; set; }

        /// <summary>
        /// 实体类——财务其他任务表
        /// </summary>
        public DbSet<FinanceOtherTaskEntity> FinanceOtherTask { get; set; }

        /// <summary>
        /// 实体类——财务提成模式表
        /// </summary>
        public DbSet<CommissionModelEntity> CommissionModel { get; set; }

        /// <summary>
        /// 实体类——财务批量市场费记录表
        /// </summary>
        public DbSet<BatchMarketFeeEntity> BatchMarketFee { get; set; }

        /// <summary>
        /// 实体类——财务导出记录表
        /// </summary>
        public DbSet<FinanceExportRecordEntity> FinanceExportRecord { get; set; }

        /// <summary>
        /// 其他任务-常规任务
        /// </summary>
        public DbSet<RoutineTaskEntity> RoutineTask { get; set; }

        /// <summary>
        /// 任务类型角色配置表
        /// </summary>
        public DbSet<TaskTypeRoleConfigEntity> TaskTypeRoleConfig { get; set; }

        /// <summary>
        /// 入账数据记录表
        /// </summary>
        public DbSet<CustfinaRecordsEntity> CustfinaRecords { get; set; }

        /// <summary>
        /// 入账数据挂账记录表
        /// </summary>
        public DbSet<InstallAccountRecordsEntity> InstallAccountRecords { get; set; }

        /// <summary>
        /// 财务批量操作记录表
        /// </summary>
        public DbSet<FinanceBatchOperationRecordEntity> FinanceBatchOperationRecord { get; set; }

        /// <summary>
        /// 实体类——客户档案表
        /// </summary>
        public DbSet<CustomerArchivesEntity> CustomerArchives { get; set; }

        /// <summary>
        /// 实体类——车辆资料库表
        /// </summary>
        public DbSet<CarDataLibraryEntity> CarDataLibrary { get; set; }

                /// <summary>
        /// 实体类——客户合同表
        /// </summary>
        public DbSet<CustomerArcovenantEntity> CustomerArcovenant { get; set; }

        /// <summary>
        /// 实体类--客户档案变更记录表
        /// </summary>
        public DbSet<CustomerArchivesChangeContentEntity> CustomerArchivesChangeContent { get; set; }

        /// <summary>
        /// 实体类——行业客户入账表
        /// </summary>
        public DbSet<IndustryCustomerAccountEntity> IndustryCustomerAccount { get; set; }

        /// <summary>
        /// 实体类——行业客户入账表
        /// </summary>
        public DbSet<IndustryCustomerAccountDetailsEntity> IndustryCustomerAccountDetails { get; set; }

        /// <summary>
        /// 实体类--个人货车跟进记录表
        /// </summary>
        public DbSet<PrivateTruckChangeContentEntity> PrivateTruckChangeContent { get; set; }

        /// <summary>
        /// 实体类--入账记录查询行业表
        /// </summary>
        public DbSet<RecordEntryIndustryEntity> RecordEntryIndustry{ get; set; }

        /// <summary>
        /// 实体类--入账记录查询基础表
        /// </summary>
        public DbSet<RecordEntryFoundationEntity> RecordEntryFoundation { get; set; }

        /// <summary>
        /// 实体类--行业客户信息表 
        /// </summary>
        public DbSet<IndustryCustomerMessageEntity> IndustryCustomerMessage { get; set; }

        /// <summary>
        /// 实体类--行业入账表 
        /// </summary>
        public DbSet<IndustryRecordedDetailsEntity> IndustryRecordedDetails { get; set; }

        /// <summary>
        /// 实体类--客户跟进记录表 
        /// </summary>
        public DbSet<CustomerFollowRecordEntity> CustomerFollowRecord { get; set; }

        /// <summary>
        /// 实体类--客户联系表 
        /// </summary>
        public DbSet<CustomerContactEntity> CustomerContact { get; set; }

        /// <summary>
        /// 实体类--一站式 过户表
        /// </summary>
        public DbSet<OneStopTransferEntity> OneStopTransfer { get; set; }

        /// <summary>
        /// 实体类--一站式从业资格证表  
        /// </summary>
        public DbSet<OneStopQualificationEntity> OneStopQualification { get; set; }

        /// <summary>
        /// 实体类--一站式保险表  
        /// </summary>
        public DbSet<OneStopInSuranceEntity> OneStopInSurance { get; set; }

        /// <summary>
        /// 实体类--一站式保险购买种类表  
        /// </summary>
        public DbSet<OneStopinSurancePurchaseTypesEntity> OneStopinSurancePurchaseTypes { get; set; }

        /// <summary>
        /// 实体类--一站式年检表  
        /// </summary>
        public DbSet<OneStopAnnualDetectionEntity> OneStopAnnualDetection { get; set; }

        /// <summary>
        /// 实体类--一站式工商职业执照表  
        /// </summary>
        public DbSet<OneStopBusinessLicenseEntity> OneStopBusinessLicense { get; set; }

        /// <summary>
        /// 实体类--一站式年审表  
        /// </summary>
        public DbSet<OneStopAnnualAuditEntity> OneStopAnnualAudit { get; set; }

        /// <summary>
        /// 实体类--设备单价提成表  
        /// </summary>
        public DbSet<EquipmentMonovalentCommissionEntity> EquipmentMonovalentCommission { get; set; }

        /// <summary>
        /// 实体类--钉钉角色表  
        /// </summary>
        public DbSet<DingTalkRolesEntity> DingTalkRoles { get; set; }

        /// <summary>
        /// 实体类--钉钉菜单表  
        /// </summary>
        public DbSet<DingTalkMenusEntity> DingTalkMenus { get; set; }

        /// <summary>
        /// 实体类--钉钉菜单跟角色关系表  
        /// </summary>
        public DbSet<DingTalkRolesMenusEntity> DingTalkRolesMenus { get; set; }

        /// <summary>
        /// 实体类--用户跟钉钉角色关系表  
        /// </summary>
        public DbSet<DingTalkUserRolesEntity> DingTalkUserRoles { get; set; }

        /// <summary>
        /// 实体类--退网任务表  
        /// </summary>
        public DbSet<ExitWebTaskEntity> ExitWebTask { get; set; }

        /// <summary>
        /// 实体类--GPS入网证明表  
        /// </summary>
        public DbSet<GpsNetworkAccessProveEntity> GpsNetworkAccessProve { get; set; }

        /// <summary>
        /// 实体类--智能视频入网证明表  
        /// </summary>
        public DbSet<IntelligentVideoNetworkAccessProveEntity> IntelligentVideoNetworkAccessProve { get; set; }

        /// <summary>
        /// 实体类--入网证明设备信息表  
        /// </summary>
        public DbSet<NetworkAccessProveEquipmentMessageEntity> NetworkAccessProveEquipmentMessage { get; set; }

        /// <summary>
        /// 实体类--用户变更记录表  
        /// </summary>
        public DbSet<UserChangeContentEntity> UserChangeContent { get; set; }

        /// <summary>
        /// 实体类--客户管理数据分析  
        /// </summary>
        public DbSet<CustomerDataAnalyseEntity> CustomerDataAnalyse { get; set; }

        /// <summary>
        /// 实体类--欠款管理数据分析  
        /// </summary>
        public DbSet<DefaultersDataAnalyseEntity> DefaultersDataAnalyse { get; set; }

        /// <summary>
        /// 实体类--回款管理数据分析  
        /// </summary>
        public DbSet<PaymentDataAnalyseEntity> PaymentDataAnalyse { get; set; }

        /// <summary>
        /// 实体类--量化管理数据分析  
        /// </summary>
        public DbSet<QuantifyDataAnalyseEntity> QuantifyDataAnalyse { get; set; }

        /// <summary>
        /// 实体类--GPS续费证明
        /// </summary>
        public DbSet<GpsRenewalProveEntity> GpsRenewalProve { get; set; }

        /// <summary>
        /// 实体类--短信模板
        /// </summary>
        public DbSet<SmsTemplateEntity> SmsTemplate { get; set; }

        /// <summary>
        /// 实体类--联系电话实体
        /// </summary>
        public DbSet<CustomerarCarNumTelephoneEntity> CustomerarCarNumTelephone { get; set; }

        /// <summary>
        ///  统一用户外部绑定表
        /// </summary>
        public DbSet<ExtUserBindingEntity> ExtUserBindings { get; set; }

        /// <summary>
        /// 实体类--退网证明实体
        /// </summary>
        public DbSet<ExitWebProveEntity> ExitWebProve { get; set; }

        /// <summary>
        /// 实体类--维修证明实体
        /// </summary>
        public DbSet<MaintainProveEntity> MaintainProve { get; set; }

        /// <summary>
        /// 实体类--更换证明实体
        /// </summary>
        public DbSet<ReplaceGpsDeviceModeProveEntity> ReplaceGpsDeviceModeProve { get; set; }

        /// <summary>
        /// 实体类--转网任务实体
        /// </summary>
        public DbSet<TransferNetworkTaskEntity> TransferNetworkTask { get; set; }

        /// <summary>
        /// 实体类--转网任务处理记录实体
        /// </summary>
        public DbSet<TransferNetworkTaskProcessEntity> TransferNetworkTaskProcess { get; set; }

        /// <summary>
        /// 实体类--付款单导出记录
        /// </summary>
        public DbSet<PaymentSingleExportRecordEntity> PaymentSingleExportRecord { get; set; }

        /// <summary>
        /// 实体类--钉钉通知
        /// </summary>
        public DbSet<DingTalkNoticeEntity> DingTalkNotice { get; set; }

        /// <summary>
        /// 实体类--每日汇总
        /// </summary>
        public DbSet<DailySummaryEntity> DailySummary { get; set; }

        /// <summary>
        /// 实体类--设备信息绑定
        /// </summary>
        public DbSet<EquipmentMessageBindEntity> EquipmentMessageBind { get; set; }

        public DbSet<NotificationLogEntity> NotificationLog { get; set; }

        /// <summary>
        /// 通知提醒配置
        /// </summary>
        public DbSet<NotificationConfigEntity> NotificationConfig { get; set; }

        /// <summary>
        /// 通知配置用户关联
        /// </summary>
        public DbSet<NotificationConfigUserEntity> NotificationConfigUser { get; set; }

        /// <summary>
        /// 预警规则表
        /// </summary>
        public DbSet<WarningRuleEntity> WarningRule { get; set; }

        /// <summary>
        /// 异常池主表
        /// </summary>
        public DbSet<AbnormalPoolEntity> AbnormalPool { get; set; }

        /// <summary>
        /// 异常说明表
        /// </summary>
        public DbSet<AbnormalRemarkEntity> AbnormalRemark { get; set; }

        /// <summary>
        /// 升级预警表
        /// </summary>
        public DbSet<WarningUpgradeEntity> WarningUpgrade { get; set; }

        #endregion
    }
}
