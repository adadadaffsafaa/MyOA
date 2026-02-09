using AutoMapper;
using HanSa.Core.Models.Sys;
using JC.Core.Data.Entity.Sys;
using JC.Core.Data.Entity.XJData;
using JC.Core.Models.BasicData;
using JC.Core.Models.Sys;
using JC.Core.Models.XJData;
using JC.Core.Data.Entity;
using JC.Core.Models;
using JC.Core.Models.Enum;
using JC.Core.Data.Entity.logging;
using JC.Core.Models.logging;
using JC.Core.Models.YjCar;
using JC.Core.Models.Install;
using JC.Core.Data.Entity.Install;
using JC.Core.Models.parts;
using JC.Core.Models.CKSIMInfo;
using JC.Core.Models.Finance;
using JC.Core.Data.Entity.Finance;
using JC.Core.Models.FinanceExportRecord;
using JC.Core.Models.Entity;
using JC.Core.Models.FinanceOtherTask;
using JC.Core.Data.Entity.OtherTasks;
using JC.Core.Models.RoutineTask;
using JC.Core.Models.Customer;
using JC.Core.Data.Entity.Customer;
using JC.Core.Data.Entity.DingTalkConfiguration;
using JC.Core.Models.SMS;
using JC.Core.Data.Entity.SMS;
using JC.Core.Models.CarDataLibrary;
using JC.Core.Data.Entity.CarDataLibrary;
using JC.Core.Models.Prove;
using JC.Core.Data.Entity.Prove;
using JC.Core.Models.OtherTasks;
using JC.Core.Data.Entity.Notifications;
using JC.Core.Models.Notifications;
using JC.Core.Data.Entity.AbnormalDaily;
using JC.Core.Models.AbnormalDaily;

