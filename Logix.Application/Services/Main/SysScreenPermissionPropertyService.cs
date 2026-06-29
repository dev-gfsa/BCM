using System.Linq.Expressions;
using AutoMapper;
using Logix.Application.Common;
using Logix.Application.DTOs.Main;
using Logix.Application.Interfaces.IRepositories;
using Logix.Application.Interfaces.IServices.Main;
using Logix.Application.Wrapper;
using Logix.Domain.Main;

namespace Logix.Application.Services.Main
{
    public class SysScreenPermissionPropertyService : ISysScreenPermissionPropertyService
    {
        private readonly IMainRepositoryManager _mainRepositoryManager;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;

        public SysScreenPermissionPropertyService(IMainRepositoryManager mainRepositoryManager, ISessionHelper session, IMapper mapper)
        {
            this._mainRepositoryManager = mainRepositoryManager;
            this._mapper = mapper;
            this.session = session;
        }
        public async Task<IResult<SysScreenPermissionPropertyDto>> Add(SysScreenPermissionPropertyDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<SysScreenPermissionPropertyDto>.FailAsync($"Error in Add of: {this.GetType()}, the passed entity is NULL !!!.");

            try
            {
                var newEntity = await _mainRepositoryManager.SysScreenPermissionPropertyRepository.AddAndReturn(_mapper.Map<SysScreenPermissionProperty>(entity));

                await _mainRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                var entityMap = _mapper.Map<SysScreenPermissionPropertyDto>(newEntity);

                return await Result<SysScreenPermissionPropertyDto>.SuccessAsync(entityMap, "item added successfully");
            }
            catch (Exception exc)
            {

                return await Result<SysScreenPermissionPropertyDto>.FailAsync($"EXP in {this.GetType()}, Meesage: {exc.Message}");
            }

        }

