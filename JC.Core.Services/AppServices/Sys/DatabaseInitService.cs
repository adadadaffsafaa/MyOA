using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using JC.Core.Data;
using JC.Core.Data.Entity;
using JC.Core.Data.Entity.logging;
using JC.Core.Infrastructure.Extentions;
using JC.Core.Infrastructure.Reflection;
using JC.CoreInterfaces;
using JC.Core.Models.Enum;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Newtonsoft.Json;

namespace JC.CoreServices.AppServices
{
    /// <summary>
    /// 数据库初始化
    /// </summary>
    public class DatabaseInitService : IDatabaseInitService
    {
        private readonly MySQLContext _context;
        private readonly IAllAssemblyFinder _assemblyFinder;
        private IMemoryCache _cache;


        /// <summary>
        /// ctor
        /// </summary>
        /// <param name="context"></param>
        public DatabaseInitService(MySQLContext context, IAllAssemblyFinder AssemblyFinder, IMemoryCache cache)
        {
            _context = context;
            _assemblyFinder = AssemblyFinder;
            _cache = cache;
        }

        public DateTime Now => new DateTime(2018, 03, 03, 0, 0, 0);

        /// <summary>
        /// 初始化
        /// </summary>
        public async Task<bool> InitAsync()
        {
            try
            {
                await _context.Database.MigrateAsync();
                //await _mssqlContext.Database.MigrateAsync();
                if (await _context.SystemConfigs.AnyAsync(item => item.IsDataInited))
                    return false;

                #region 用户

                var admin = new UserEntity
                {
                    Id = Guid.NewGuid().ToString("N"),
                    LoginName = "admin",
                    RealName = "超级管理员",
                    Password = "111111".ToMd5(),
                    Email = "service@jcts.com",
                    IsSuperMan = true,
                    CreateDateTime = Now
                };
                var guest = new UserEntity
                {
                    Id = Guid.NewGuid().ToString("N"),
                    LoginName = "guest",
                    RealName = "访客",
                    Password = "111111".ToMd5(),
                    Email = "service@jcts.com",
                    CreateDateTime = Now
                };
                //用户
                var user = new List<UserEntity>
                {
                    admin,
                    guest
                };
                #endregion

                #region 菜单

                var system = new MenuEntity
                {
                    Id = Guid.NewGuid().ToString("N"),
                    Name = "系统设置",
                    Icon = "fa fa-gear",
                    Url = "#",
                    CreateDateTime = Now,
                    Order = 1,
                    Code = "AA",
                    PathCode = "AA",
                    Type = 1
                };//1
                var menuMgr = new MenuEntity
                {
                    Id = Guid.NewGuid().ToString("N"),
                    ParentId = system.Id,
                    Name = "菜单管理",
                    Url = "/Menu/Index",
                    CreateDateTime = Now,
                    Order = 2,
                    Code = "AA",
                    PathCode = "AAAA",
                    Type = 2
                };//2
                var roleMgr = new MenuEntity
                {
                    Id = Guid.NewGuid().ToString("N"),
                    ParentId = system.Id,
                    Name = "角色管理",
                    Url = "/Role/Index",
                    CreateDateTime = Now,
                    Order = 3,
                    Code = "AB",
                    PathCode = "AAAB",
                    Type = 2
                };//3
                var userMgr = new MenuEntity
                {
                    Id = Guid.NewGuid().ToString("N"),
                    ParentId = system.Id,
                    Name = "用户管理",
                    Url = "/User/Index",
                    CreateDateTime = Now,
                    Order = 4,
                    Code = "AC",
                    PathCode = "AAAC",
                    Type = 2
                };//4
                var departmentMgr = new MenuEntity
                {
                    Id = Guid.NewGuid().ToString("N"),
                    ParentId = system.Id,
                    Name = "部门管理",
                    Url = "/Department/Index",
                    CreateDateTime = Now,
                    Order = 3,
                    Code = "AG",
                    PathCode = "AAAG",
                    Type = 2
                };
                var userRoleMgr = new MenuEntity
                {
                    Id = Guid.NewGuid().ToString("N"),
                    ParentId = userMgr.Id,
                    Name = "用户授权",
                    Url = "/User/Authen",
                    CreateDateTime = Now,
                    Order = 5,
                    Code = "AD",
                    PathCode = "AAAD",
                    Type = 2
                };//5
                var giveRight = new MenuEntity
                {
                    Id = Guid.NewGuid().ToString("N"),
                    ParentId = userRoleMgr.Id,
                    Name = "授权",
                    Url = "/User/GiveRight",
                    CreateDateTime = Now,
                    Order = 1,
                    Code = "AA",
                    PathCode = "AAADAA",
                    Type = 3
                };
                var cancelRight = new MenuEntity
                {
                    Id = Guid.NewGuid().ToString("N"),
                    ParentId = userRoleMgr.Id,
                    Name = "取消授权",
                    Url = "/User/CancelRight",
                    CreateDateTime = Now,
                    Order = 2,
                    Code = "AB",
                    PathCode = "AAADAB",
                    Type = 3
                };
                var roleMenuMgr = new MenuEntity
                {
                    Id = Guid.NewGuid().ToString("N"),
                    ParentId = system.Id,
                    Name = "角色授权",
                    Url = "/Role/Authen",
                    CreateDateTime = Now,
                    Order = 6,
                    Code = "AE",
                    PathCode = "AAAE",
                    Type = 2
                };//6
                var sysConfig = new MenuEntity
                {
                    Id = Guid.NewGuid().ToString("N"),
                    ParentId = system.Id,
                    Name = "系统配置",
                    Url = "/System/Index",
                    CreateDateTime = Now,
                    Order = 7,
                    Code = "AF",
                    PathCode = "AAAF",
                    Type = 2
                };//7
                var typeConfig = new MenuEntity
                {
                    Id = Guid.NewGuid().ToString("N"),
                    ParentId = system.Id,
                    Name = "数据字典",
                    Url = "/TypeGroup/Index",
                    CreateDateTime = Now,
                    Order = 8,
                    Code = "AG",
                    PathCode = "AAAG",
                    Type = 2
                };
                var areaConfig = new MenuEntity
                {
                    Id = Guid.NewGuid().ToString("N"),
                    ParentId = system.Id,
                    Name = "省市区管理",
                    Url = "/Area/Index",
                    CreateDateTime = Now,
                    Order = 5,
                    Code = "AH",
                    PathCode = "AAAH",
                    Type = 2
                };
                var sysConfigReloadPathCode = new MenuEntity
                {
                    Id = Guid.NewGuid().ToString("N"),
                    ParentId = sysConfig.Id,
                    Name = "重置路径码",
                    Url = "/System/ReloadPathCode",
                    CreateDateTime = Now,
                    Order = 8,
                    Code = "AAAF",
                    PathCode = "AAAFAA",
                    Type = 3
                };//8
                var log = new MenuEntity
                {
                    Id = Guid.NewGuid().ToString("N"),
                    Name = "日志查看",
                    Icon = "fa fa-bars",
                    Url = "#",
                    CreateDateTime = Now,
                    Order = 2,
                    Code = "AB",
                    PathCode = "AB",
                    Type = 1
                };//9
                var logLogin = new MenuEntity
                {
                    Id = Guid.NewGuid().ToString("N"),
                    ParentId = log.Id,
                    Name = "登录日志",
                    Url = "/Log/Logins",
                    CreateDateTime = Now,
                    Order = 1,
                    Code = "AA",
                    PathCode = "ABAA",
                    Type = 2
                };//10
                var logView = new MenuEntity
                {
                    Id = Guid.NewGuid().ToString("N"),
                    ParentId = log.Id,
                    Name = "访问日志",
                    Url = "/Log/Visits",
                    CreateDateTime = Now,
                    Order = 2,
                    Code = "AB",
                    PathCode = "ABAB",
                    Type = 2
                };//11


                //车辆作业
                var VehicleOperation = new MenuEntity
                {
                    Id = Guid.NewGuid().ToString("N"),
                    Name = "车辆作业",
                    Icon = "fa fa-gear",
                    Url = "#",
                    CreateDateTime = Now,
                    Order = 4,
                    Code = "CA",
                    PathCode = "AA",
                    Type = 1
                };
                var DrierInfo = new MenuEntity
                {
                    Id = Guid.NewGuid().ToString("N"),
                    ParentId = VehicleOperation.Id,
                    Name = "驾驶员资料",
                    Url = "/Driver/Index",
                    CreateDateTime = Now,
                    Order = 2,
                    Code = "CB",
                    PathCode = "AAAA",
                    Type = 2
                };//2
                var EscortInfo = new MenuEntity
                {
                    Id = Guid.NewGuid().ToString("N"),
                    ParentId = VehicleOperation.Id,
                    Name = "押运员资料",
                    Url = "/Escort/Index",
                    CreateDateTime = Now,
                    Order = 3,
                    Code = "CC",
                    PathCode = "AAAA",
                    Type = 2
                };//3
                var CarInfo = new MenuEntity
                {
                    Id = Guid.NewGuid().ToString("N"),
                    ParentId = VehicleOperation.Id,
                    Name = "车辆资料",
                    Url = "/CarInfo/Index",
                    CreateDateTime = Now,
                    Order = 4,
                    Code = "CD",
                    PathCode = "AAAA",
                    Type = 2
                };//4
                var Insurance = new MenuEntity
                {
                    Id = Guid.NewGuid().ToString("N"),
                    ParentId = VehicleOperation.Id,
                    Name = "车辆保险",
                    Url = "/Insurance/Index",
                    CreateDateTime = Now,
                    Order = 5,
                    Code = "CE",
                    PathCode = "AAAA",
                    Type = 2
                };//5
                var CarAnnualReview = new MenuEntity
                {
                    Id = Guid.NewGuid().ToString("N"),
                    ParentId = VehicleOperation.Id,
                    Name = "车辆年审",
                    Url = "/CarAnnualReview/Index",
                    CreateDateTime = Now,
                    Order = 6,
                    Code = "CF",
                    PathCode = "AAAA",
                    Type = 2
                };//6


                //菜单
                var menus = new List<MenuEntity>
                {
                    system,
                    menuMgr,
                    roleMgr,
                    userMgr,
                    departmentMgr,
                    userRoleMgr,
                    giveRight,
                    cancelRight,
                    roleMenuMgr,
                    sysConfig,
                    typeConfig,
                    areaConfig,
                    sysConfigReloadPathCode,
                    log,
                    logLogin,
                    logView,

                    VehicleOperation,
                    DrierInfo,
                    EscortInfo,
                    CarInfo,
                    Insurance,
                    CarAnnualReview
                };
                var menuBtns = GetMenuButtons(menuMgr.Id, "Menu", "菜单", "AAAA", 12);
                var rolwBtns = GetMenuButtons(roleMgr.Id, "Role", "角色", "AAAB", 15);
                var userBtns = GetMenuButtons(userMgr.Id, "User", "用户", "AAAC", 18);
                var departmentBtns = GetMenuButtons(departmentMgr.Id, "Department", "部门", "AAAG", 19);
                var areaBtns = GetMenuButtons(areaConfig.Id, "Area", "部门", "AAAH", 20);

                menus.AddRange(menuBtns);
                menus.AddRange(rolwBtns);
                menus.AddRange(userBtns);
                menus.AddRange(departmentBtns);
                menus.AddRange(areaBtns);
                menus.Add(new MenuEntity
                {
                    Id = Guid.NewGuid().ToString("N"),
                    ParentId = roleMenuMgr.Id,
                    Order = 6,
                    Name = "授权",
                    Type = (byte)MenuType.Action,
                    Url = "/Role/SetRoleMenus",
                    CreateDateTime = Now,
                    Code = "AA",
                    PathCode = "AAACAA"
                });
                menus.Add(new MenuEntity
                {
                    Id = Guid.NewGuid().ToString("N"),
                    ParentId = roleMenuMgr.Id,
                    Order = 6,
                    Name = "清空权限",
                    Type = (byte)MenuType.Action,
                    Url = "/Role/ClearRoleMenus",
                    CreateDateTime = Now,
                    Code = "AB",
                    PathCode = "AAACAB"
                });
                //示例页面
                var page = new MenuEntity
                {
                    Id = Guid.NewGuid().ToString("N"),
                    Name = "示例页面",
                    Icon = "fa fa-file-o",
                    Url = "#",
                    CreateDateTime = Now,
                    Order = 3,
                    Code = "AC",
                    PathCode = "AC",
                    Type = 1
                };
                var pageButton = new MenuEntity
                {
                    Id = Guid.NewGuid().ToString("N"),
                    ParentId = page.Id,
                    Name = "按钮",
                    Url = "/Pages/Buttons",
                    CreateDateTime = Now,
                    Order = 0,
                    Code = "AA",
                    PathCode = "ACAA",
                    Type = 2
                };
                var pageForm = new MenuEntity
                {
                    Id = Guid.NewGuid().ToString("N"),
                    ParentId = page.Id,
                    Name = "表单",
                    Url = "/Pages/Form",
                    CreateDateTime = Now,
                    Order = 1,
                    Code = "AB",
                    PathCode = "ACAB",
                    Type = 2
                };
                var pageFormAdvance = new MenuEntity
                {
                    Id = Guid.NewGuid().ToString("N"),
                    ParentId = page.Id,
                    Name = "高级表单",
                    Url = "/Pages/FormAdvance",
                    CreateDateTime = Now,
                    Order = 2,
                    Code = "AC",
                    PathCode = "ACAC",
                    Type = 2
                };
                var pageTable = new MenuEntity
                {
                    Id = Guid.NewGuid().ToString("N"),
                    ParentId = page.Id,
                    Name = "表格",
                    Url = "/Pages/Tables",
                    CreateDateTime = Now,
                    Order = 3,
                    Code = "AD",
                    PathCode = "ACAD",
                    Type = 2
                };
                var pageTabs = new MenuEntity
                {
                    Id = Guid.NewGuid().ToString("N"),
                    ParentId = page.Id,
                    Name = "选项卡",
                    Url = "/Pages/Tabs",
                    CreateDateTime = Now,
                    Order = 4,
                    Code = "AE",
                    PathCode = "ACAE",
                    Type = 2
                };
                var pageFonts = new MenuEntity
                {
                    Id = Guid.NewGuid().ToString("N"),
                    ParentId = page.Id,
                    Name = "字体",
                    Url = "/Pages/FontAwesome",
                    CreateDateTime = Now,
                    Order = 5,
                    Code = "AF",
                    PathCode = "ACAF",
                    Type = 2
                };

                menus.Add(page);
                menus.Add(pageButton);
                menus.Add(pageForm);
                menus.Add(pageFormAdvance);
                menus.Add(pageTable);
                menus.Add(pageTabs);
                menus.Add(pageFonts);

                #endregion

                #region 角色

                var superAdminRole = new RoleEntity
                {
                    Id = Guid.NewGuid().ToString("N"),
                    Name = "超级管理员",
                    Description = "超级管理员"
                };
                var guestRole = new RoleEntity
                {
                    Id = Guid.NewGuid().ToString("N"),
                    Name = "guest",
                    Description = "游客"
                };
                var roles = new List<RoleEntity>
            {
                superAdminRole,
                guestRole
            };

                #endregion

                #region 用户角色关系

                var userRoles = new List<UserRoleEntity>
                {
                    new UserRoleEntity
                    {
                        Id = Guid.NewGuid().ToString("N"),
                        UserId = admin.Id,
                        RoleId = superAdminRole.Id,
                        CreateDateTime = Now
                    },
                    new UserRoleEntity
                    {
                        Id = Guid.NewGuid().ToString("N"),
                        UserId = guest.Id,
                        RoleId = guestRole.Id,
                        CreateDateTime = Now
                    }
                };

                #endregion

                #region 角色菜单权限关系

                var roleMenus = new List<RoleMenuEntity>();
                //管理员授权(管理员有所有权限)
                menus.ForEach(m =>
                {
                    roleMenus.Add(new RoleMenuEntity
                    {
                        Id = Guid.NewGuid().ToString("N"),
                        RoleId = superAdminRole.Id,
                        MenuId = m.Id,
                        CreateDateTime = Now
                    });
                });
                //guest授权(guest只有查看权限，没有按钮操作权限)
                menus.Where(item => item.Type != (byte)MenuType.Action).ForEach(m =>
                {
                    roleMenus.Add(new RoleMenuEntity
                    {
                        Id = Guid.NewGuid().ToString("N"),
                        RoleId = guestRole.Id,
                        MenuId = m.Id,
                        CreateDateTime = Now
                    });
                });

                #endregion

                #region 系统配置

                var systemConfig = new SystemConfigEntity
                {
                    Id = Guid.NewGuid().ToString("N"),
                    SystemName = "Jcts Core",
                    IsDataInited = true,
                    DataInitedDate = Now,
                    CreateDateTime = Now,
                    IsDeleted = false
                };

                #endregion

                _context.Menus.AddRange(menus.OrderBy(m => m.Order).ToArray());
                _context.Roles.AddRange(roles);
                _context.Users.AddRange(user);
                _context.UserRoles.AddRange(userRoles);
                _context.RoleMenus.AddRange(roleMenus);
                _context.SystemConfigs.Add(systemConfig);
                return await _context.SaveChangesAsync() > 0;
            }
            catch
            {
                //todo log
            }
            return false;
        }

