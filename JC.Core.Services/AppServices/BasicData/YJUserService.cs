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
using JC.Core.Infrastructure.Utilities;
using Microsoft.EntityFrameworkCore;
using System;
using JC.Core.Models.BasicData;
using JC.Core.Models.YjCar;

namespace JC.CoreServices.AppServices
{
    /// <summary>
    /// 巡检用户
    /// </summary>
    public class YJUserService : IYJUserService
    {
        private readonly MySQLContext _context;
        private readonly IMapper _mapper;
        private readonly IMotorCadeInfoService _motorCadeInfoService;
        private readonly IDistributionAreaService _distributionAreaService;
        //private readonly System _distributionAreaService;

        /// <summary>
        /// ctor
        /// </summary>
        /// <param name="context"></param>
        /// <param name="mapper"></param>
        /// <param name="pathCodeService"></param>
        public YJUserService(MySQLContext context,
            IMapper mapper, IMotorCadeInfoService motorCadeInfoService, IDistributionAreaService distributionAreaService)
        {
            _mapper = mapper;
            _context = context;
            _motorCadeInfoService = motorCadeInfoService;
            _distributionAreaService = distributionAreaService;
        }


        /// <summary>fAddCarAsync
        /// 添加油检车辆
        /// </summary>
        /// <param name="dto">菜单模型</param>
        /// <returns></returns>
        public async Task<string> AddCarAsync(YjCarDto dto)
        {
            var yjcarentity = await _context.YjCar.FirstOrDefaultAsync(x => !x.IsDeleted && x.SimId == dto.SimId);
            if (yjcarentity == null)
            {
                var entity = _mapper.Map<YjCarDto, YjCarEntity>(dto);
                //由于YjCarDto中的CBLMotorcadeId（车白路车队Id）与YjCarEntity的CBL_MotorcadeId（车白路车队Id）属性名称不同，导致执行上一步的时候，赋值失败，所以以下步骤补充一下
                entity.CBL_MotorcadeId = dto.CBLMotorcadeId;
                entity.Init();
                var motoquery = await _context.MotorCadeInfo.Where(x => !x.IsDeleted && x.CBLId == entity.CBL_MotorcadeId).ToListAsync();
                foreach (var motoentity in motoquery)
                {
                    var yjUserEntity = await _context.XJUser.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == motoentity.XJUserId && x.Typenum == 1);
                    if (yjUserEntity != null)
                    {
                        entity.Account = motoentity.Id;
                        entity.UserId = yjUserEntity.Id;
                    }
                }
                if (dto.IsPumpCarstring == "是")
                {
                    entity.IsPumpCar = true;
                }
                else
                {
                    entity.IsPumpCar = false;
                }
                entity.IsNeedle = dto.IsNeedle;
                //entity.IsNeedle = true;
                entity.Isfirst = true;
                entity.CBL_MotorcadeId = dto.CBLMotorcadeId;
                if (!string.IsNullOrEmpty(entity.UserId))
                {
                    _context.YjCar.Add(entity);
                    return await _context.SaveChangesAsync() > 0 ? "成功" : string.Empty;
                }
               
            }            
            return string.Empty;
        }

        /// <summary>
        /// 添加
        /// </summary>
        /// <param name="dto">菜单模型</param>
        /// <returns></returns>
        public async Task<string> AddAsync(XJUserAddDto dto)
        {
            var entity = _mapper.Map<XJUserAddDto, XJUserEntity>(dto);
            entity.Init();
            entity.Id = dto.AddId;
            entity.Typenum = 1;
            //entity.CommunicateDays = 0;
            //entity.MaintainDays = 0;
            var dbSet = _context.XJUser;
            dbSet.Add(entity);

            return await _context.SaveChangesAsync() > 0 ? entity.Id : string.Empty;
        }

