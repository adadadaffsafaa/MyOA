using Hangfire;
using Hangfire.MySql;
using JC.Core.Data;
using JC.Core.Infrastructure.Reflection;
using JC.Core.Infrastructure.Utilities;
using JC.CoreInterfaces;
using JC.CoreInterfaces.Logging;
using JC.CoreServices;
using JC.CoreServices.AppServices;
using JC.CoreServices.AppServices.Logging;
using JC.Core.Web.Filters;
using log4net;
using log4net.Config;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.IO;
using System.Security.Claims;
using System.Security.Principal;
using System.Threading.Tasks;
using JC.Core.Interfaces.Sys;
using JC.Core.Services.AppServices.Sys;
using JC.Core.Interfaces.XJData;
using JC.Core.Services.AppServices.XJData;
using JC.Core.Code.Code;
using JC.Core.Interfaces.YjCar;
using JC.Core.Services.AppServices.YjCar;
using JC.Core.Services.AppServices.YJData;
using JC.Core.Interfaces.YJData;
using Microsoft.AspNetCore.StaticFiles;
using JC.Core.Interfaces.Logging;
using JC.Core.Services.AppServices.Logging;
using System.Reflection;
using System.Linq;
using JC.Core.Interfaces.Install;
using JC.Core.Services.AppServices.Install;
using JC.Core.Interfaces.CKSIMInfo;
using JC.Core.Services.AppServices.CKSIMInfo;
using JC.Core.Interfaces;
using JC.Core.Services.AppServices;
using JC.Core.Interfaces.FinanceOtherTask;
using JC.Core.Interfaces.FinanceExportRecord;
using JC.Core.Services.AppServices.FinanceExportRecord;
using JC.Core.Services.AppServices.RoutineTask;
using JC.Core.Interfaces.RoutineTask;
using JC.Core.Interfaces.Finance;
using JC.Core.Services.AppServices.Finance;
using Microsoft.AspNetCore.Mvc;
using JC.Core.Interfaces.SMS;
using JC.Core.Services.AppServices.SMS;
using System.Security.Cryptography.X509Certificates;
using JC.Core.Interfaces.install;
using JC.Core.Services.AppServices.install;
using JC.Core.Interfaces.Finance.FinancialVehicleManagement;
using JC.Core.Services.AppServices.Finance.FinancialVehicleManagement;
using JC.Core.Interfaces.Customer;
using JC.Core.Services.AppServices.Customer;
using JC.Core.Interfaces.Api.DingTalk;
using JC.Core.Services.AppServices.Api.DingTalk;
using JC.Core.Interfaces.Api.Cost;
using JC.Core.Services.AppServices.Api.Cost;
using JC.Core.Interfaces.Api.FollowUp;
using JC.Core.Services.AppServices.Api.Rrcorded;
using JC.Core.Interfaces.Api.Rrcorded;
using JC.Core.Interfaces.Api.InstallManage;
using JC.Core.Services.AppServices.Api.InstallManage;
using JC.Core.Services.AppServices.OneStop;
using JC.Core.Interfaces.OneStop;
using JC.Core.Interfaces.PrivateTruckDataAnalysis;
using JC.Core.Services.AppServices.PrivateTruckDataAnalysis;
using JC.Core.Interfaces.TechnicalServiceCommission;
using JC.Core.Services.AppServices.TechnicalServiceCommission;
using JC.Core.Interfaces.DingTalkConfiguration;
using JC.Core.Services.AppServices.DingTalkConfiguration;
using JC.Core.Interfaces.ExitWebTask;
using JC.Core.Services.AppServices.ExitWebTask;
using JC.Core.Services.AppServices.Api.Harmonize;
using JC.Core.Interfaces.Api.Harmonize;
using JC.Core.Interfaces.InSurance;
using JC.Core.Services.AppServices.InSurance;
using JC.Core.Interfaces.Prove;
using JC.Core.Services.AppServices.Prove;
using JC.Core.Services.AppServices.TimingStorageTask.DataAnalyse;
using JC.Core.Interfaces.TimingStorageTask;
using JC.Core.Interfaces.Api.DingTalkDataAnalyse;
using JC.Core.Services.AppServices.Api.DingTalkDataAnalyse;
using JC.Core.Interfaces.Api.ChangeTask;
using JC.Core.Services.AppServices.Api.ChangeTask;
using JC.Core.Interfaces.Api.GpsRenewalProve;
using JC.Core.Services.AppServices.Api.GpsRenewalProve;
using JC.Core.Interfaces.Api.CustomerArchives;
using JC.Core.Services.AppServices.Api.CustomerArchives;
using JC.Core.Services.AppServices.Api.SelectCarNumMessage;
using JC.Core.Interfaces.Api.SelectCarNumMessage;
using JC.Core.Interfaces.ExceptionHandling;
using JC.Core.Services.ExceptionHandling;
using JC.Core.Interfaces.CarDataLibrary;
using JC.Core.Services.AppServices.CarDataLibrary;