        /// <summary>
        /// 初始化路径码
        /// </summary>
        public async Task<bool> InitPathCodeAsync()
        {
            //生成路径码
            var codes = new List<string>(26);
            for (var i = 65; i <= 90; i++)
            {
                codes.Add(((char)i).ToString());
            }
            //求组合
            var list = (from a in codes
                        from b in codes
                        select new PathCodeEntity
                        {
                            Code = a + b,
                            Len = 2
                        }).OrderBy(item => item.Code).ToList();
            list.ForEach(x => x.Init());
            await _context.Database.ExecuteSqlRawAsync("DELETE FROM PathCodes");
            _context.PathCodes.AddRange(list);

            return await _context.SaveChangesAsync() > 0;
        }

        /// <summary>
        /// 初始化省市区数据
        /// </summary>
        /// <returns></returns>
        public async Task<bool> InitAreas()
        {
            //删除以前的数据
            var olds = await _context.Areas.ToListAsync();
            _context.Areas.RemoveRange(olds);
            var filePath = string.Format("{0}areas-json.json", AppDomain.CurrentDomain.BaseDirectory);
            if (File.Exists(filePath))
            {
                var areas = JsonConvert.DeserializeObject<IList<AreaEntity>>(File.ReadAllText(filePath));
                if (areas.AnyOne())
                {
                    areas.ForEach(x => x.CreateDateTime = DateTime.Now);
                }
                _context.Areas.AddRange(areas);
                await _context.SaveChangesAsync();
                return true;
            }
            return false;
        }

