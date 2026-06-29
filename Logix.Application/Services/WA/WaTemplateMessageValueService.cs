using System.Linq.Expressions;
using AutoMapper;
using Logix.Application.Common;
using Logix.Application.DTOs.WA;
using Logix.Application.Interfaces.IRepositories;
using Logix.Application.Interfaces.IServices.WA;
using Logix.Application.Wrapper;
using Logix.Domain.WA;

namespace Logix.Application.Services.WA
{
    public class WaTemplateMessageValueService : IWaTemplateMessageValueService
    {
        private readonly IWaRepositoryManager _waRepositoryManager;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;

        public WaTemplateMessageValueService(IWaRepositoryManager waRepositoryManager, IMapper mapper, ISessionHelper session)
        {
            this._waRepositoryManager = waRepositoryManager;
            this._mapper = mapper;
            this.session = session;
        }
        public async Task<IResult<WaTemplateMessageValueDto>> Add(WaTemplateMessageValueDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<WaTemplateMessageValueDto>.FailAsync($"Error in Add of: {this.GetType()}, the passed entity is NULL !!!.");

            try
            {//  _waRepositoryManager.WaTemplateMessageValueRepository
                //entity.CreatedOn = DateTime.Now;
                var item = _mapper.Map<WaTemplateMessageValue>(entity);
                var newEntity = await _waRepositoryManager.WaTemplateMessageValueRepository.AddAndReturn(item);

                await _waRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                var entityMap = _mapper.Map<WaTemplateMessageValueDto>(newEntity);

                return await Result<WaTemplateMessageValueDto>.SuccessAsync(entityMap, "item added successfully");
            }
            catch (Exception exc)
            {

                return await Result<WaTemplateMessageValueDto>.FailAsync($"EXP in {this.GetType()}, Meesage: {exc.Message}");
            }

        }