        /// <summary>
        /// 添加油检车辆
        /// </summary>
        /// <param name="dto">菜单模型</param>
        /// <returns></returns>
        public async Task<bool> AddcarsAsync(YjCarDto dto,string motorCadeArea)
        {
           
                var entity = await _context.YjCar.FirstOrDefaultAsync(x => !x.IsDeleted && x.CBL_MotorcadeId == dto.CBLMotorcadeId && x.CarNum == dto.CarNum);
                if (entity == null)
                {
                    var addentity = _mapper.Map<YjCarDto, YjCarEntity>(dto);
                    addentity.CBL_MotorcadeId = dto.CBLMotorcadeId;
                    addentity.Region = motorCadeArea;
                    addentity.IsNeedle = dto.IsNeedlestring == "是" ? true : false;
                    addentity.IsPumpCar = dto.IsPumpCarstring == "是" ? true : false;
                    addentity.Isfirst = true;
                    addentity.Init();
                    _context.YjCar.Add(addentity);
                }
                else
                {
                    entity.UserId = dto.UserId;
                    entity.CBL_MotorcadeId = dto.CBLMotorcadeId;
                    entity.IsNeedle = dto.IsNeedlestring == "是" ? true : false;
                    entity.IsPumpCar = dto.IsPumpCarstring == "是" ? true : false;
                    entity.TankHigh = dto.TankHigh;
                    entity.TankLong = dto.TankLong;
                    entity.TankWide = dto.TankWide;
                    entity.DrivePhoneNum = dto.DrivePhoneNum;
                    entity.Region = motorCadeArea;
                //_context.YjCar.Remove(entity);
                //var addentity = _mapper.Map<YjCarDto, YjCarEntity>(dto);
                //addentity.CBL_MotorcadeId = dto.CBLMotorcadeId;
                //addentity.IsNeedle = dto.IsNeedlestring == "是" ? true : false;
                //addentity.IsPumpCar = dto.IsPumpCarstring == "是" ? true : false;
                //addentity.CustomerType = dto.CustomerType;
                //addentity.CustomerLevel = dto.CustomerLevel;
                //addentity.MotorcadeContacts = dto.MotorcadeContacts;
                //addentity.Region = dto.Region;
                //addentity.BoosPhoneNum = dto.BoosPhoneNum;
                //addentity.Business = dto.Business;
                //addentity.CommunicateDays = dto.CommunicateDays;
                //addentity.MaintainDays = dto.MaintainDays;
                //addentity.Remarks = dto.Remarks;
                //addentity.Init();
                //_context.YjCar.Add(addentity);
            }
           

            return await _context.SaveChangesAsync() > 0;
        }


        /// <summary>
        /// 添加油检车辆
        /// </summary>
        /// <param name="dto">菜单模型</param>
        /// <returns></returns>
        public async Task<bool> DeleteCarsAsync(List<YjCarDto> cars, string userid)
        {
            var cblmotoid = cars[0].CBLMotorcadeId;
            var query =  _context.YjCar.Where(x => !x.IsDeleted && x.CBL_MotorcadeId == cblmotoid && x.UserId == userid);
            foreach (var entity in query)
            {
                var aaa = false;
                for (int i = 0; i < cars.Count; i++)
                {
                    if (cars[i].CarNum == entity.CarNum)
                    {
                        aaa = true;
                    }

                }
                if (aaa == false) 
                {
                    var oilabnquery = _context.OilAbnormal.Where(x => !x.IsDeleted && x.HandleType == 0 && x.CarNum == entity.CarNum);
                    foreach (var oilabnentity in oilabnquery) 
                    {
                        _context.OilAbnormal.Remove(oilabnentity);
                    }
                        _context.YjCar.Remove(entity);
                }
            }
            


            return await _context.SaveChangesAsync() > 0;
        }

        /// <summary>
        /// 更新
        /// </summary>
        /// <param name="dto">菜单模型</param>
        /// <returns></returns>
        public async Task<bool> UpdateAsync(XJUserUpdateDto dto)
        {
            var dbSet = _context.XJUser;

            var entity = await dbSet.FirstOrDefaultAsync(m => m.Id == dto.Id);
            entity.CostomerTypeName = dto.CostomerTypeName;
            entity.CostomerTypeId = dto.CostomerTypeId;
            entity.Business = dto.Business;
            entity.BossTel = dto.BossTel;
            entity.ServiceStandard = dto.ServiceStandard;
            entity.CBLAccount = dto.CBLAccount;
            entity.EndDate = dto.EndDate;
            entity.Remarks = dto.Remarks;
            entity.UserType = dto.UserType;
            entity.CommunicateDays = dto.CommunicateDays;
            entity.MaintainDays = dto.MaintainDays;
            return await _context.SaveChangesAsync() > 0;
        }