namespace JC.Core.Web
{
    public class Startup
    {
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;

            var repository = LogManager.CreateRepository(Constants.Log4net.RepositoryName);
            XmlConfigurator.Configure(repository, new FileInfo("log4net.config"));
        }

        public IConfiguration Configuration { get; }

        // This method gets called by the runtime. Use this method to add services to the container.
        public void ConfigureServices(IServiceCollection services)
        {
            //后台任务管理 -mysql数据库
            //var mySqlStorage = new MySqlStorage(Configuration.GetConnectionString("Connection_MySql_Hangfire"), new MySqlStorageOptions { });
            services.AddHangfire(x => x.UseStorage(new MySqlStorage(Configuration.GetConnectionString("Connection_MySql_Hangfire"), new MySqlStorageOptions { })));
            services.AddMemoryCache();
            //services.AddDataProtection()
            //.PersistKeysToFileSystem(new System.IO.DirectoryInfo(@"./"))
            //.ProtectKeysWithCertificate(GetCertificate());
            services.AddMvc();
            services.AddSession();//使用Session
            services.AddSignalR();//使用 SignalR
            services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
                .AddCookie(o =>
                {
                    o.ExpireTimeSpan = TimeSpan.FromMinutes(43200);
                    o.LoginPath = new PathString("/Home/Login");
                    o.LogoutPath = new PathString("/Home/Logout");
                    o.Cookie = new CookieBuilder
                    {
                        HttpOnly = true,
                        Name = ".JC.CoreIdentity",
                        Path = "/"
                    };
                    //o.DataProtectionProvider = null;//如果需要做负载均衡，就需要提供一个Key
                });

            services.AddSingleton(new Appsettings(AppContext.BaseDirectory));

            //在ConfigureServices 中配置跨域
            services.AddCors(options =>
            {
                options.AddPolicy("any", builder =>
                {
                    builder.AllowAnyOrigin() //允许任何来源的主机访问
                    //builder.WithOrigins(Appsettings.app(new string[] { "Startup", "Cors", "IPs" }).Split(',')) //允许http://localhost:8080的主机访问
                    //.AllowAnyMethod()
                    .AllowAnyHeader(); //允许任何来源的header访问
                    //.AllowCredentials();//指定处理cookie
                });
            });

            //配置CodeGenerateOption
            //代码生成器专用
            //services.Configure<CodeGenerateOption>(options =>
            //{
            //    options.DataNamespace = "JC.Core.Data";
            //    options.ModelsNamespace = "JC.Core.Models";
            //    options.IServicesNamespace = "JC.Core.Interfaces";
            //    options.ServicesNamespace = "JC.Core.Services";
            //    options.ControllersNamespace = "JC.Core.Web";
            //    options.OutputPath = "F:\\开发\\OA\\新\\代码\\20210126";
            //    options.ModelsName = "RoutineTask";
            //});
            //使用Sql Server数据库
            //services.AddDbContext<MssqlContext>(options => options.UseSqlServer(Configuration.GetConnectionString("Connection_SqlServer")));
            //支持sql2008的row_number分页函数
            //services.AddDbContext<JuCheapContext>(options => options.UseSqlServer(Configuration.GetConnectionString("Connection_SqlServer"), x => x.UseRowNumberForPaging()));

            ////使用Sqlite数据库
            //services.AddDbContext<JuCheapContext>(options => options.UseSqlite(Configuration.GetConnectionString("Connection_Sqlite")));

            //使用MySql数据库
            services.AddDbContext<MySQLContext>(options => options
            .UseMySql(
                Configuration.GetConnectionString("Connection_MySql"),
                new MySqlServerVersion(new Version(5, 7, 0))
                )
            //.EnableSensitiveDataLogging()
            .EnableDetailedErrors());

            //权限验证filter
            //services.AddMvc(cfg =>
            //{
            //    cfg.Filters.Add(new RightFilter());
            //    cfg.Filters.Add(new OperateLogFilterAttribute());
            //    cfg.Filters.Add<HttpGlobalExceptionFilter>(); //加入全局异常类
            //});

            services.AddControllersWithViews(option =>
            {
                option.Filters.Add(new RightFilter());
                option.EnableEndpointRouting = false;
            }).SetCompatibilityVersion(CompatibilityVersion.Latest).AddControllersAsServices().AddNewtonsoftJson
            (
               json =>
               {
                   //统一设置JsonResult
                   json.SerializerSettings.DateFormatString = "yyyy-MM-dd HH:mm:ss";
               }
            );


            // Add application services.
            // 1.automapper
            services.AddScoped<AutoMapper.IConfigurationProvider>(_ => AutoMapperConfig.GetMapperConfiguration());
            services.AddScoped(_ => AutoMapperConfig.GetMapperConfiguration().CreateMapper());

            // 2.service
            services.AddScoped<IDatabaseInitService, DatabaseInitService>();
            services.AddScoped<ILogService, LogService>();
            services.AddScoped<IPathCodeService, PathCodeService>();
            services.AddScoped<IMenuService, MenuService>();
            services.AddScoped<IRoleService, RoleService>();
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<IDepartmentService, DepartmentService>();
            services.AddScoped<IAreaService, AreaService>();
            services.AddScoped<IDistributionAreaService, DistributionAreaService>();

            services.AddScoped<ITypeService, TypeService>();
            services.AddScoped<ITypeGroupService, TypeGroupService>();
            services.AddScoped<IEntityInfoService, EntityInfoService>();
            services.AddScoped<IFunctionService, FunctionService>();
            services.AddScoped<IOperateLogService, OperateLogService>();
            services.AddScoped<IDataLogService, DataLogService>();
            services.AddScoped<IDataLogItemService, DataLogItemService>();
            services.AddScoped<IDataLogCache, DataLogCache>();
            services.AddScoped<IDataCacheService, DataCacheService>();
            services.AddScoped<IXJUserService, XJUserService>();
            services.AddScoped<IXJDataService, XJDataService>();
            services.AddTransient<IXJTaskService, XJTaskService>();
            services.AddScoped<IXJDataSelectService, XJDataSelectService>();
            services.AddScoped<IHistoryXJNormalService, HistoryXJNormalService>();
            services.AddScoped<IMaintainDataService, MaintainDataService>();
            services.AddScoped<IMaintainSelectService, MaintainSelectService>();
            services.AddScoped<ICarInfoService, CarInfoService>();
            services.AddScoped<IMotorCadeInfoService, MotorCadeInfoService>();
            services.AddScoped<IShareMessService, ShareMessService>();
            services.AddScoped<ICostomerTypeService, CostomerTypeService>();
            services.AddScoped<ISMSDataService, SMSDataService>();
            //车辆巡检设置异常时间
            services.AddScoped<ICarXJAbnormalTimeService, CarXJAbnormalTimeService>();

            //账号下车队的异常车辆
            services.AddScoped<ICarAbnormalService, CarAbnormalService>();

            //车辆审核
            services.AddScoped<IadmCarService, admCarService>();

            //车队，老板，司机-历史联系人
            services.AddScoped<IHistoryContactsService, HistoryContactsService>();

            //维护数据
            services.AddScoped<IMaintainDataService, MaintainDataService>();

            //历史巡检数据
            services.AddScoped<IXJDataSelectService, XJDataSelectService>();

            //历史维护数据
            services.AddScoped<IHistoryMaintainDataService, HistoryMaintainDataService>();

            //维护单异常记录
            services.AddScoped<IAbnormalRecordService, AbnormalRecordService>();

            //车辆故障描述
            services.AddScoped<IFaultDescriptionService, FaultDescriptionService>();

            services.AddSingleton<IAllAssemblyFinder, DirectoryAssemblyFinder>();
            //查询车辆
            services.AddScoped<ICXCarService, CXCarService>();

            //油检车辆
            services.AddScoped<IYjCarService, YjCarService>();

            //油检用户
            services.AddScoped<IYJUserService, YJUserService>();

            //油量异常
            services.AddScoped<IOilAbnormalService, OilAbnormalService>();

            // 操作记录
            services.AddScoped<IOperateDataLogService, OperateDataLogService>();

            //新装单
            services.AddScoped<IInstallService, InstallService>();

            //app新装单
            services.AddScoped<IAppInstallService, AppInstallService>();

            //app维护单
            services.AddScoped<IAppMaintainDataService, AppMaintainDataService>();

            //app基础资料
            services.AddScoped<IBasicInformationApiService, BasicInformationApiService>();

            //新装单常规配件
            services.AddScoped<IpartsService, partsService>();

            //仓库展示
            services.AddScoped<IStoreHouseService, StoreHouseService>();

            //仓库Sim卡车辆
            services.AddScoped<ICKSIMInfoService, CKSIMInfoService>();

            //安装平台
            services.AddScoped<IPlatformService, PlatformService>();

            //异常车辆安装记录
            services.AddScoped<IInstallAbnormalRecordService, InstallAbnormalRecordService>();

            //安装历史
            services.AddScoped<IInstallCarService, InstallCarService>();

            //组表 
            services.AddScoped<ITGroupService, TGroupService>();

            //用户组关联表
            services.AddScoped<IUsersGroupRelationService, UsersGroupRelationService>();

            //基础资料表
            services.AddScoped<IBasicInformationService, BasicInformationService>();

            //新装挂账表
            services.AddScoped<IInstallAccountService, InstallAccountService>();

            //新装回款表
            services.AddScoped<IInstallPaymentService, InstallPaymentService>();

            //服务费收款记录表
            services.AddScoped<IServiceFeeRecordsService, ServiceFeeRecordsService>();

            //回款表
            services.AddScoped<ICollectionService, CollectionService>();

            //提成表
            services.AddScoped<ICommissionService, CommissionService>();

            //新装批量挂账记录表
            services.AddScoped<IInstallBatchAccountService, InstallBatchAccountService>();

            //新装批量回款记录表
            services.AddScoped<IInstallBatchPaymentService, InstallBatchPaymentService>();

            //服务费批量收款记录表
            services.AddScoped<IServiceFeeBatchPaymentService, ServiceFeeBatchPaymentService>();

            //实体字段表
            services.AddScoped<IClassFieldService, ClassFieldService>();

            //用户实体字段表
            services.AddScoped<IUserClassFieldService, UserClassFieldService>();

            //财务其他任务表
            services.AddScoped<IFinanceOtherTaskService, FinanceOtherTaskService>();

            //财务提成模式表
            services.AddScoped<ICommissionModelService, CommissionModelService>();

            //财务批量录入市场费表
            services.AddScoped<IBatchMarketFeeService, BatchMarketFeeService>();

            //入账查询
            services.AddScoped<ISelectEntryService, SelectEntryService>();

            //财务导出记录
            services.AddScoped<IFinanceExportRecordService, FinanceExportRecordService>();

            //其他任务-常规任务
            services.AddScoped<IRoutineTaskService, RoutineTaskService>();

            //app新装入账
            services.AddScoped<IInstallAccountApiService, InstallAccountApiService>();

            //财务车辆档案管理
            services.AddScoped<IFinancialVehicleManagementService, FinancialVehicleManagementService>();

            //客户档案
            services.AddScoped<ICustomerArchivesService, CustomerArchivesService>();

            //客户合同
            services.AddScoped<ICustomerArcovenantService, CustomerArcovenantService>();
           
            //个人货车
            services.AddScoped<IPrivateTruckService, PrivateTruckService>();

            //行业客户信息
            services.AddScoped<IIndustryCustomerService, IndustryCustomerService>();

            //行业客户入账
            services.AddScoped<IIndustryCustomerAccountService, IndustryCustomerAccountService>();

            //入账记录查询
            services.AddScoped<IRecordEntryService, RecordEntryService>();

            //行业客户信息
            services.AddScoped<IIndustryCustomerMessageService, IndustryCustomerMessageService>();

            //行业客户入账
            services.AddScoped<IIndustryCustomerRecordedService, IndustryCustomerRecordedService>();

            //行业客户入账审核
            services.AddScoped<IIndustryCustomerRecordedAuditService, IndustryCustomerRecordedAuditService>();

            //一站式服务
            services.AddScoped<IOneStopService, OneStopService>();
            // 异常处理服务
            services.AddScoped<IExceptionHandlerService, DatabaseExceptionHandlerService>();

            //保险服务
            services.AddScoped<IInSuranceService, InSuranceService>();

            //个人货车数据分析
            services.AddScoped<IPrivateTruckDataAnalysisService, PrivateTruckDataAnalysisService>();

            //技服提成
            services.AddScoped<ITechnicalServiceCommissionService, TechnicalServiceCommissionService>();

            //钉钉菜单
            services.AddScoped<IDingTalkMenusService, DingTalkMenusService>();

            //钉钉角色
            services.AddScoped<IDingTalkRoleService, DingTalkRolesService>();

            //钉钉角色授权
            services.AddScoped<IDingTalkRolesMenusService, DingTalkRolesMenusService>();

            //退网任务
            services.AddScoped<IExitWebTaskService, ExitWebTaskService>();

            //退网任务更新金额
            services.AddScoped<IExitWebTaskUpdateMoneyHandleService, ExitWebTaskUpdateMoneyHandleService>();

            //入网证明设备信息
            services.AddScoped<INetworkAccessProveEquipmentMessageService, NetworkAccessProveEquipmentMessageService>();

            //入网证明
            services.AddScoped<INetworkAccessProveService, NetworkAccessProveService>();

            //入网证明处理
            services.AddScoped<INetworkAccessProveHandleService, NetworkAccessProveHandleServiece>();

            //查询入网证明
            services.AddScoped<ISelectNetworkAccessProveService, SelectNetworkAccessProveService>();

            //定时存储数据分析数据
            services.AddScoped<IDataAnalyseService, DataAnalyseService>();

            //用户变更记录
            services.AddScoped<IUserChangeContentService, UserChangeContentService>();

            //GPS续费证明
            services.AddScoped<IGpsRenewalProveService, GpsRenewalProveService>();

            //短信模板
            services.AddScoped<ISmsTemplateService, SmsTemplateService>();

            //短信模板
            services.AddScoped<ICustomerarCarNumTelephoneService, CustomerarCarNumTelephoneService>();

            //逆地理转换
            services.AddScoped<IReverseGeocodingService, ReverseGeocodingService>();

            //坐标转换
            services.AddScoped<ICoordinateConvertService, CoordinateConvertService>();

            //车辆资料库
            services.AddScoped<ICarDataLibraryService, CarDataLibraryService>();

            //退网证明
            services.AddScoped<IExitWebProveService, ExitWebProveService>();

            //ElasticSearch
            services.Configure<EsConfig>(options =>
            {
                options.Urls = Configuration.GetSection("EsConfig:ConnectionStrings").GetChildren().ToList().Select(p => p.Value).ToList();

            });


            services.AddSingleton<IEsClientProvider, EsClientProvider>();
            var types = Assembly.Load("JC.Core.Services").GetTypes().Where(p => !p.IsAbstract && (p.GetInterfaces().Any(i => i == typeof(IBaseEsContext)))).ToList();
            types.ForEach(p =>
                    services.AddTransient(p)
                );

            //系统服务类
            services.AddScoped<ISysService, SysService>();

            //钉钉服务类
            services.AddScoped<IDingTalkService, DingTalkService>();

            services.AddScoped<ICostService, CostService>();

            services.AddScoped<IFollowUpService, FollowUpService>();

            services.AddScoped<IRecordedService, RecordedService>();

            services.AddScoped<IInstallManageService, InstallManageService>();

            services.AddScoped<IHarmonizeService, HarmonizeService>();

            services.AddScoped<IDingTalkDataAnalyseService, DingTalkDataAnalyseService>();

            services.AddScoped<IChangeTaskService, ChangeTaskService>();

            services.AddScoped<IDingTalkGpsRenewalProveService, DingTalkGpsRenewalProveService>();

            services.AddScoped<IDingCustomerArchivesService, DingCustomerArchivesService>();

            services.AddScoped<ISelectCarNumMessageService, SelectCarNumMessageService>();

            //代码生成器
            services.AddScoped<ICodeGenertor, CodeGenerator>();
            services.AddApplicationInsightsTelemetry();


        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IHostingEnvironment env)
        {
            //logger.LogInformation($"ThreadPool.ThreadCount: {ThreadPool.ThreadCount}");

            app.UseSession();
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }
            else
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }
            var provider = new FileExtensionContentTypeProvider();
            provider.Mappings.Add(".hbs", "text/xml");
            app.UseStaticFiles(new StaticFileOptions()
            {
                ContentTypeProvider = provider
            });
            app.UseAuthentication();


            //在Configure中使用或者是在Controller中配置，这两种方法都可以
            app.UseCors("any");




            //启用任务管理服务，使用任务仪表板
            app.UseHangfireServer();
            app.UseHangfireDashboard("/jobs", new DashboardOptions
            {
                Authorization = new[] { new MyAuthorizationFilter() }
            });
            //添加周期任务
            //RecurringJob.AddOrUpdate<IMessageService>(a => a.SendMessage("Hello"), Cron.Minutely);
            //RecurringJob.AddOrUpdate<IReceiptService>(a => a.CheckReceipt(), "0 5/1 * * * ? ");
            //RecurringJob.AddOrUpdate<IXJDataService>(a => a.UpdateAsync_XJData(), Cron.Hourly);//, "0 0 1 * * ?", TimeZoneInfo.Local
            RecurringJob.AddOrUpdate<IXJDataService>(a => a.UpdateAsync_XJData(), "0 0 0 * * ?", TimeZoneInfo.Local);//每天的0点执行更新所有巡检数据及车队，车辆
            RecurringJob.AddOrUpdate<IRecordEntryService>(a => a.InitRecordEntryIndustryData(), "0 0 1,10,11,13,16,17,20 * * ?", TimeZoneInfo.Local); //每天的1、10、11、13、16、17、20点都执行一次
            RecurringJob.AddOrUpdate<IRecordEntryService>(a => a.InitRecordEntryFoundationData(), "0 10 1,10,11,13,16,17,20 * * ?", TimeZoneInfo.Local); //每天的1、10、11、13、16、17、20点零10分都执行一次
            RecurringJob.AddOrUpdate<IDataAnalyseService>(a => a.TimingStorageQuantifyDataAnalyseAsync(), "0 50 1 * * ?", TimeZoneInfo.Local); //每天的1点50都执行一次(定时存储量化数据)
            RecurringJob.AddOrUpdate<IDataAnalyseService>(a => a.TimingStorageCustomerDataAnalyseAsync(), "0 10 2 * * ?", TimeZoneInfo.Local); //每天的2点10都执行一次(定时存储客户管理数据)
            RecurringJob.AddOrUpdate<IDataAnalyseService>(a => a.TimingStorageDefaultersDataAnalyseAsync(), "0 30 2 * * ?", TimeZoneInfo.Local); //每天的2点30都执行一次(定时存储欠款数据)
            RecurringJob.AddOrUpdate<IDataAnalyseService>(a => a.TimingStoragePaymentDataAnalyseAsync(), "0 50 2 * * ?", TimeZoneInfo.Local); //每天的2点50都执行一次(定时存储回款数据)
            RecurringJob.AddOrUpdate<ISysService>(a => a.GetTerminalsAlarmTypeCountAsync(), "0 0 1 1 * ?", TimeZoneInfo.Local); //每月1日1点执行定时获取超速,疲劳驾驶
            //RecurringJob.AddOrUpdate<IXJTaskService>(a => a.OilUpdateAsync_XJData(), "0 */30 * * * ?");
            //RecurringJob.AddOrUpdate<IXJTaskService>(a => a.OilUpdateAsync_XJDatab(), "0 */30 * * * ?");
            //RecurringJob.AddOrUpdate<IXJTaskService>(a => a.OilUpdateAsync_XJDatac(), "0 */30 * * * ?");
            //RecurringJob.AddOrUpdate<IXJTaskService>(a => a.OilUpdateAsync_XJDatad(), "0 */30 * * * ?");

            // Add external authentication middleware below. To configure them please see http://go.microsoft.com/fwlink/?LinkID=532715

            //app.UseMiddleware<VisitMiddleware>();

            app.UseMvc(routes =>
            {
                routes.MapRoute(
                    name: "areaRoute",
                    template: "{area:exists}/{controller=Home}/{action=Index}/{id?}");
                routes.MapRoute(
                    name: "default",
                    template: "{controller=Home}/{action=main}/{id?}");
            });

            //init database

            Task.Run(async () =>
            {
                using (var scope = app.ApplicationServices.CreateScope())
                {
                    var dbService = scope.ServiceProvider.GetService<IDatabaseInitService>();
                    bool x = await dbService.InitAsync().ConfigureAwait(false);
                    bool y = await dbService.InitMemoryCache().ConfigureAwait(false);
                }
            });
        }

        private X509Certificate2 GetCertificate()
        {
            var assembly = typeof(Startup).GetTypeInfo().Assembly;
            using (var stream = assembly.GetManifestResourceStream(
                assembly.GetManifestResourceNames().First(r => r.EndsWith("cnblogs.pfx"))))
            {
                if (stream == null)
                    throw new ArgumentNullException(nameof(stream));

                var bytes = new byte[stream.Length];
                stream.Read(bytes, 0, bytes.Length);
                return new X509Certificate2(bytes);
            }
        }


    }


    /// <summary>
    /// IIdentity扩展
    /// </summary>
    public static class IdentityExtention
    {
        /// <summary>
        /// 获取登录的用户ID
        /// </summary>
        /// <param name="identity">IIdentity</param>
        /// <returns></returns>
        public static string GetLoginUserId(this IIdentity identity)
        {
            var claim = (identity as ClaimsIdentity)?.FindFirst("LoginUserId");
            if (claim != null)
            {
                return claim.Value;
            }
            return string.Empty;
        }

        /// <summary>
        /// 获取登陆用户姓名
        /// </summary>
        /// <param name="identity"></param>
        /// <returns></returns>
        public static string GetLoginUserName(this IIdentity identity)
        {
            var claim = (identity as ClaimsIdentity)?.FindFirst("UserName");
            if (claim != null)
            {
                return claim.Value;
            }
            return string.Empty;
        }

        /// <summary>
        /// 获取登陆用户公司ID
        /// </summary>
        /// <param name="identity"></param>
        /// <returns></returns>
        public static string GetLoginUserOrgId(this IIdentity identity)
        {
            var claim = (identity as ClaimsIdentity)?.FindFirst("OrgId");
            if (claim != null)
            {
                return claim.Value;
            }
            return string.Empty;
        }

        /// <summary>
        /// 获取登陆用户公司名称
        /// </summary>
        /// <param name="identity"></param>
        /// <returns></returns>
        public static string GetLoginUserOrgName(this IIdentity identity)
        {
            var claim = (identity as ClaimsIdentity)?.FindFirst("OrgName");
            if (claim != null)
            {
                return claim.Value;
            }
            return string.Empty;
        }
    }


}
