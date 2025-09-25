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
            //��̨������� -mysql���ݿ�
            //var mySqlStorage = new MySqlStorage(Configuration.GetConnectionString("Connection_MySql_Hangfire"), new MySqlStorageOptions { });
            services.AddHangfire(x => x.UseStorage(new MySqlStorage(Configuration.GetConnectionString("Connection_MySql_Hangfire"), new MySqlStorageOptions { })));
            services.AddMemoryCache();
            //services.AddDataProtection()
                    //.PersistKeysToFileSystem(new System.IO.DirectoryInfo(@"./"))
                    //.ProtectKeysWithCertificate(GetCertificate());
            services.AddMvc();
            services.AddSession();//ʹ��Session
            services.AddSignalR();//ʹ�� SignalR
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
                    //o.DataProtectionProvider = null;//�����Ҫ�����ؾ��⣬����Ҫ�ṩһ��Key
                });

            services.AddSingleton(new Appsettings(AppContext.BaseDirectory));

            //��ConfigureServices �����ÿ���
            services.AddCors(options =>
            {
                options.AddPolicy("any", builder =>
                {
                    builder.AllowAnyOrigin() //�����κ���Դ����������
                    //builder.WithOrigins(Appsettings.app(new string[] { "Startup", "Cors", "IPs" }).Split(',')) //����http://localhost:8080����������
                    //.AllowAnyMethod()
                    .AllowAnyHeader(); //�����κ���Դ��header����
                    //.AllowCredentials();//ָ������cookie
                });
            });

            //����CodeGenerateOption
            //����������ר��
            //services.Configure<CodeGenerateOption>(options =>
            //{
            //    options.DataNamespace = "JC.Core.Data";
            //    options.ModelsNamespace = "JC.Core.Models";
            //    options.IServicesNamespace = "JC.Core.Interfaces";
            //    options.ServicesNamespace = "JC.Core.Services";
            //    options.ControllersNamespace = "JC.Core.Web";
            //    options.OutputPath = "F:\\����\\OA\\��\\����\\20210126";
            //    options.ModelsName = "RoutineTask";
            //});
            //ʹ��Sql Server���ݿ�
            //services.AddDbContext<MssqlContext>(options => options.UseSqlServer(Configuration.GetConnectionString("Connection_SqlServer")));
            //֧��sql2008��row_number��ҳ����
            //services.AddDbContext<JuCheapContext>(options => options.UseSqlServer(Configuration.GetConnectionString("Connection_SqlServer"), x => x.UseRowNumberForPaging()));

            ////ʹ��Sqlite���ݿ�
            //services.AddDbContext<JuCheapContext>(options => options.UseSqlite(Configuration.GetConnectionString("Connection_Sqlite")));

            //ʹ��MySql���ݿ�
            services.AddDbContext<MySQLContext>(options => options
            .UseMySql(
                Configuration.GetConnectionString("Connection_MySql"),
                new MySqlServerVersion(new Version(5, 7, 0))
                )
            //.EnableSensitiveDataLogging()
            .EnableDetailedErrors());

            //Ȩ����֤filter
            //services.AddMvc(cfg =>
            //{
            //    cfg.Filters.Add(new RightFilter());
            //    cfg.Filters.Add(new OperateLogFilterAttribute());
            //    cfg.Filters.Add<HttpGlobalExceptionFilter>(); //����ȫ���쳣��
            //});

            services.AddControllersWithViews(option =>
            {
                option.Filters.Add(new RightFilter());
                option.EnableEndpointRouting = false;
            }).SetCompatibilityVersion(CompatibilityVersion.Latest).AddControllersAsServices().AddNewtonsoftJson
            (
               json =>
               {
                   //ͳһ����JsonResult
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
            //����Ѳ�������쳣ʱ��
            services.AddScoped<ICarXJAbnormalTimeService, CarXJAbnormalTimeService>();

            //�˺��³��ӵ��쳣����
            services.AddScoped<ICarAbnormalService, CarAbnormalService>();

            //�������
            services.AddScoped<IadmCarService, admCarService>();

            //���ӣ��ϰ壬˾��-��ʷ��ϵ��
            services.AddScoped<IHistoryContactsService, HistoryContactsService>();

            //ά������
            services.AddScoped<IMaintainDataService, MaintainDataService>();

            //��ʷѲ������
            services.AddScoped<IXJDataSelectService, XJDataSelectService>();

            //��ʷά������
            services.AddScoped<IHistoryMaintainDataService, HistoryMaintainDataService>();

            //ά�����쳣��¼
            services.AddScoped<IAbnormalRecordService, AbnormalRecordService>();

            //������������
            services.AddScoped<IFaultDescriptionService, FaultDescriptionService>();

            services.AddSingleton<IAllAssemblyFinder, DirectoryAssemblyFinder>();
            //��ѯ����
            services.AddScoped<ICXCarService, CXCarService>();

            //�ͼ쳵��
            services.AddScoped<IYjCarService, YjCarService> ();

            //�ͼ��û�
            services.AddScoped<IYJUserService, YJUserService>();

            //�����쳣
            services.AddScoped<IOilAbnormalService, OilAbnormalService>();

            // ������¼
            services.AddScoped<IOperateDataLogService, OperateDataLogService>();

            //��װ��
            services.AddScoped<IInstallService, InstallService>();

            //app��װ��
            services.AddScoped<IAppInstallService, AppInstallService>();

            //appά����
            services.AddScoped<IAppMaintainDataService, AppMaintainDataService>();

            //app��������
            services.AddScoped<IBasicInformationApiService, BasicInformationApiService>();
            
            //��װ���������
            services.AddScoped<IpartsService, partsService>();

            //�ֿ�չʾ
            services.AddScoped<IStoreHouseService, StoreHouseService>();

            //�ֿ�Sim������
            services.AddScoped<ICKSIMInfoService, CKSIMInfoService>();

            //��װƽ̨
            services.AddScoped<IPlatformService, PlatformService>();

            //�쳣������װ��¼
            services.AddScoped<IInstallAbnormalRecordService, InstallAbnormalRecordService>();

            //��װ��ʷ
            services.AddScoped<IInstallCarService, InstallCarService>();

            //��� 
            services.AddScoped<ITGroupService, TGroupService>();

            //�û��������
            services.AddScoped<IUsersGroupRelationService, UsersGroupRelationService>();

            //�������ϱ�
            services.AddScoped<IBasicInformationService, BasicInformationService>();

            //��װ���˱�
            services.AddScoped<IInstallAccountService, InstallAccountService>();

            //��װ�ؿ��
            services.AddScoped<IInstallPaymentService, InstallPaymentService>();

            //������տ��¼��
            services.AddScoped<IServiceFeeRecordsService, ServiceFeeRecordsService>();

            //�ؿ��
            services.AddScoped<ICollectionService, CollectionService>();

            //��ɱ�
            services.AddScoped<ICommissionService, CommissionService>();

            //��װ�������˼�¼��
            services.AddScoped<IInstallBatchAccountService, InstallBatchAccountService>();

            //��װ�����ؿ��¼��
            services.AddScoped<IInstallBatchPaymentService, InstallBatchPaymentService>();

            //����������տ��¼��
            services.AddScoped<IServiceFeeBatchPaymentService, ServiceFeeBatchPaymentService>();

            //ʵ���ֶα�
            services.AddScoped<IClassFieldService, ClassFieldService>();

            //�û�ʵ���ֶα�
            services.AddScoped<IUserClassFieldService, UserClassFieldService>();

            //�������������
            services.AddScoped<IFinanceOtherTaskService, FinanceOtherTaskService>();

            //�������ģʽ��
            services.AddScoped<ICommissionModelService, CommissionModelService>();

            //��������¼���г��ѱ�
            services.AddScoped<IBatchMarketFeeService, BatchMarketFeeService>();

            //���˲�ѯ
            services.AddScoped<ISelectEntryService, SelectEntryService>();

            //���񵼳���¼
            services.AddScoped<IFinanceExportRecordService, FinanceExportRecordService>();

            //��������-��������
            services.AddScoped<IRoutineTaskService, RoutineTaskService>();

            //app��װ����
            services.AddScoped<IInstallAccountApiService, InstallAccountApiService>();

            //��������������
            services.AddScoped<IFinancialVehicleManagementService, FinancialVehicleManagementService>();

            //�ͻ�����
            services.AddScoped<ICustomerArchivesService, CustomerArchivesService>();

            //�ͻ���ͬ
            services.AddScoped<ICustomerArcovenantService, CustomerArcovenantService>();

            //���˻���
            services.AddScoped<IPrivateTruckService, PrivateTruckService>();

            //��ҵ�ͻ���Ϣ
            services.AddScoped<IIndustryCustomerService, IndustryCustomerService>();

            //��ҵ�ͻ�����
            services.AddScoped<IIndustryCustomerAccountService, IndustryCustomerAccountService>();

            //���˼�¼��ѯ
            services.AddScoped<IRecordEntryService, RecordEntryService>();

            //��ҵ�ͻ���Ϣ
            services.AddScoped<IIndustryCustomerMessageService, IndustryCustomerMessageService>();

            //��ҵ�ͻ�����
            services.AddScoped<IIndustryCustomerRecordedService, IndustryCustomerRecordedService>();

            //��ҵ�ͻ��������
            services.AddScoped<IIndustryCustomerRecordedAuditService, IndustryCustomerRecordedAuditService>();

            //һվʽ����
            services.AddScoped<IOneStopService, OneStopService>();

            // 异常处理服务
            services.AddScoped<IExceptionHandlerService, DatabaseExceptionHandlerService>();

            //���շ���
            services.AddScoped<IInSuranceService, InSuranceService>();

            //���˻������ݷ���
            services.AddScoped<IPrivateTruckDataAnalysisService, PrivateTruckDataAnalysisService>();

            //�������
            services.AddScoped<ITechnicalServiceCommissionService, TechnicalServiceCommissionService>();

            //�����˵�
            services.AddScoped<IDingTalkMenusService, DingTalkMenusService>();

            //������ɫ
            services.AddScoped<IDingTalkRoleService, DingTalkRolesService>();

            //������ɫ��Ȩ
            services.AddScoped<IDingTalkRolesMenusService, DingTalkRolesMenusService>();

            //��������
            services.AddScoped<IExitWebTaskService, ExitWebTaskService>();

            //����������½��
            services.AddScoped<IExitWebTaskUpdateMoneyHandleService, ExitWebTaskUpdateMoneyHandleService>();

            //����֤���豸��Ϣ
            services.AddScoped<INetworkAccessProveEquipmentMessageService, NetworkAccessProveEquipmentMessageService>();

            //����֤��
            services.AddScoped<INetworkAccessProveService, NetworkAccessProveService>();

            //����֤������
            services.AddScoped<INetworkAccessProveHandleService, NetworkAccessProveHandleServiece>();

            //��ѯ����֤��
            services.AddScoped<ISelectNetworkAccessProveService, SelectNetworkAccessProveService>();

            //��ʱ�洢���ݷ�������
            services.AddScoped<IDataAnalyseService, DataAnalyseService>();

            //�û������¼
            services.AddScoped<IUserChangeContentService, UserChangeContentService>();

            //GPS����֤��
            services.AddScoped<IGpsRenewalProveService, GpsRenewalProveService>();

            //����ģ��
            services.AddScoped<ISmsTemplateService, SmsTemplateService>();

            //����ģ��
            services.AddScoped<ICustomerarCarNumTelephoneService, CustomerarCarNumTelephoneService>();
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

            //ϵͳ������
            services.AddScoped<ISysService, SysService>();

            //����������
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

            //����������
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
            provider.Mappings.Add(".hbs","text/xml");
            app.UseStaticFiles(new StaticFileOptions()
            {
                ContentTypeProvider=provider
            });
            app.UseAuthentication();


            //��Configure��ʹ�û�������Controller�����ã������ַ���������
            app.UseCors("any");

            


            //���������������ʹ�������Ǳ���
            app.UseHangfireServer();
            app.UseHangfireDashboard("/jobs", new DashboardOptions
            {
                Authorization = new[] { new MyAuthorizationFilter() }
            });
            //������������
            //RecurringJob.AddOrUpdate<IMessageService>(a => a.SendMessage("Hello"), Cron.Minutely);
            //RecurringJob.AddOrUpdate<IReceiptService>(a => a.CheckReceipt(), "0 5/1 * * * ? ");
            //RecurringJob.AddOrUpdate<IXJDataService>(a => a.UpdateAsync_XJData(), Cron.Hourly);//, "0 0 1 * * ?", TimeZoneInfo.Local
            RecurringJob.AddOrUpdate<IXJDataService>(a => a.UpdateAsync_XJData(), "0 0 0 * * ?", TimeZoneInfo.Local);//ÿ���0��ִ�и�������Ѳ�����ݼ����ӣ�����
            RecurringJob.AddOrUpdate<IRecordEntryService>(a => a.InitRecordEntryIndustryData(), "0 0 1,10,11,13,16,17,20 * * ?", TimeZoneInfo.Local); //ÿ���1��10��11��13��16��17��20�㶼ִ��һ��
            RecurringJob.AddOrUpdate<IRecordEntryService>(a => a.InitRecordEntryFoundationData(), "0 10 1,10,11,13,16,17,20 * * ?", TimeZoneInfo.Local); //ÿ���1��10��11��13��16��17��20����10�ֶ�ִ��һ��
            RecurringJob.AddOrUpdate<IDataAnalyseService>(a => a.TimingStorageQuantifyDataAnalyseAsync(), "0 50 1 * * ?", TimeZoneInfo.Local); //ÿ���1��50��ִ��һ��(��ʱ�洢��������)
            RecurringJob.AddOrUpdate<IDataAnalyseService>(a => a.TimingStorageCustomerDataAnalyseAsync(), "0 10 2 * * ?", TimeZoneInfo.Local); //ÿ���2��10��ִ��һ��(��ʱ�洢�ͻ���������)
            RecurringJob.AddOrUpdate<IDataAnalyseService>(a => a.TimingStorageDefaultersDataAnalyseAsync(), "0 30 2 * * ?", TimeZoneInfo.Local); //ÿ���2��30��ִ��һ��(��ʱ�洢Ƿ������)
            RecurringJob.AddOrUpdate<IDataAnalyseService>(a => a.TimingStoragePaymentDataAnalyseAsync(), "0 50 2 * * ?", TimeZoneInfo.Local); //ÿ���2��50��ִ��һ��(��ʱ�洢�ؿ�����)
            RecurringJob.AddOrUpdate<ISysService>(a => a.GetTerminalsAlarmTypeCountAsync(), "0 0 1 1 * ?", TimeZoneInfo.Local); //ÿ��1��1��ִ�ж�ʱ��ȡ����,ƣ�ͼ�ʻ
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
    /// IIdentity��չ
    /// </summary>
    public static class IdentityExtention
    {
        /// <summary>
        /// ��ȡ��¼���û�ID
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
        /// ��ȡ��½�û�����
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
        /// ��ȡ��½�û���˾ID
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
        /// ��ȡ��½�û���˾����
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
