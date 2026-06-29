using System.Linq.Expressions;
using AutoMapper;
using Logix.Application.DTOs.Main;
using Logix.Application.Interfaces.IRepositories;
using Logix.Application.Interfaces.IServices.Main;
using Logix.Application.Wrapper;
using Logix.Domain.Main;

namespace Logix.Application.Services.Main
{
    public class SysPropertyValueService : ISysPropertyValueService
    {
        private readonly IMainRepositoryManager _mainRepositoryManager;
        private readonly IMapper _mapper;

        public SysPropertyValueService(IMainRepositoryManager mainRepositoryManager, IMapper mapper)
        {
            this._mainRepositoryManager = mainRepositoryManager;
            this._mapper = mapper;
        }
        public async Task<IResult<SysPropertyValueDto>> Add(SysPropertyValueDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<SysPropertyValueDto>.FailAsync($"Error in Add of: {this.GetType()}, the passed entity is NULL !!!.");

            try
            {
                var newEntity = await _mainRepositoryManager.SysPropertyValueRepository.AddAndReturn(_mapper.Map<SysPropertyValue>(entity));

                await _mainRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                var entityMap = _mapper.Map<SysPropertyValueDto>(newEntity);

                return await Result<SysPropertyValueDto>.SuccessAsync(entityMap, "item added successfully");
            }
            catch (Exception exc)
            {

                return await Result<SysPropertyValueDto>.FailAsync($"EXP in {this.GetType()}, Meesage: {exc.Message}");
            }

        }

        public Task<IResult> ChangeActive(SysPropertyValueDto entity, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public async Task<IResult<IEnumerable<SysPropertyValueDto>>> GetAll(Expression<Func<SysPropertyValueDto, bool>> expression, CancellationToken cancellationToken = default)
        {
            try
            {
                var mapExpr = _mapper.Map<Expression<Func<SysPropertyValue, bool>>>(expression);
                var items = await _mainRepositoryManager.SysPropertyValueRepository.GetAll(mapExpr);
                var itemMap = _mapper.Map<IEnumerable<SysPropertyValueDto>>(items);

                return await Result<IEnumerable<SysPropertyValueDto>>.SuccessAsync(itemMap);
            }
            catch (Exception exp)
            {
                return await Result<IEnumerable<SysPropertyValueDto>>.FailAsync($"EXP in {this.GetType()} , Message: {exp.Message}");
            }
        }

        public Task<IResult<DtResult<SysPropertyValueDto>>> GetAll(DtRequest dtRequest, Expression<Func<SysPropertyValueDto, bool>> expression, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public async Task<IResult<IEnumerable<SysPropertyValueDto>>> GetAll(CancellationToken cancellationToken = default)
        {
            try
            {
                var items = await _mainRepositoryManager.SysPropertyValueRepository.GetAll();

                var itemMap = _mapper.Map<IEnumerable<SysPropertyValueDto>>(items);
                if (items == null) return await Result<IEnumerable<SysPropertyValueDto>>.FailAsync("No Data Found");
                return await Result<IEnumerable<SysPropertyValueDto>>.SuccessAsync(itemMap, "records retrieved");
            }
            catch (Exception exp)
            {
                return Result<IEnumerable<SysPropertyValueDto>>.Fail($"Exp in get all: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")} .");
            }
        }

        public Task<IResult<DtResult<SysPropertyValueDto>>> GetAll(DtRequest dtRequest, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public async Task<IResult<IEnumerable<SysPropertyValuesVw>>> GetAllVw()
        {
            try
            {
                var items = await _mainRepositoryManager.SysPropertyValueRepository.GetAllVw();
                if (items == null) return await Result<IEnumerable<SysPropertyValuesVw>>.FailAsync("No Data Found");
                return await Result<IEnumerable<SysPropertyValuesVw>>.SuccessAsync(items, "records retrieved");
            }
            catch (Exception exp)
            {
                return Result<IEnumerable<SysPropertyValuesVw>>.Fail($"Exp in get all of: {this.GetType}, Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")} .");
            }
        }

        public async Task<IResult<SysPropertyValueDto>> GetById(int Id, CancellationToken cancellationToken = default)
        {
            try
            {
                var item = await _mainRepositoryManager.SysPropertyValueRepository.GetById(Id);
                if (item == null) return Result<SysPropertyValueDto>.Fail($"--- there is no Data with this id: {Id}---");
                var newEntity = _mapper.Map<SysPropertyValueDto>(item);
                return await Result<SysPropertyValueDto>.SuccessAsync(newEntity, "");

            }
            catch (Exception ex)
            {
                return Result<SysPropertyValueDto>.Fail($"Exp in get data by Id: {ex.Message} --- {(ex.InnerException != null ? "InnerExp: " + ex.InnerException.Message : "no inner")} .");
            }
        }


        public async Task<IResult<SysPropertyValueDto>> GetById(long Id, CancellationToken cancellationToken = default)
        {
            try
            {
                var item = await _mainRepositoryManager.SysPropertyValueRepository.GetById(Id);
                if (item == null) return Result<SysPropertyValueDto>.Fail($"--- there is no Data with this id: {Id}---");
                var newEntity = _mapper.Map<SysPropertyValueDto>(item);
                return await Result<SysPropertyValueDto>.SuccessAsync(newEntity, "");

            }
            catch (Exception ex)
            {
                return Result<SysPropertyValueDto>.Fail($"Exp in get data by Id: {ex.Message} --- {(ex.InnerException != null ? "InnerExp: " + ex.InnerException.Message : "no inner")} .");
            }
        }
        public async Task<IResult<SysPropertyValueDto>> GetByProperty(long propertyId, long facilityId)
        {
            try
            {
                var item = await _mainRepositoryManager.SysPropertyValueRepository.GetByProperty(propertyId, facilityId);

                if (item == null) return Result<SysPropertyValueDto>.Fail($"--- there is no Data with this id: {propertyId}---");
                var newEntity = _mapper.Map<SysPropertyValueDto>(item);
                return await Result<SysPropertyValueDto>.SuccessAsync(newEntity, "");
                return await Result<SysPropertyValueDto>.FailAsync($"No Data Items with property No: {propertyId}");
            }
            catch (Exception exp)
            {
                return await Result<SysPropertyValueDto>.FailAsync($"EXP in {this.GetType()} , Message: {exp.Message}");
            }
        }

        public async Task<IResult<SysPropertyValuesVw>> GetByPropertyVw(long propertyId, long facilityId)
        {
            try
            {
                var item = await _mainRepositoryManager.SysPropertyValueRepository.GetByPropertyVw(propertyId, facilityId);

                if (item == null) return Result<SysPropertyValuesVw>.Fail($"--- there is no Data with this id: {propertyId}---");

                return await Result<SysPropertyValuesVw>.SuccessAsync(item, "");
                return await Result<SysPropertyValuesVw>.FailAsync($"No Data Items with property No: {propertyId}");
            }
            catch (Exception exp)
            {
                return await Result<SysPropertyValuesVw>.FailAsync($"EXP in {this.GetType()} , Message: {exp.Message}");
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

        public Task<IResult<SysPropertyValueDto>> Update(SysPropertyValueDto entity, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }
    }
}
