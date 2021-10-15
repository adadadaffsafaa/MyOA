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

namespace JC.CoreServices.AppServices
{
    /// <summary>
    /// 巡检用户
    /// </summary>
    public class XJUserService : IXJUserService
    {
        private readonly MySQLContext _context;
        private readonly IMapper _mapper;
        private readonly IMotorCadeInfoService _motorCadeInfoService;
        private readonly IDistributionAreaService _distributionAreaService;

        /// <summary>
        /// ctor
        /// </summary>
        /// <param name="context"></param>
        /// <param name="mapper"></param>
        /// <param name="pathCodeService"></param>
        public XJUserService(MySQLContext context,
            IMapper mapper, IMotorCadeInfoService motorCadeInfoService, IDistributionAreaService distributionAreaService)
        {
            _mapper = mapper;
            _context = context;
            _motorCadeInfoService = motorCadeInfoService;
            _distributionAreaService = distributionAreaService;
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
            entity.Typenum = 0;//巡检用户标识
            entity.CommunicateDays = 0;
            entity.MaintainDays = 0;
            var dbSet = _context.XJUser;
            dbSet.Add(entity);

            return await _context.SaveChangesAsync() > 0 ? entity.Id : string.Empty;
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
            entity.UserType = dto.UserType;
            entity.ServiceStandard = dto.ServiceStandard;
            entity.CBLAccount = dto.CBLAccount;
            entity.ServiceStandard = dto.ServiceStandard;
            entity.EndDate = dto.EndDate;
            entity.Remarks = dto.Remarks;
            entity.XJModel = dto.XJModel;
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
         //       motorCade.IsDeleted = true;

                //删除车辆              
                var cars = await _context.CarInfo.Where(item => item.MotorCadeInfoId.Contains(motorCade.Id)).ToListAsync();
                foreach (var car in cars)
                {
              //      car.IsDeleted = true;
                    _context.CarInfo.Remove(car);
                }
                //删除车辆
                var motorcades = await _context.XJData.Where(item => item.MotorCadeid.Contains(motorCade.Id)).ToListAsync();
                foreach (var motorcade in motorcades)
                {
                //    motorcade.IsDeleted = true;
                    _context.XJData.Remove(motorcade);
                }
               
                //删除车辆
                var carabnormal = await _context.CarAbnormal.Where(item => item.MotorCadeInfoId.Contains(motorCade.Id)).ToListAsync();
                foreach (var motorcade in carabnormal)
                {
                //    motorcade.IsDeleted = true;
                    _context.CarAbnormal.Remove(motorcade);
                }
                _context.MotorCadeInfo.Remove(motorCade);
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
            var query = _context.XJUser.Where(x => !x.IsDeleted && x.CBLAccount == account && x.Typenum == 0);
            return await query.AnyAsync();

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
            var query = dbSet.Where(item => !item.IsDeleted && item.Typenum == 0);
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
                    XJModel = item.XJModel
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
    }
}