namespace JC.CoreServices
{
    /// <summary>
    /// 模块初始化
    /// </summary>
    public class JuCheapModuleInitializer : ModuleInitializer
    {
        /// <summary>
        /// 加载AutoMapper配置
        /// </summary>
        /// <param name="config"></param>
        public override void LoadAutoMapper(IMapperConfigurationExpression config)
        {
            config.CreateMap<UserEntity, UserDto>().ReverseMap();
            config.CreateMap<UserEntity, UserAddDto>().ReverseMap();
            config.CreateMap<UserEntity, UserUpdateDto>().ReverseMap();
            config.CreateMap<UserDto, UserUpdateDto>().ReverseMap();
            config.CreateMap<UserDto, UserPwdDto>().ReverseMap();
            config.CreateMap<UserRoleEntity, UserRoleDto>().ReverseMap();
            config.CreateMap<RoleEntity, RoleDto>().ReverseMap();
            config.CreateMap<RoleMenuDto, RoleMenuEntity>().ReverseMap();
            config.CreateMap<PageViewEntity, VisitDto>()
                .ForMember(v => v.VisitDate, e => e.MapFrom(pv => pv.CreateDateTime))
                .ReverseMap();
            config.CreateMap<LoginLogEntity, LoginLogDto>().ReverseMap();
            config.CreateMap<MenuEntity, MenuDto>()
                .ForMember(m => m.Type, e => e.MapFrom(item => (MenuType)item.Type))
                .ReverseMap();
            config.CreateMap<MenuEntity, TreeDto>()
                .ForMember(m => m.id, e => e.MapFrom(item => item.Id))
                .ForMember(m => m.pId, e => e.MapFrom(item => item.ParentId))
                .ForMember(m => m.name, e => e.MapFrom(item => item.Name));
            config.CreateMap<RoleEntity, TreeDto>()
                .ForMember(m => m.id, e => e.MapFrom(item => item.Id))
                .ForMember(m => m.name, e => e.MapFrom(item => item.Name));

            config.CreateMap<DepartmentEntity, DepartmentDto>().ReverseMap();
            config.CreateMap<AreaEntity, AreaDto>().ReverseMap();
            config.CreateMap<TypeEntity, TypeDto>().ReverseMap();
            config.CreateMap<TypeGroupEntity, TypeGroupDto>().ReverseMap();

            config.CreateMap<DistributionAreaEntity, DistributionAreaAddDto>().ReverseMap();
            config.CreateMap<DistributionAreaEntity, DistributionAreaDto>().ReverseMap();

            config.CreateMap<CostomerTypeEntity, CostomerTypeAddDto>().ReverseMap();
            config.CreateMap<CostomerTypeEntity, CostomerTypeUpdateDto>().ReverseMap();
            config.CreateMap<CostomerTypeEntity, CostomerTypeDto>().ReverseMap();
            config.CreateMap<CostomerTypeDto, CostomerTypeUpdateDto>().ReverseMap();

            config.CreateMap<XJUserEntity, XJUserAddDto>().ReverseMap();
            config.CreateMap<XJUserEntity, XJUserUpdateDto>().ReverseMap();
            config.CreateMap<XJUserEntity, XJUserDto>().ReverseMap();
            config.CreateMap<XJUserDto, XJUserUpdateDto>().ReverseMap();

            config.CreateMap<YjCarEntity, YjCarDto>().ReverseMap();
            config.CreateMap<YjCarEntity, YjCarAddDto>().ReverseMap();
            config.CreateMap<YjCarEntity, YjCarUpdateDto>().ReverseMap();

            config.CreateMap<MotorCadeInfoEntity, MotorCadeInfoDto>().ReverseMap();
            config.CreateMap<MotorCadeInfoEntity, MotorCadeInfoAddDto>().ReverseMap();
            config.CreateMap<MotorCadeInfoEntity, MotorCadeInfoUpdateDto>().ReverseMap();
            config.CreateMap<MotorCadeInfoDto, MotorCadeInfoUpdateDto>().ReverseMap();

            config.CreateMap<CarInfoEntity, CarInfoDto>().ReverseMap();
            config.CreateMap<CarInfoEntity, CarInfoAddDto>().ReverseMap();
            config.CreateMap<CarInfoEntity, CarInfoUpdateDto>().ReverseMap();
            config.CreateMap<CarInfoDto, CarInfoUpdateDto>().ReverseMap();

            //资料管理-技术心得
            config.CreateMap<ShareMessEntity, ShareMessDto>().ReverseMap();
            config.CreateMap<ShareMessEntity, ShareMessAddDto>().ReverseMap();
            config.CreateMap<ShareMessEntity, ShareMessUpdateDto>().ReverseMap();
            config.CreateMap<ShareMessDto, ShareMessUpdateDto>().ReverseMap();

            //巡检数据
            config.CreateMap<XJDataEntity, XJDataDto>().ReverseMap();
            config.CreateMap<XJDataEntity, XJDataAddDto>().ReverseMap();
            config.CreateMap<XJDataEntity, XJDataUpdateDto>().ReverseMap();
            config.CreateMap<XJDataDto, XJDataUpdateDto>().ReverseMap();

            //异常车辆
            config.CreateMap<CarAbnormalEntity, CarAbnormalDto>().ReverseMap();
            config.CreateMap<CarAbnormalEntity, CarAbnormalAddDto>().ReverseMap();
            config.CreateMap<CarAbnormalEntity, CarAbnormalUpdateDto>().ReverseMap();
            config.CreateMap<CarAbnormalDto, CarAbnormalUpdateDto>().ReverseMap();

            //车辆巡检设置异常时间
            config.CreateMap<CarXJAbnormalTimeEntity, CarXJAbnormalTimeDto>().ReverseMap();
            config.CreateMap<CarXJAbnormalTimeEntity, CarXJAbnormalTimeAddDto>().ReverseMap();
            config.CreateMap<CarXJAbnormalTimeEntity, CarXJAbnormalTimeUpdateDto>().ReverseMap();
            config.CreateMap<CarXJAbnormalTimeDto, CarXJAbnormalTimeUpdateDto>().ReverseMap();

            //车辆审核
            config.CreateMap<admCarEntity, admCarDto>().ReverseMap();
            config.CreateMap<admCarEntity, admCarAddDto>().ReverseMap();
            config.CreateMap<admCarEntity, admCarUpdateDto>().ReverseMap();
            config.CreateMap<admCarDto, admCarUpdateDto>().ReverseMap();

            //联系人历史
            config.CreateMap<HistoryContactsEntity, HistoryContactsDto>().ReverseMap();
            config.CreateMap<HistoryContactsEntity, HistoryContactsAddDto>().ReverseMap();
            config.CreateMap<HistoryContactsEntity, HistoryContactsUpdateDto>().ReverseMap();
            config.CreateMap<HistoryContactsDto, HistoryContactsUpdateDto>().ReverseMap();

            //维护数据
            config.CreateMap<MaintainDataEntity, MaintainDataDto>().ReverseMap();
            config.CreateMap<MaintainDataEntity, MaintainDataAddDto>().ReverseMap();
            config.CreateMap<MaintainDataEntity, MaintainDataUpdateDto>().ReverseMap();
            config.CreateMap<MaintainDataDto, MaintainDataUpdateDto>().ReverseMap();

            //历史巡检数据
            config.CreateMap<HistoryXJDataEntity, HistoryXJDataDto>().ReverseMap();
            config.CreateMap<HistoryXJDataEntity, HistoryXJDataAddDto>().ReverseMap();
            config.CreateMap<HistoryXJDataEntity, HistoryXJDataUpdateDto>().ReverseMap();
            config.CreateMap<HistoryXJDataDto, HistoryXJDataUpdateDto>().ReverseMap();

            //历史维护数据
            config.CreateMap<HistoryMaintainDataEntity, MaintainDataDto>().ReverseMap();
            config.CreateMap<HistoryMaintainDataEntity, HistoryMaintainDataDto>().ReverseMap();
            config.CreateMap<HistoryMaintainDataEntity, HistoryMaintainDataAddDto>().ReverseMap();
            config.CreateMap<HistoryMaintainDataEntity, HistoryMaintainDataUpdateDto>().ReverseMap();
            config.CreateMap<HistoryMaintainDataDto, HistoryMaintainDataUpdateDto>().ReverseMap();

            //维护单异常记录
            config.CreateMap<AbnormalRecordEntity, AbnormalRecordDto>().ReverseMap();
            config.CreateMap<AbnormalRecordEntity, AbnormalRecordAddDto>().ReverseMap();
            config.CreateMap<AbnormalRecordEntity, AbnormalRecordUpdateDto>().ReverseMap();
            config.CreateMap<AbnormalRecordDto, AbnormalRecordUpdateDto>().ReverseMap();

            //安装单车辆异常记录
            config.CreateMap<InstallAbnormalRecordEntity, InstallAbnormalRecordDto>().ReverseMap();
            config.CreateMap<InstallAbnormalRecordEntity, InstallAbnormalRecordAddDto>().ReverseMap();
            config.CreateMap<InstallAbnormalRecordEntity, InstallAbnormalRecordUpdateDto>().ReverseMap();
            config.CreateMap<InstallAbnormalRecordDto, InstallAbnormalRecordUpdateDto>().ReverseMap();

            //功能日志管理
            config.CreateMap<FunctionEntity, FunctionDto>().ReverseMap();
            //config.CreateMap<FunctionEntity, FunctionAddDto>().ReverseMap();
            //config.CreateMap<FunctionEntity, FunctionUpdateDto>().ReverseMap();
            //config.CreateMap<FunctionDto, FunctionUpdateDto>().ReverseMap();

            //实体信息日志
            config.CreateMap<EntityInfoEntity, EntityInfoDto>().ReverseMap();

            //巡检车辆的故障描述
            config.CreateMap<FaultDescriptionEntity, FaultDescriptionDto>().ReverseMap();
            config.CreateMap<FaultDescriptionEntity, FaultDescriptionAddDto>().ReverseMap();
            config.CreateMap<FaultDescriptionEntity, FaultDescriptionUpdateDto>().ReverseMap();
            config.CreateMap<FaultDescriptionDto, FaultDescriptionUpdateDto>().ReverseMap();

            //油检数据
            config.CreateMap<OilAbnormalEntity, OilAbnormalDto>().ReverseMap();


            //【新装模块】
            //新装单
            config.CreateMap<InstallEntity, InstallDto>().ReverseMap();
            config.CreateMap<InstallEntity, InstallAddDto>().ReverseMap();
            config.CreateMap<InstallEntity, InstallUpdateDto>().ReverseMap();
            config.CreateMap<InstallDto, InstallUpdateDto>().ReverseMap();

            //新装单常规配件表
            config.CreateMap<partsEntity, partsDto>().ReverseMap();
            config.CreateMap<partsEntity, partsAddDto>().ReverseMap();
            config.CreateMap<partsEntity, partsUpdateDto>().ReverseMap();
            config.CreateMap<partsDto, partsUpdateDto>().ReverseMap();

            //仓库Sim表
            config.CreateMap<CKSIMInfoEntity, CKSIMInfoDto>().ReverseMap();
            config.CreateMap<CKSIMInfoEntity, CKSIMInfoAddDto>().ReverseMap();
            config.CreateMap<CKSIMInfoEntity, CKSIMInfoUpdateDto>().ReverseMap();
            config.CreateMap<CKSIMInfoDto, CKSIMInfoUpdateDto>().ReverseMap();

            //组表
            config.CreateMap<TGroupEntity, TGroupDto>().ReverseMap();
            config.CreateMap<TGroupEntity, TGroupAddDto>().ReverseMap();
            config.CreateMap<TGroupEntity, TGroupUpdateDto>().ReverseMap();
            config.CreateMap<TGroupDto, TGroupUpdateDto>().ReverseMap();

            //用户组关联表
            config.CreateMap<UsersGroupRelationEntity, UsersGroupRelationDto>().ReverseMap();
            config.CreateMap<UsersGroupRelationEntity, UsersGroupRelationAddDto>().ReverseMap();
            config.CreateMap<UsersGroupRelationEntity, UsersGroupRelationUpdateDto>().ReverseMap();
            config.CreateMap<UsersGroupRelationDto, UsersGroupRelationUpdateDto>().ReverseMap();

            //基础资料表
            config.CreateMap<BasicInformationEntity, BasicInformationDto>().ReverseMap();
            config.CreateMap<BasicInformationEntity, BasicInformationAddDto>().ReverseMap();
            config.CreateMap<BasicInformationEntity, BasicInformationUpdateDto>().ReverseMap();
            config.CreateMap<BasicInformationDto, BasicInformationUpdateDto>().ReverseMap();

            //新装挂账表
            config.CreateMap<InstallAccountEntity, InstallAccountDto>().ReverseMap();
            config.CreateMap<InstallAccountEntity, InstallAccountAddDto>().ReverseMap();
            config.CreateMap<InstallAccountEntity, InstallAccountUpdateDto>().ReverseMap();
            config.CreateMap<InstallAccountDto, InstallAccountUpdateDto>().ReverseMap();

            //新装回款表
            config.CreateMap<InstallPaymentEntity, InstallPaymentDto>().ReverseMap();
            config.CreateMap<InstallPaymentEntity, InstallPaymentAddDto>().ReverseMap();
            config.CreateMap<InstallPaymentEntity, InstallPaymentUpdateDto>().ReverseMap();
            config.CreateMap<InstallPaymentDto, InstallPaymentUpdateDto>().ReverseMap();

            //服务费收款记录表
            config.CreateMap<ServiceFeeRecordsEntity, ServiceFeeRecordsDto>().ReverseMap();
            config.CreateMap<ServiceFeeRecordsEntity, ServiceFeeRecordsAddDto>().ReverseMap();
            config.CreateMap<ServiceFeeRecordsEntity, ServiceFeeRecordsUpdateDto>().ReverseMap();
            config.CreateMap<ServiceFeeRecordsDto, ServiceFeeRecordsUpdateDto>().ReverseMap();

            //提成表
            config.CreateMap<CommissionEntity, CommissionDto>().ReverseMap();
            config.CreateMap<CommissionEntity, CommissionAddDto>().ReverseMap();
            config.CreateMap<CommissionEntity, CommissionUpdateDto>().ReverseMap();
            config.CreateMap<CommissionDto, CommissionUpdateDto>().ReverseMap();

            //新装批量挂账记录表
            config.CreateMap<InstallBatchAccountEntity, InstallBatchAccountDto>().ReverseMap();
            config.CreateMap<InstallBatchAccountEntity, InstallBatchAccountAddDto>().ReverseMap();
            config.CreateMap<InstallBatchAccountEntity, InstallBatchAccountUpdateDto>().ReverseMap();
            config.CreateMap<InstallBatchAccountDto, InstallBatchAccountUpdateDto>().ReverseMap();


            //新装批量回款记录表
            config.CreateMap<InstallBatchPaymentEntity, InstallBatchPaymentDto>().ReverseMap();
            config.CreateMap<InstallBatchPaymentEntity, InstallBatchPaymentAddDto>().ReverseMap();
            config.CreateMap<InstallBatchPaymentEntity, InstallBatchPaymentUpdateDto>().ReverseMap();
            config.CreateMap<InstallBatchPaymentDto, InstallBatchPaymentUpdateDto>().ReverseMap();


            //服务费批量收款记录表
            config.CreateMap<ServiceFeeBatchPaymentEntity, ServiceFeeBatchPaymentDto>().ReverseMap();
            config.CreateMap<ServiceFeeBatchPaymentEntity, ServiceFeeBatchPaymentAddDto>().ReverseMap();
            config.CreateMap<ServiceFeeBatchPaymentEntity, ServiceFeeBatchPaymentUpdateDto>().ReverseMap();
            config.CreateMap<ServiceFeeBatchPaymentDto, ServiceFeeBatchPaymentUpdateDto>().ReverseMap();

            //入账查询
            config.CreateMap<InstallPaymentEntity, SelectEntryDto>().ReverseMap();
            config.CreateMap<CollectionEntity, InstallPaymentAddDto>().ReverseMap();

            //财务导出记录
            config.CreateMap<FinanceExportRecordEntity, FinanceExportRecordDto>().ReverseMap();
            config.CreateMap<FinanceExportRecordEntity, FinanceExportRecordAddDto>().ReverseMap();
            config.CreateMap<FinanceExportRecordEntity, FinanceExportRecordUpdateDto>().ReverseMap();
            config.CreateMap<FinanceExportRecordDto, FinanceExportRecordUpdateDto>().ReverseMap();

            //实体字段表
            config.CreateMap<ClassFieldEntity, ClassFieldDto>().ReverseMap();
            config.CreateMap<ClassFieldEntity, ClassFieldAddDto>().ReverseMap();
            config.CreateMap<ClassFieldEntity, ClassFieldUpdateDto>().ReverseMap();
            config.CreateMap<ClassFieldDto, ClassFieldUpdateDto>().ReverseMap();

            //用户实体字段表
            config.CreateMap<UserClassFieldEntity, UserClassFieldDto>().ReverseMap();
            config.CreateMap<UserClassFieldEntity, UserClassFieldAddDto>().ReverseMap();
            config.CreateMap<UserClassFieldEntity, UserClassFieldUpdateDto>().ReverseMap();
            config.CreateMap<UserClassFieldDto, UserClassFieldUpdateDto>().ReverseMap();

            //提成模式表
            config.CreateMap<CommissionModelEntity, CommissionModelDto>().ReverseMap();
            config.CreateMap<CommissionModelEntity, CommissionModelAddDto>().ReverseMap();
            config.CreateMap<CommissionModelEntity, CommissionModelUpdateDto>().ReverseMap();
            config.CreateMap<CommissionModelDto, CommissionModelUpdateDto>().ReverseMap();

            //批量市场费表
            config.CreateMap<BatchMarketFeeEntity, BatchMarketFeeDto>().ReverseMap();
            config.CreateMap<BatchMarketFeeEntity, BatchMarketFeeAddDto>().ReverseMap();
            config.CreateMap<BatchMarketFeeEntity, BatchMarketFeeUpdateDto>().ReverseMap();
            config.CreateMap<BatchMarketFeeDto, BatchMarketFeeUpdateDto>().ReverseMap();

            //财务其他任务表
            config.CreateMap<FinanceOtherTaskEntity, FinanceOtherTaskDto>().ReverseMap();
            config.CreateMap<FinanceOtherTaskEntity, FinanceOtherTaskAddDto>().ReverseMap();
            config.CreateMap<FinanceOtherTaskEntity, FinanceOtherTaskUpdateDto>().ReverseMap();
            config.CreateMap<FinanceOtherTaskDto, FinanceOtherTaskUpdateDto>().ReverseMap();

            //其他任务常规表
            config.CreateMap<RoutineTaskEntity, RoutineTaskDto>().ReverseMap();
            config.CreateMap<RoutineTaskEntity, RoutineTaskAddDto>().ReverseMap();
            config.CreateMap<RoutineTaskEntity, RoutineTaskUpdateDto>().ReverseMap();
            config.CreateMap<RoutineTaskDto, RoutineTaskUpdateDto>().ReverseMap();

            //财务批量操作记录表
            config.CreateMap<FinanceBatchOperationRecordEntity, FinanceBatchOperationRecordAddDto>().ReverseMap();

            //客户档案
            config.CreateMap<CustomerArchivesEntity, CustomerArchivesDto>().ReverseMap();
            config.CreateMap<CustomerArchivesEntity, CustomerArchivesAddDto>().ReverseMap();
            config.CreateMap<CustomerArchivesEntity, CustomerArchivesUpdateDto>().ReverseMap();
            config.CreateMap<CustomerArchivesDto, CustomerArchivesUpdateDto>().ReverseMap();

            //客户合同
            config.CreateMap<CustomerArcovenantEntity, CustomerArcovenantDto>().ReverseMap();
            config.CreateMap<CustomerArcovenantEntity, CustomerArcovenantAddDto>().ReverseMap();

            //个人货车
            config.CreateMap<BasicInformationEntity, PrivateTruckDto>().ReverseMap();
            config.CreateMap<BasicInformationEntity, PrivateTruckFollowDto>().ReverseMap();

            //行业客户信息
            config.CreateMap<CustomerArchivesEntity, IndustryCustomerDto>().ReverseMap();
            config.CreateMap<BasicInformationEntity, IndustryCustomerEditDto>().ReverseMap();
            config.CreateMap<CustomerArchivesEntity, IndustryCustomerCarPayDto>().ReverseMap();

            ///行业客户入账
            config.CreateMap<IndustryCustomerAccountEntity, IndustryCustomerAccountDto>().ReverseMap();
            config.CreateMap<IndustryCustomerAccountEntity, IndustryCustomerCarPayDto>().ReverseMap();
            config.CreateMap<InstallBatchPaymentEntity, IndustryCustomerCarPayDto>().ReverseMap();
            config.CreateMap<ServiceFeeBatchPaymentEntity, IndustryCustomerCarPayDto>().ReverseMap();
            config.CreateMap<IndustryCustomerAccountDetailsEntity, IndustryCustomerEditDto>().ReverseMap();

            //入账记录查询
            config.CreateMap<InstallPaymentEntity, RecordEntryDto>().ReverseMap();
            config.CreateMap<InstallPaymentEntity, RecordEntryDetailedDto>().ReverseMap();
            config.CreateMap<CollectionEntity, RecordEntryDetailedDto>().ReverseMap();
            config.CreateMap<InstallPaymentDto, CollectionEntity>().ReverseMap();
            config.CreateMap<CollectionEntity, InstallPaymentUpdateDto>().ReverseMap();
            config.CreateMap<ServiceFeeRecordsAddDto, CollectionEntity>().ReverseMap();
            config.CreateMap<CollectionEntity, ServiceFeeRecordsDto>().ReverseMap();
            config.CreateMap<CollectionEntity, ServiceFeeRecordsUpdateDto>().ReverseMap();
            config.CreateMap<InstallPaymentEntity, CollectionEntity>().ReverseMap();
            config.CreateMap<ServiceFeeRecordsEntity, CollectionEntity>().ReverseMap();

            //入账记录查询行业表
            config.CreateMap<RecordEntryIndustryEntity, RecordEntryIndustryDto>().ReverseMap();

            //入账记录查询基础表
            config.CreateMap<RecordEntryFoundationEntity, RecordEntryFoundationDto>().ReverseMap();

            //行业客户信息
            config.CreateMap<BasicInformationEntity, IndustryCustomerMessageIndexDto>().ReverseMap();
            config.CreateMap<IndustryCustomerMessageEntity, IndustryCustomerMessageDto>().ReverseMap();

            //钉钉角色授权
            config.CreateMap<DingTalkRolesEntity, TreeDto>()
                .ForMember(m => m.id, e => e.MapFrom(item => item.Id))
                .ForMember(m => m.name, e => e.MapFrom(item => item.Name));
            config.CreateMap<DingTalkMenusEntity, TreeDto>()
                .ForMember(m => m.id, e => e.MapFrom(item => item.Id))
                .ForMember(m => m.name, e => e.MapFrom(item => item.Name));

            //短信模板
            config.CreateMap<SmsTemplateEntity, SmsTemplateAddDto>().ReverseMap();
            config.CreateMap<SmsTemplateEntity, SmsTemplateUpdateDto>().ReverseMap();
            config.CreateMap<SmsTemplateEntity, SmsTemplateDto>().ReverseMap();
            config.CreateMap<SmsTemplateDto, SmsTemplateUpdateDto>().ReverseMap();

            //短信
            config.CreateMap<SMSDataEntity, SMSDataAddDto>().ReverseMap();
            config.CreateMap<SMSDataEntity, SMSDataUpdateDto>().ReverseMap();
            config.CreateMap<SMSDataEntity, SMSDataDto>().ReverseMap();

            //车辆资料
            config.CreateMap<CarDataLibraryAddDto, CarDataLibraryEntity>().ReverseMap();

            //退网证明
            config.CreateMap<ExitWebProveDto, ExitWebProveEntity>().ReverseMap();

            //外部用户绑定
            config.CreateMap<ExtUserBindingEntity, ExtUserBindingDto>().ReverseMap();

            //维修证明
            config.CreateMap<MaintainProveDto, MaintainProveEntity>().ReverseMap();

            //更换卫星定位装置模式证明
            config.CreateMap<ReplaceGpsDeviceModeProveDto, ReplaceGpsDeviceModeProveEntity>().ReverseMap();

            //转网任务
            config.CreateMap<TransferNetworkTaskAddDto, TransferNetworkTaskEntity>().ReverseMap();

            // 通知配置映射
            config.CreateMap<NotificationConfigEntity, NotificationConfigDto>().ReverseMap();
            config.CreateMap<NotificationConfigEntity, NotificationConfigAddDto>().ReverseMap();
            config.CreateMap<NotificationConfigEntity, NotificationConfigUpdateDto>().ReverseMap();
            config.CreateMap<NotificationConfigDto, NotificationConfigUpdateDto>().ReverseMap();
            config.CreateMap<NotificationConfigUserEntity, NotificationConfigUserDto>().ReverseMap();

            //异常池映射
            config.CreateMap<AbnormalPoolEntity, AbnormalPoolDto>().ReverseMap();
            config.CreateMap<AbnormalPoolEntity, AbnormalPoolDetailDto>().ReverseMap();
            config.CreateMap<AbnormalRemarkEntity, AbnormalRemarkDto>().ReverseMap();

            //预警规则映射
            config.CreateMap<WarningRuleEntity, WarningRuleDto>().ReverseMap();
            config.CreateMap<WarningRuleEntity, WarningRuleAddDto>().ReverseMap();
            config.CreateMap<WarningRuleEntity, WarningRuleUpdateDto>().ReverseMap();

            //任务类型角色配置映射
            config.CreateMap<TaskTypeRoleConfigEntity, TaskTypeRoleConfigDto>().ReverseMap();
            config.CreateMap<TaskTypeRoleConfigEntity, TaskTypeRoleConfigAddDto>().ReverseMap();
            config.CreateMap<TaskTypeRoleConfigEntity, TaskTypeRoleConfigUpdateDto>().ReverseMap();
            config.CreateMap<TaskTypeRoleConfigDto, TaskTypeRoleConfigUpdateDto>().ReverseMap();
        }
    }
}