        /// <summary>
        /// 根据主键查询模型
        /// </summary>
        /// <param name="id">主键</param>
        /// <returns></returns>
        public async Task<XJUserDto> FindAsync(string id)
        {
            var dbSet = _context.XJUser;
            var entity = await dbSet.FirstOrDefaultAsync(m => m.Id == id);
            var dto = _mapper.Map<XJUserEntity, XJUserDto>(entity);
            var query_MotorCadeInfo = await _context.MotorCadeInfo.Where(item => !item.IsDeleted && item.XJUserId == entity.Id).ToListAsync();
            string motorCadeName = "";
            string area = "";
            List<MotorCadeInfoEntity> motorCadeInfos = query_MotorCadeInfo;
            for (int i = 0; i < motorCadeInfos.Count; i++)
            {
                if (motorCadeInfos.Count() == 1)
                {
                    motorCadeName = motorCadeInfos[i].MotorCadeName;
                    area = motorCadeInfos[i].MotorCadeArea;
                }
                else
                {
                    motorCadeName += motorCadeInfos[i].MotorCadeName + ",";
                    area += motorCadeInfos[i].MotorCadeArea + ",";
                   
                }
            }

            dto.MotorCadeName = motorCadeName;
            dto.MotorCadeArea = area;

            return dto;
        }

        /// <summary>
        /// 根据用户账号查用户信息
        /// </summary>
        /// <param name="cblAccount"></param>
        /// <returns></returns>
        public async Task<XJUserDto> FindByCBLAccount(string cblAccount)
        {
            var dbSet = _context.XJUser;
            var entity = await dbSet.FirstOrDefaultAsync(m => m.CBLAccount == cblAccount);
            var dto = _mapper.Map<XJUserEntity, XJUserDto>(entity);

            return dto;
        }

        /// <summary>
        /// 批量逻辑删除
        /// </summary>
        /// <param name="ids">主键ID集合</param>
        /// <returns></returns>
        public async Task<bool> DeleteAsync(IEnumerable<string> ids)
        {
            var dbSet = _context.XJUser;
            var entities = await dbSet.Where(item => ids.Contains(item.Id)).ToListAsync();
            foreach (var CostomerTypeEntity in entities)
            {
           //     CostomerTypeEntity.IsDeleted = true;
                dbSet.Remove(CostomerTypeEntity);
            }
            //删除车队
            //var motors = await _context.MotorCadeInfo.Where(item => item.XJUserId.Contains(item.Id)).ToListAsync();
            var motors = await _context.MotorCadeInfo.Where(item => ids.Contains(item.XJUserId)).ToListAsync();
            foreach (var motorCade in motors)
            {
                  _context.MotorCadeInfo.Remove(motorCade);

                //删除车辆              
                var cars = await _context.YjCar.Where(item => item.CBL_MotorcadeId == motorCade.CBLId).ToListAsync();
                foreach (var car in cars)
                {
                    var oilabnquery = _context.OilAbnormal.Where(x => !x.IsDeleted && x.HandleType == 0 && x.CarNum == car.CarNum);
                    if(null != oilabnquery)
                    {
                        foreach (var oilabnentity in oilabnquery)
                        {
                            _context.OilAbnormal.Remove(oilabnentity);
                        }
                    }
                    //car.IsDeleted = true;
                    _context.YjCar.Remove(car);
                }                            
            }
            
            return await _context.SaveChangesAsync() > 0;
        }

        /// <summary>
        /// 校验账号
        /// </summary>
        /// <param name="account"></param>
        /// <returns></returns>
        public async Task<bool> ExistsAccountAsync(string account)
        {
            var query = _context.XJUser.Where(x => !x.IsDeleted && x.CBLAccount == account && x.Typenum == 1);
            return await query.AnyAsync();

        }

        /// <summary>
        /// 移除车辆
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<bool> Removecars(string id)
        {
            var query = _context.YjCar.Where(x => !x.IsDeleted && x.UserId == id);
            foreach (var car in query)
            {
                /*var oilabnquery = _context.OilAbnormal.Where(x => !x.IsDeleted && x.HandleType == 0 && x.CarNum == car.CarNum);
                foreach (var oilabnentity in oilabnquery)
                {
                    _context.OilAbnormal.Remove(oilabnentity);
                }*/
                //      car.IsDeleted = true;
                _context.YjCar.Remove(car);
            }
            return await _context.SaveChangesAsync() > 0;

        }