        /// <summary>
        /// 初始化日志功能
        /// </summary>
        /// <returns></returns>
        public async Task<bool> InitLogging()
        {
            try
            {
                //获取并添加实体信息
                Assembly[] assemblies = _assemblyFinder.FindAll();
                Console.WriteLine("数据集实体===========" + assemblies.Length);
                Type[] entityTypes = assemblies.SelectMany(assembly =>
                        assembly.GetTypes().Where(type => type.IsSubclassOf(typeof(BaseEntity))))
                        .Distinct().ToArray();
                Console.WriteLine("数据实体===========" + entityTypes.Length);
                Type[] functionTypes = assemblies.SelectMany(assembly =>
                          assembly.GetTypes().Where(type => type.IsSubclassOf(typeof(Controller))))
                        .Distinct().ToArray();
                Console.WriteLine("数据实体===========" + functionTypes.Length);
                List<EntityInfoEntity> entityInfos = new List<EntityInfoEntity>();
                List<FunctionEntity> functionEntities = new List<FunctionEntity>();
                //获取实体以前的数据
                var olds = await _context.EntityInfo.ToListAsync();
                if (olds.Count > 0)
                {
                    //在此进行现有实体与查出来的实体比较是否有新增的
                }
                else
                {
                    foreach (Type type in entityTypes.OrderBy(m => m.FullName))
                    {
                        string fullName = type.FullName;
                        string description = "";
                        DescriptionAttribute desc = type.GetAttribute<DescriptionAttribute>(false);
                        if (null == desc)
                        {
                            description = type.FullName;
                        }
                        else
                        {
                            description = desc.Description;
                        }
                        EntityInfoEntity entityInfoEntity = new EntityInfoEntity()
                        {
                            Id = Guid.NewGuid().ToString("N"),
                            ClassName = type.FullName,
                            Name = description,
                            DataLogEnabled = true,
                            CreateDateTime = DateTime.Now
                        };
                        IDictionary<string, string> propertyDict = new Dictionary<string, string>();
                        PropertyInfo[] properties = type.GetProperties(BindingFlags.Instance | BindingFlags.Public);
                        foreach (PropertyInfo property in properties)
                        {
                            string protyName = "";
                            DescriptionAttribute proty = property.GetAttribute<DescriptionAttribute>(false);
                            if (proty != null)
                            {
                                protyName = proty.Description;
                            }
                            DisplayNameAttribute displayName = property.GetAttribute<DisplayNameAttribute>(false);
                            if (displayName != null)
                            {
                                protyName = displayName.DisplayName;
                            }
                            DisplayAttribute display = property.GetAttribute<DisplayAttribute>(false);
                            if (display != null)
                            {
                                protyName = display.Name;
                            }
                            propertyDict.Add(property.Name, protyName);
                        }
                        entityInfoEntity.PropertyNamesJson = JsonConvert.SerializeObject(propertyDict);
                        entityInfos.Add(entityInfoEntity);
                    }
                    _context.EntityInfo.AddRange(entityInfos);
                    await _context.SaveChangesAsync();
                }

                //获取功能信息
                var oldfunctions = await _context.Function.ToListAsync();
                if (oldfunctions.Count > 0)
                {
                    //现有功能与查出来的功能描述比较是否有新的，嵌套循环比对，有就更新，没有就新增
                    return true;
                }
                else
                {
                    foreach (Type type in functionTypes.OrderBy(m => m.FullName))
                    {
                        string fullName = type.FullName;
                        string description = "";
                        DescriptionAttribute desc = type.GetAttribute<DescriptionAttribute>(false);
                        if (null == desc)
                        {
                            description = type.FullName;
                        }
                        else
                        {
                            description = desc.Description;
                        }

                        MethodInfo[] methods = type.GetMethods().Where(method => method.ReturnType.Name == "ActionResult"
                        || method.ReturnType.Name == "IActionResult"
                        || (method.ReturnType.IsGenericType && method.ReturnType.GetGenericTypeDefinition() == typeof(Task<>) && typeof(ActionResult).IsAssignableFrom(method.ReturnType.GetGenericArguments()[0]))
                        || (method.ReturnType.IsGenericType && method.ReturnType.GetGenericTypeDefinition() == typeof(Task<>) && typeof(IActionResult).IsAssignableFrom(method.ReturnType.GetGenericArguments()[0]))).ToArray();
                        foreach (MethodInfo method in methods)
                        {
                            FunctionEntity functionEntity = new FunctionEntity()
                            {
                                Id = Guid.NewGuid().ToString("N"),
                                Name = description,
                                DataLogEnabled = false,
                                CreateDateTime = DateTime.Now
                            };
                            DescriptionAttribute mdesc = method.GetAttribute<DescriptionAttribute>(false);
                            if (mdesc != null)
                            {
                                functionEntity.Name = mdesc.Description;
                            }
                            else
                            {
                                //描述不存在时跳出
                                continue;
                                /*DisplayNameAttribute displayName = method.GetAttribute<DisplayNameAttribute>(false);
                                if (displayName != null)
                                {
                                    functionEntity.Name = displayName.DisplayName;
                                }
                                else
                                {
                                    DisplayAttribute display = method.GetAttribute<DisplayAttribute>(false);
                                    if (display != null)
                                    {
                                        functionEntity.Name = display.Name;
                                    }
                                }*/
                            }

                            functionEntity.Controller = type.Name.Replace("Controller", string.Empty);
                            functionEntity.Action = method.Name;
                            functionEntity.IsController = false;
                            functionEntity.IsAjax = false;
                            functionEntity.IsChild = false;
                            functionEntities.Add(functionEntity);
                        }

                    }
                    _context.Function.AddRange(functionEntities);
                    await _context.SaveChangesAsync();
                    return true;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }

            return false;
        }

        /// <summary>
        /// 初始化表字段功能
        /// </summary>
        /// <returns></returns>
        public async Task<bool> InitTableField()
        {
            try
            {
                Assembly[] assemblies = _assemblyFinder.FindAll();
                Type[] entityTypes = assemblies.SelectMany(assembly =>
                        assembly.GetTypes().Where(type => type.IsSubclassOf(typeof(BaseEntity))))
                        .Distinct().ToArray();
                List<ClassFieldEntity> classField = new List<ClassFieldEntity>();
                //List<UserClassFieldEntity> userClassField = new List<UserClassFieldEntity>();

                var olds = await _context.ClassField.ToListAsync();
                if (olds.Count > 0)
                {
                    //在此进行现有实体与查出来的实体比较是否有新增的
                    return true;
                }
                else
                {
                    foreach (Type type in entityTypes.OrderBy(m => m.FullName))
                    {
                        string className = type.Name.Replace("Entity", "");
                        string entityName = "";
                        DescriptionAttribute desc = type.GetAttribute<DescriptionAttribute>(false);
                        if (null == desc)
                            entityName = type.FullName;
                        else
                            entityName = desc.Description;

                        PropertyInfo[] properties = type.GetProperties(BindingFlags.Instance | BindingFlags.Public);
                        //var users = await _context.Users.ToListAsync();

                        foreach (PropertyInfo property in properties)
                        {
                            string protyName = "";
                            if (isAdd(property.Name))
                            {
                                DescriptionAttribute proty = property.GetAttribute<DescriptionAttribute>(false);
                                if (proty != null)
                                    protyName = proty.Description;
                                DisplayNameAttribute displayName = property.GetAttribute<DisplayNameAttribute>(false);
                                if (displayName != null)
                                    protyName = displayName.DisplayName;
                                DisplayAttribute display = property.GetAttribute<DisplayAttribute>(false);
                                if (display != null)
                                    protyName = display.Name;

                                ClassFieldEntity classFieldEntity = new ClassFieldEntity()
                                {
                                    Id = Guid.NewGuid().ToString("N"),
                                    ClassName = className,
                                    EntityName = entityName,
                                    EntityField = property.Name,
                                    EntityFieldDescribe = protyName,
                                    CreateDateTime = DateTime.Now
                                };
                                classField.Add(classFieldEntity);

                                //foreach (UserEntity userEntity in users)
                                //{
                                //    UserClassFieldEntity UserClassFieldEntity = new UserClassFieldEntity()
                                //    {
                                //        Id = Guid.NewGuid().ToString("N"),
                                //        UserId = userEntity.Id,
                                //        ClassName = className,
                                //        EntityField = property.Name,
                                //        EntityFieldDescribe = protyName,
                                //        CreateDateTime = DateTime.Now
                                //    };
                                //    userClassField.Add(UserClassFieldEntity);
                                //}
                            }
                        }
                    }
                    _context.ClassField.AddRange(classField);
                    //_context.UserClassField.AddRange(userClassField);
                    await _context.SaveChangesAsync();
                    return true;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }

            return false;
        }

        private bool isAdd(string entityField)
        {
            var lastTwoCharacter = entityField.Substring(entityField.Length - 2, 2);
            if (lastTwoCharacter == "Id" || entityField == "CreateDateTime" || entityField == "Creator" || entityField == "Updater" || entityField == "UpdateTime" || entityField == "IsDeleted")
                return false;

            return true;
        }

        public async Task<bool> InitMemoryCache()
        {
            var functionInfo = await _context.Function.Where(x => x.OperateLogEnabled || x.DataLogEnabled).ToListAsync();
            foreach (var functionentity in functionInfo)
            {
                _cache.Set(functionentity.Controller + functionentity.Action + "o", functionentity.OperateLogEnabled);
                _cache.Set(functionentity.Controller + functionentity.Action + "d", functionentity.DataLogEnabled);
                _cache.Set(functionentity.Controller + functionentity.Action + "n", functionentity.Name);
            }
            var entityInfo = await _context.EntityInfo.Where(x => x.DataLogEnabled).ToListAsync();
            foreach (var entity in entityInfo)
            {
                _cache.Set(entity.ClassName, entity.DataLogEnabled);
                _cache.Set(entity.ClassName + "-Name", entity.Name);
                _cache.Set(entity.ClassName + "-Json", entity.PropertyNamesJson);
            }
            return true;
        }

        #region Private

        /// <summary>
        /// 获取菜单的基础按钮
        /// </summary>
        /// <param name="parentId">父级ID</param>
        /// <param name="controllerName">控制器名称</param>
        /// <param name="controllerShowName">菜单显示名称</param>
        /// <param name="parentPathCode">父级路径码</param>
        /// <param name="order">排序</param>
        /// <returns></returns>
        private IEnumerable<MenuEntity> GetMenuButtons(string parentId, string controllerName, string controllerShowName, string parentPathCode, int order)
        {
            return new List<MenuEntity>
            {
                new MenuEntity
                {
                    Id = Guid.NewGuid().ToString("N"),
                    ParentId = parentId,
                    Name = string.Concat("添加",controllerShowName),
                    Url = string.Format("/{0}/Add",controllerName),
                    CreateDateTime = Now,
                    Order = order,
                    Code = "AA",
                    PathCode = parentPathCode+"AA",
                    Type = 3
                },
                new MenuEntity
                {
                    Id = Guid.NewGuid().ToString("N"),
                    ParentId = parentId,
                    Name = string.Concat("修改",controllerShowName),
                    Url = string.Format("/{0}/Edit",controllerName),
                    CreateDateTime = Now,
                    Order = order+1,
                    Code = "AB",
                    PathCode = parentPathCode+"AB",
                    Type = 3
                },
                new MenuEntity
                {
                    Id = Guid.NewGuid().ToString("N"),
                    ParentId = parentId,
                    Name = string.Concat("删除",controllerShowName),
                    Url = string.Format("/{0}/Delete",controllerName),
                    CreateDateTime = Now,
                    Order = order+2,
                    Code = "AC",
                    PathCode = parentPathCode+"AC",
                    Type = 3
                }
            };
        }

        #endregion
    }
}
