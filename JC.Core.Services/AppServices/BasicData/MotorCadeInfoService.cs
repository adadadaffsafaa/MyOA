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
    /// 车队资料
    /// </summary>
    public class MotorCadeInfoService : IMotorCadeInfoService
    {
        private readonly MySQLContext _context;
        private readonly IMapper _mapper;

        /// <summary>
        /// ctor
        /// </summary>
        /// <param name="context"></param>
        /// <param name="mapper"></param>
        /// <param name="pathCodeService"></param>
        public MotorCadeInfoService(MySQLContext context,
            IMapper mapper)
        {
            _mapper = mapper;
            _context = context;
        }

        /// <summary>
        /// 添加
        /// </summary>
        /// <param name="dto">菜单模型</param>
        /// <returns></returns>
        public async Task<string> AddAsync(MotorCadeInfoAddDto dto)
        {
            var entity = _mapper.Map<MotorCadeInfoAddDto, MotorCadeInfoEntity>(dto);
            entity.Init();
            var dbSet = _context.MotorCadeInfo;
            dbSet.Add(entity);

            return await _context.SaveChangesAsync() > 0 ? entity.Id : string.Empty;
        }

        /// <summary>
        /// 更新菜单
        /// </summary>
        /// <param name="dto">菜单模型</param>
        /// <returns></returns>
        public async Task<string> UpdateAsync(MotorCadeInfoUpdateDto dto)
        {
            var dbSet = _context.MotorCadeInfo;

            var entity = await dbSet.FirstOrDefaultAsync(m => m.Id == dto.Id);
            entity.MotorCadeName = dto.MotorCadeName;
            entity.MotorCadeTel = dto.MotorCadeTel;
            entity.MotorCadeArea = dto.MotorCadeArea;
            entity.CarNum = dto.CarNum;
            entity.Remarks = dto.Remarks;
            if (dto.IsXJ.IsBlank() || dto.IsXJ == null || dto.IsXJ == "")
            {
                entity.Remarks += "\n" + DateTime.Now + dto.UserName + "->" + dto.OperateMethodName + "是否巡检为空旧值：" + entity.IsXJ + "新值：" + dto.IsXJ;
            }
            entity.IsXJ = dto.IsXJ;
            return await _context.SaveChangesAsync() > 0 ? entity.Id : string.Empty;
        }

        /// <summary>
        /// 根据主键查询模型
        /// </summary>
        /// <param name="id">主键</param>
        /// <returns></returns>
        public async Task<MotorCadeInfoDto> FindAsync(string id)
        {
            var dbSet = _context.MotorCadeInfo;
            var entity = await dbSet.FirstOrDefaultAsync(m => m.Id == id);
            var dto = _mapper.Map<MotorCadeInfoEntity, MotorCadeInfoDto>(entity);

            var entity_XJUser = await _context.XJUser.FirstOrDefaultAsync(m => m.Id == dto.XJUserId);
            if (entity_XJUser != null)
            {
                dto.CBLAccount = entity_XJUser.CBLAccount;
                dto.CostomerName = entity_XJUser.CostomerName;
                dto.UserType = entity_XJUser.UserType;
                dto.CostomerTypeName = entity_XJUser.CostomerTypeName;
                dto.BossTel = entity_XJUser.BossTel;
                dto.Business = entity_XJUser.Business;
                dto.ServiceStandard = entity_XJUser.ServiceStandard;
            }


            return dto;
        }

        /// <summary>
        /// 根据车百路车队ID查找车队
        /// </summary>
        /// <param name="cblId"></param>
        /// <returns></returns>
        public async Task<MotorCadeInfoDto> FindByCBLId(string cblId)
        {
            var dbSet = _context.MotorCadeInfo;
            var entity = await dbSet.FirstOrDefaultAsync(m => m.CBLId == cblId);
            var dto = _mapper.Map<MotorCadeInfoEntity, MotorCadeInfoDto>(entity);

            return dto;
        }

        /// <summary>
        /// 批量逻辑删除
        /// </summary>
        /// <param name="ids">主键ID集合</param>
        /// <returns></returns>
        public async Task<bool> DeleteAsync(IEnumerable<string> ids)
        {
            var dbSet = _context.MotorCadeInfo;
            var entities = await dbSet.Where(item => ids.Contains(item.Id)).ToListAsync();
            foreach (var CostomerTypeEntity in entities)
            {
                //  CostomerTypeEntity.IsDeleted = true;
                dbSet.Remove(CostomerTypeEntity);
            }
            return await _context.SaveChangesAsync() > 0;
        }


        /// <summary>
        /// 分页搜索
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        public async Task<PagedResult<MotorCadeInfoDto>> SearchAsync(MotorCadeInfoFilters filters)
        {
            if (filters == null)
                return new PagedResult<MotorCadeInfoDto>();

            var dbSet = _context.MotorCadeInfo;
            var query = dbSet.Where(item => !item.IsDeleted);

            if (filters.keywords.IsNotBlank())
                query = query.Where(item => item.MotorCadeName.Contains(filters.keywords));

            if (filters.XJUserId.IsNotBlank())
            {
                query = query.Where(item => item.XJUserId.Equals(filters.XJUserId));
            }

            if (filters.MotorCadeName.IsNotBlank())
            {
                query = query.Where(item => item.MotorCadeName.Contains(filters.MotorCadeName));
            }

            if (filters.CostomerName.IsNotBlank())
            {
                query = query.Where(item => item.XJUser.CostomerName.Contains(filters.CostomerName));
            }
            if (filters.sord.IsNotBlank())
            {
                if (filters.sord.Equals("asc"))
                {
                    return await query.OrderBy(x => x.MotorCadeName)
                     .Select(x => new MotorCadeInfoDto
                     {
                         Id = x.Id,
                         MotorCadeName = x.MotorCadeName,
                         MotorCadeTel = x.MotorCadeTel,
                         MotorCadeArea = x.MotorCadeArea,
                         MotorCadeAreaId = x.MotorCadeAreaId,
                         CostomerName = x.XJUser.CostomerName,
                         UserType = x.XJUser.UserType,
                         BossTel = x.XJUser.BossTel,
                         Business = x.XJUser.Business,
                         CarNum = x.CarNum,
                         Remarks = x.Remarks,
                         ServiceStandard = x.XJUser.ServiceStandard,
                         IsXJ = x.IsXJ

                     }).PagingAsync(filters.page, filters.rows);
                }
                else
                {
                    return await query.OrderByDescending(x => x.MotorCadeName)
                       .Select(x => new MotorCadeInfoDto
                       {
                           Id = x.Id,
                           MotorCadeName = x.MotorCadeName,
                           MotorCadeTel = x.MotorCadeTel,
                           MotorCadeArea = x.MotorCadeArea,
                           MotorCadeAreaId = x.MotorCadeAreaId,
                           CostomerName = x.XJUser.CostomerName,
                           UserType = x.XJUser.UserType,
                           BossTel = x.XJUser.BossTel,
                           Business = x.XJUser.Business,
                           CarNum = x.CarNum,
                           Remarks = x.Remarks,
                           ServiceStandard = x.XJUser.ServiceStandard,
                           IsXJ = x.IsXJ

                       }).PagingAsync(filters.page, filters.rows);
                }
            }
            else
            {
                return await query.OrderByDescending(x => x.MotorCadeName)
                    .Select(x => new MotorCadeInfoDto
                    {
                        Id = x.Id,
                        MotorCadeName = x.MotorCadeName,
                        MotorCadeTel = x.MotorCadeTel,
                        MotorCadeArea = x.MotorCadeArea,
                        MotorCadeAreaId = x.MotorCadeAreaId,
                        CostomerName = x.XJUser.CostomerName,
                        UserType = x.XJUser.UserType,
                        BossTel = x.XJUser.BossTel,
                        Business = x.XJUser.Business,
                        CarNum = x.CarNum,
                        Remarks = x.Remarks,
                        ServiceStandard = x.XJUser.ServiceStandard,
                        IsXJ = x.IsXJ

                    }).PagingAsync(filters.page, filters.rows);
            }

        }

        /// <summary>
        /// 获取用户下车队的所有区域
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<string> GetMotorCadeArea(string xjuserId)
        {
            var dbSet = _context.MotorCadeInfo;
            var query = await dbSet.Where(item => !item.IsDeleted && item.XJUserId == xjuserId).ToListAsync();
            string area = "";
            List<MotorCadeInfoEntity> motorCadeInfos = query;
            for (int i = 0; i < motorCadeInfos.Count; i++)
            {
                if (motorCadeInfos.Count() == 1)
                {
                    area = motorCadeInfos[i].MotorCadeArea;
                }
               
                else
                {
                   
                    area += motorCadeInfos[i].MotorCadeArea + ",";
                }
            }
            return area;
        }

        /// <summary>
        /// 获取用户下车队的车辆总数量
        /// </summary>
        /// <param name="xjuserId"></param>
        /// <returns></returns>
        public async Task<int> GetCarSum(string xjuserId)
        {
            var dbSet = _context.MotorCadeInfo;
            int carSum = 0;
            if (string.IsNullOrEmpty(xjuserId))
            {
                var query = await dbSet.Where(item => !item.IsDeleted).ToListAsync();
                foreach (var motorCadeInfoEntity in query)
                {
                    carSum += motorCadeInfoEntity.CarNum;
                }
            }
            else
            {
                var query = await dbSet.Where(item => !item.IsDeleted && item.XJUserId == xjuserId).ToListAsync();
                foreach (var motorCadeInfoEntity in query)
                {
                    carSum += motorCadeInfoEntity.CarNum;
                }
            }
            return carSum;
        }

        /// <summary>
        /// 获取用户下车队的油检车辆总数量
        /// </summary>
        /// <param name="xjuserId"></param>
        /// <returns></returns>
        public async Task<int> GetOilCarSum(string xjuserId)
        {
            var dbSet = _context.MotorCadeInfo;
            int carSum = 0;
            if (string.IsNullOrEmpty(xjuserId))
            {
                //错误逻辑，会有重复车辆，造成总油检车辆不准lxw于2022/4/20注释并更改
                /*var query = await dbSet.Where(item => !item.IsDeleted).ToListAsync();
                foreach (var motorCadeInfoEntity in query)
                {
                    var queery = await _context.YjCar.Where(x => !x.IsDeleted && x.IsNeedle && x.CBL_MotorcadeId == motorCadeInfoEntity.CBLId ).ToListAsync();
                    carSum = carSum + queery.Count;
                }*/
                var yjUserquery = _context.XJUser.Where(x => !x.IsDeleted && x.Typenum == 1);
                string[] Ids = yjUserquery.Select(x => x.Id).ToArray();
                var yjCarList = _context.YjCar.Where(x => !x.IsDeleted && x.IsNeedle && Ids.Contains(x.UserId)).ToList();
                carSum = carSum + yjCarList.Count;
            }
            else
            {
                var queery = await _context.YjCar.Where(x => !x.IsDeleted && x.IsNeedle && x.UserId == xjuserId).ToListAsync();
                carSum = carSum + queery.Count;
            }
            return carSum;
        }

        /// <summary>
        /// 根据巡检区域获取车辆总数
        /// </summary>
        /// <param name="xjAre"></param>
        /// <returns></returns>
        public async Task<int> GetCarSumByAre(string xjAre)
        {
            var dbSet = _context.MotorCadeInfo;
            int carSum = 0;
            if (string.IsNullOrEmpty(xjAre))
            {
                var query = await dbSet.Where(item => !item.IsDeleted).ToListAsync();
                foreach (var motorCadeInfoEntity in query)
                {
                    carSum += motorCadeInfoEntity.CarNum;
                }
            }
            else
            {
                var query = await dbSet.Where(item => !item.IsDeleted && item.MotorCadeArea == xjAre).ToListAsync();
                foreach (var motorCadeInfoEntity in query)
                {
                    carSum += motorCadeInfoEntity.CarNum;
                }
            }
            return carSum;
        }

        /// <summary>
        /// 根据巡检区域获取用户总数
        /// </summary>
        /// <param name="xjAre"></param>
        /// <returns></returns>
        public async Task<int> GetAreUserSumByAre(string xjAre)
        {
            var dbSet = _context.MotorCadeInfo;
            int userSum = 0;
            if (string.IsNullOrEmpty(xjAre))
            {
                var query = await dbSet.Where(item => item.IsDeleted == false && item.MotorCadeArea.IsNotBlank()).ToListAsync();
                query.GroupBy(x => x.XJUserId);
                userSum = query.Count;
            }
            else
            {
                var query = await dbSet.Where(item => item.IsDeleted == false && item.MotorCadeArea.IsNotBlank() && item.MotorCadeArea == xjAre).ToListAsync();
                query.GroupBy(x => x.XJUserId);
                userSum = query.Count;
            }
            return userSum;
        }

        /// <summary>
        /// 根据用户获取车队名称
        /// </summary>
        /// <param name="xjuserId"></param>
        /// <returns></returns>
        public async Task<string> GetMotorCadeInfo(string xjuserId)
        {
            var dbSet = _context.MotorCadeInfo;
            var query = await dbSet.Where(item => !item.IsDeleted && item.XJUserId == xjuserId).ToListAsync();
            string area = "";
            List<MotorCadeInfoEntity> motorCadeInfos = query;
            for (int i = 0; i < motorCadeInfos.Count; i++)
            {
                if (motorCadeInfos.Count() == 1)
                {
                    area = motorCadeInfos[i].MotorCadeName;
                }
                else
                {
                    area += motorCadeInfos[i].MotorCadeName + ",";
                }
            }
            return area;
        }

        /// <summary>
        /// 校验账号
        /// </summary>
        /// <param name="account"></param>
        /// <returns></returns>
        public async Task<bool> ExistsMotorCadeNameAsync(string motorCodeName)
        {
            var query = _context.MotorCadeInfo.Where(x => !x.IsDeleted && x.MotorCadeName == motorCodeName);
            return await query.AnyAsync();
        }

    }
}