        /// <summary>
        /// 分页搜索
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        public async Task<PagedResult<XJUserDto>> SearchAsync(XJUserFilters filters)
        {
            if (filters == null)
                return new PagedResult<XJUserDto>();

            var dbSet = _context.XJUser;
            var query = dbSet.Where(item => !item.IsDeleted && item.Typenum == 1);
            if (filters.keywords.IsNotBlank())
                query = query.Where(item => item.CostomerName.Contains(filters.keywords));

            if (filters.CBLAccount.IsNotBlank())
            {
                query = query.Where(item => item.CBLAccount.Contains(filters.CBLAccount));
            }

            if (filters.CostomerName.IsNotBlank())
            {
                query = query.Where(item => item.CostomerName.Contains(filters.CostomerName));
            }

            if (filters.CostomerTypeName.IsNotBlank())
            {
                query = query.Where(item => item.CostomerTypeName.Contains(filters.CostomerTypeName));
            }

            if (filters.UserType.IsNotBlank())
            {
                query = query.Where(item => item.UserType.Contains(filters.UserType));
            }

            if (filters.MotorCadeName.IsNotBlank())
            {

                query = query.Where(item => item.MotorCadeInfos[0].MotorCadeName.Contains(filters.MotorCadeName));
            }


            //if (filters.XJAreaName.IsNotBlank())
            //{
            //    query = query.Where(item => item.MotorCadeInfos[0].DistributionArea.XJAreaName.Contains(filters.XJAreaName));
            //}

            return await query.OrderByDescending(item => item.CreateDateTime)
                .Select(item => new XJUserDto
                {
                    Id = item.Id,
                    UserType=item.UserType,
                    CostomerType = item.CostomerTypeName,
                    ServiceStandard = item.ServiceStandard,
                    CostomerName = item.CostomerName,
                    CBLAccount=item.CBLAccount,
                   
                    EndDate =item.EndDate,
                    CostomerTypeId=item.CostomerTypeId,
                    BossTel=item.BossTel,
                    Business=item.Business,
                    Remarks = item.Remarks,
                }).PagingAsync(filters.page, filters.rows);
        }

        /// <summary>
        /// 分页搜索
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        public async Task<PagedResult<YjCarDto>> SearchAsynccar(string cdid,XJUserFilters filters)
        {
            if (filters == null)
                return new PagedResult<YjCarDto>();

            var dbSet = _context.XJUser;
            var query = dbSet.Where(item => !item.IsDeleted && item.Typenum == 1);
            if (filters.keywords.IsNotBlank())
                query = query.Where(item => item.CostomerName.Contains(filters.keywords));

            if (filters.CBLAccount.IsNotBlank())
            {
                query = query.Where(item => item.CBLAccount.Contains(filters.CBLAccount));
            }

            if (filters.CostomerName.IsNotBlank())
            {
                query = query.Where(item => item.CostomerName.Contains(filters.CostomerName));
            }

            if (filters.CostomerTypeName.IsNotBlank())
            {
                query = query.Where(item => item.CostomerTypeName.Contains(filters.CostomerTypeName));
            }

            if (filters.UserType.IsNotBlank())
            {
                query = query.Where(item => item.UserType.Contains(filters.UserType));
            }

            if (filters.MotorCadeName.IsNotBlank())
            {

                query = query.Where(item => item.MotorCadeInfos[0].MotorCadeName.Contains(filters.MotorCadeName));
            }


            //if (filters.XJAreaName.IsNotBlank())
            //{
            //    query = query.Where(item => item.MotorCadeInfos[0].DistributionArea.XJAreaName.Contains(filters.XJAreaName));
            //}

            return await query.OrderByDescending(item => item.CreateDateTime)
                .Select(item => new YjCarDto
                {
                    Id = item.Id,
                    
                    Business = item.Business,
                    Remarks = item.Remarks,
                }).PagingAsync(filters.page, filters.rows);
        }

        /// <summary>
        /// 根据分区获取用户数量
        /// </summary>
        /// <returns></returns>
        public async Task<List<DistributionAreaEntity>> GetAreUser()
        {
            List<DistributionAreaEntity> areaEntities =await _distributionAreaService.GetAllAre();
            for(int i = 0; i < areaEntities.Count; i++)
            {
                areaEntities[i].AreUser =await _motorCadeInfoService.GetAreUserSumByAre(areaEntities[i].AreaName);
            }
            return areaEntities;
        }

        /// <summary>
        /// 根据id或车牌获取车辆资料
        /// </summary>
        /// <returns></returns>
        public async Task<string> Getcarinfo(string val)
        {
            return "";
        }
    }
}