        public Task<IResult> ChangeActive(WaTemplateMessageValueDto entity, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public async Task<IResult<IEnumerable<WaTemplateMessageValueDto>>> GetAll(Expression<Func<WaTemplateMessageValueDto, bool>> expression, CancellationToken cancellationToken = default)
        {
            try
            {
                var mapExpr = _mapper.Map<Expression<Func<WaTemplateMessageValue, bool>>>(expression);
                var items = await _waRepositoryManager.WaTemplateMessageValueRepository.GetAll(mapExpr);
                var itemMap = _mapper.Map<IEnumerable<WaTemplateMessageValueDto>>(items);
                //if (items == null || items.Any() == false) return await Result<IEnumerable<WaTemplateMessageValueDto>>.FailAsync("No Data");
                return await Result<IEnumerable<WaTemplateMessageValueDto>>.SuccessAsync(itemMap);
            }
            catch (Exception exp)
            {
                return await Result<IEnumerable<WaTemplateMessageValueDto>>.FailAsync($"EXP in {this.GetType().Name} , Message: {exp.Message}");
            }
        }

        public Task<IResult<DtResult<WaTemplateMessageValueDto>>> GetAll(DtRequest dtRequest, Expression<Func<WaTemplateMessageValueDto, bool>> expression, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public async Task<IResult<IEnumerable<WaTemplateMessageValueDto>>> GetAll(CancellationToken cancellationToken = default)
        {
            var items = await _waRepositoryManager.WaTemplateMessageValueRepository.GetAll();


            if (items == null) return await Result<IEnumerable<WaTemplateMessageValueDto>>.FailAsync("No Data Found");
            var itemMap = _mapper.Map<IEnumerable<WaTemplateMessageValueDto>>(items);

            return await Result<IEnumerable<WaTemplateMessageValueDto>>.SuccessAsync(itemMap, "records retrieved");
        }

        public Task<IResult<DtResult<WaTemplateMessageValueDto>>> GetAll(DtRequest dtRequest, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public async Task<IResult<WaTemplateMessageValueDto>> GetById(int Id, CancellationToken cancellationToken = default)
        {
            try
            {
                var item = await _waRepositoryManager.WaTemplateMessageValueRepository.GetById(Id);
                if (item == null) return Result<WaTemplateMessageValueDto>.Fail($"--- there is no Data with this id: {Id}---");
                var newEntity = _mapper.Map<WaTemplateMessageValueDto>(item);
                return await Result<WaTemplateMessageValueDto>.SuccessAsync(newEntity, "");

            }
            catch (Exception ex)
            {
                return Result<WaTemplateMessageValueDto>.Fail($"Exp in get data by Id: {ex.Message} --- {(ex.InnerException != null ? "InnerExp: " + ex.InnerException.Message : "no inner")} .");
            }
        }

        public async Task<IResult<WaTemplateMessageValueDto>> GetById(long Id, CancellationToken cancellationToken = default)
        {
            try
            {
                var item = await _waRepositoryManager.WaTemplateMessageValueRepository.GetById(Id);
                if (item == null) return Result<WaTemplateMessageValueDto>.Fail($"--- there is no Data with this id: {Id}---");
                var newEntity = _mapper.Map<WaTemplateMessageValueDto>(item);
                return await Result<WaTemplateMessageValueDto>.SuccessAsync(newEntity, "");

            }
            catch (Exception ex)
            {
                return Result<WaTemplateMessageValueDto>.Fail($"Exp in get data by Id: {ex.Message} --- {(ex.InnerException != null ? "InnerExp: " + ex.InnerException.Message : "no inner")} .");
            }
        }

        public async Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {

            var item = await _waRepositoryManager.WaTemplateMessageValueRepository.GetById(Id);
            if (item == null) return Result<WaTemplateMessageValueDto>.Fail($"--- there is no Data with this id: {Id}---");
            item.IsDeleted = true;
            _waRepositoryManager.WaTemplateMessageValueRepository.Update(item);
            try
            {
                await _waRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<WaTemplateMessageValueDto>.SuccessAsync(_mapper.Map<WaTemplateMessageValueDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<WaTemplateMessageValueDto>.FailAsync($"EXP in Remove at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            var item = await _waRepositoryManager.WaTemplateMessageValueRepository.GetById(Id);
            if (item == null) return Result<WaTemplateMessageValueDto>.Fail($"--- there is no Data with this id: {Id}---");
            item.IsDeleted = true;
            _waRepositoryManager.WaTemplateMessageValueRepository.Update(item);
            try
            {
                await _waRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<WaTemplateMessageValueDto>.SuccessAsync(_mapper.Map<WaTemplateMessageValueDto>(item), "تم الحذف");
            }
            catch (Exception exp)
            {
                return await Result<WaTemplateMessageValueDto>.FailAsync($"EXP in Remove at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }




        public async Task<IResult<WaTemplateMessageValueDto>> Update(WaTemplateMessageValueDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<WaTemplateMessageValueDto>.FailAsync($"Error in {this.GetType()} : the passed entity IS NULL.");

            var item = await _waRepositoryManager.WaTemplateMessageValueRepository.GetById(entity.Id);

            if (item == null) return await Result<WaTemplateMessageValueDto>.FailAsync($"--- there is no Data with this id: {entity.Id}---");
            //item.ModifiedOn = DateTime.UtcNow;
            //item.ModifiedBy = session.GetData<SysUser>("user").Id;
            _mapper.Map(entity, item);

            _waRepositoryManager.WaTemplateMessageValueRepository.Update(item);

            try
            {
                await _waRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<WaTemplateMessageValueDto>.SuccessAsync(_mapper.Map<WaTemplateMessageValueDto>(item), "Item updated successfully");
            }
            catch (Exception exp)
            {
                Console.WriteLine($"EXP in Update at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
                return await Result<WaTemplateMessageValueDto>.FailAsync($"EXP in Update at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }



    }
}