        public Task<IResult> ChangeActive(SysScreenPermissionPropertyDto entity, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public async Task<IResult<IEnumerable<SysScreenPermissionPropertiesVw>>> FormScreenpPermissionProperty(IEnumerable<SysScreenPermissionPropertiesVw> list, CancellationToken cancellationToken = default)
        {
            if (list == null) return await Result<IEnumerable<SysScreenPermissionPropertiesVw>>.FailAsync($"Error in Add of: {this.GetType()}, the passed entity is NULL !!!.");



            try
            {
                foreach (var item in list)
                {

                    var result = await _mainRepositoryManager.SysScreenPermissionPropertyRepository.GetOne(x => x.UserId == item.UserId && x.PropertyId == item.PropertyId);

                    if (result == null)
                    {
                        var add = new SysScreenPermissionProperty()
                        {
                            PropertyId = item.PropertyId,
                            Allow = item.Allow,
                            UserId = item.UserId,
                            CreatedBy = session.UserId,
                            CreatedOn = DateTime.Now,
                            IsDeleted = false,


                        };

                        var additem = await _mainRepositoryManager.SysScreenPermissionPropertyRepository.AddAndReturn(add);
                        await _mainRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);



                    }
                    else
                    {
                        result.PropertyId = item.PropertyId;
                        result.UserId = item.UserId;
                        result.Allow = item.Allow;
                        result.ModifiedBy = session.UserId;
                        result.ModifiedOn = DateTime.Now;
                        result.IsDeleted = false;


                        _mainRepositoryManager.SysScreenPermissionPropertyRepository.Update(result);
                        await _mainRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);
                    }
                }

                return await Result<IEnumerable<SysScreenPermissionPropertiesVw>>.SuccessAsync(list, "items updated successfully");

            }
            catch (Exception exp)
            {
                return Result<IEnumerable<SysScreenPermissionPropertiesVw>>.Fail($"Exp in get all of: {this.GetType}, Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")} .");
            }
        }

        public async Task<IResult<IEnumerable<SysScreenPermissionPropertyDto>>> GetAll(Expression<Func<SysScreenPermissionPropertyDto, bool>> expression, CancellationToken cancellationToken = default)
        {
            try
            {
                var mapExpr = _mapper.Map<Expression<Func<SysScreenPermissionProperty, bool>>>(expression);
                var items = await _mainRepositoryManager.SysScreenPermissionPropertyRepository.GetAll(mapExpr);
                var itemMap = _mapper.Map<IEnumerable<SysScreenPermissionPropertyDto>>(items);

                return await Result<IEnumerable<SysScreenPermissionPropertyDto>>.SuccessAsync(itemMap);
            }
            catch (Exception exp)
            {
                return await Result<IEnumerable<SysScreenPermissionPropertyDto>>.FailAsync($"EXP in {this.GetType()} , Message: {exp.Message}");
            }
        }

        public Task<IResult<DtResult<SysScreenPermissionPropertyDto>>> GetAll(DtRequest dtRequest, Expression<Func<SysScreenPermissionPropertyDto, bool>> expression, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public async Task<IResult<IEnumerable<SysScreenPermissionPropertyDto>>> GetAll(CancellationToken cancellationToken = default)
        {
            try
            {
                var items = await _mainRepositoryManager.SysScreenPermissionPropertyRepository.GetAll();

                var itemMap = _mapper.Map<IEnumerable<SysScreenPermissionPropertyDto>>(items);
                if (items == null) return await Result<IEnumerable<SysScreenPermissionPropertyDto>>.FailAsync("No Data Found");
                return await Result<IEnumerable<SysScreenPermissionPropertyDto>>.SuccessAsync(itemMap, "records retrieved");
            }
            catch (Exception exp)
            {
                return Result<IEnumerable<SysScreenPermissionPropertyDto>>.Fail($"Exp in get all: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")} .");
            }
        }

        public Task<IResult<DtResult<SysScreenPermissionPropertyDto>>> GetAll(DtRequest dtRequest, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public async Task<IResult<IEnumerable<SysScreenPermissionPropertiesVw>>> GetAllVw()
        {
            try
            {
                var items = await _mainRepositoryManager.SysScreenPermissionPropertyRepository.GetAllVw();
                if (items == null) return await Result<IEnumerable<SysScreenPermissionPropertiesVw>>.FailAsync("No Data Found");
                return await Result<IEnumerable<SysScreenPermissionPropertiesVw>>.SuccessAsync(items, "records retrieved");
            }
            catch (Exception exp)
            {
                return Result<IEnumerable<SysScreenPermissionPropertiesVw>>.Fail($"Exp in get all of: {this.GetType}, Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")} .");
            }
        }
        public async Task<IResult<IEnumerable<SysScreenPermissionPropertiesVw>>> GetAllVw(long UserId, long ScreenId, CancellationToken cancellationToken = default)
        {
            try
            {
                var items = await _mainRepositoryManager.SysScreenPermissionPropertyRepository.GetAllVw(UserId, ScreenId);
                if (items == null) return await Result<IEnumerable<SysScreenPermissionPropertiesVw>>.FailAsync("No Data Found");
                return await Result<IEnumerable<SysScreenPermissionPropertiesVw>>.SuccessAsync(items, "records retrieved");
            }
            catch (Exception exp)
            {
                return Result<IEnumerable<SysScreenPermissionPropertiesVw>>.Fail($"Exp in get all of: {this.GetType}, Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")} .");
            }
        }



        public async Task<IResult<SysScreenPermissionPropertyDto>> GetById(int Id, CancellationToken cancellationToken = default)
        {
            try
            {
                var item = await _mainRepositoryManager.SysScreenPermissionPropertyRepository.GetById(Id);
                if (item == null) return Result<SysScreenPermissionPropertyDto>.Fail($"--- there is no Data with this id: {Id}---");
                var newEntity = _mapper.Map<SysScreenPermissionPropertyDto>(item);
                return await Result<SysScreenPermissionPropertyDto>.SuccessAsync(newEntity, "");

            }
            catch (Exception ex)
            {
                return Result<SysScreenPermissionPropertyDto>.Fail($"Exp in get data by Id: {ex.Message} --- {(ex.InnerException != null ? "InnerExp: " + ex.InnerException.Message : "no inner")} .");
            }
        }


        public async Task<IResult<SysScreenPermissionPropertyDto>> GetById(long Id, CancellationToken cancellationToken = default)
        {
            try
            {
                var item = await _mainRepositoryManager.SysScreenPermissionPropertyRepository.GetById(Id);
                if (item == null) return Result<SysScreenPermissionPropertyDto>.Fail($"--- there is no Data with this id: {Id}---");
                var newEntity = _mapper.Map<SysScreenPermissionPropertyDto>(item);
                return await Result<SysScreenPermissionPropertyDto>.SuccessAsync(newEntity, "");

            }
            catch (Exception ex)
            {
                return Result<SysScreenPermissionPropertyDto>.Fail($"Exp in get data by Id: {ex.Message} --- {(ex.InnerException != null ? "InnerExp: " + ex.InnerException.Message : "no inner")} .");
            }
        }
        public async Task<IResult<SysScreenPermissionPropertyDto>> GetByProperty(long propertyId, long facilityId)
        {
            try
            {
                var item = await _mainRepositoryManager.SysScreenPermissionPropertyRepository.GetByProperty(propertyId, facilityId);

                if (item == null) return Result<SysScreenPermissionPropertyDto>.Fail($"--- there is no Data with this id: {propertyId}---");
                var newEntity = _mapper.Map<SysScreenPermissionPropertyDto>(item);
                return await Result<SysScreenPermissionPropertyDto>.SuccessAsync(newEntity, "");
            }
            catch (Exception exp)
            {
                return await Result<SysScreenPermissionPropertyDto>.FailAsync($"EXP in {this.GetType()} , Message: {exp.Message}");
            }
        }

        public async Task<IResult<SysScreenPermissionPropertiesVw>> GetByPropertyVw(long propertyId, long userId)
        {
            try
            {
                var item = await _mainRepositoryManager.SysScreenPermissionPropertyRepository.GetByPropertyVw(propertyId, userId);

                if (item == null) return Result<SysScreenPermissionPropertiesVw>.Fail($"--- there is no Data with this id: {propertyId}---");

                return await Result<SysScreenPermissionPropertiesVw>.SuccessAsync(item, "");

            }
            catch (Exception exp)
            {
                return await Result<SysScreenPermissionPropertiesVw>.FailAsync($"EXP in {this.GetType()} , Message: {exp.Message}");
            }
        }

        public Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public Task<IResult<SysScreenPermissionPropertyDto>> Update(SysScreenPermissionPropertyDto entity, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }
    }
}
