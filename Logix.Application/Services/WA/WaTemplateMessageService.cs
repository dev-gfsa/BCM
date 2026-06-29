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
    public class WaTemplateMessageService : IWaTemplateMessageService
    {
        private readonly IWaRepositoryManager _waRepositoryManager;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;

        public WaTemplateMessageService(IWaRepositoryManager waRepositoryManager, IMapper mapper, ISessionHelper session)
        {
            this._waRepositoryManager = waRepositoryManager;
            this._mapper = mapper;
            this.session = session;
        }
        public async Task<IResult<WaTemplateMessageDto>> Add(WaTemplateMessageDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<WaTemplateMessageDto>.FailAsync($"Error in Add of: {this.GetType()}, the passed entity is NULL !!!.");

            try
            {//  _waRepositoryManager.WaTemplateMessageRepository
                //entity.CreatedOn = DateTime.Now;
                var item = _mapper.Map<WaTemplateMessage>(entity);
                var newEntity = await _waRepositoryManager.WaTemplateMessageRepository.AddAndReturn(item);

                await _waRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                var entityMap = _mapper.Map<WaTemplateMessageDto>(newEntity);

                return await Result<WaTemplateMessageDto>.SuccessAsync(entityMap, "item added successfully");
            }
            catch (Exception exc)
            {

                return await Result<WaTemplateMessageDto>.FailAsync($"EXP in {this.GetType()}, Meesage: {exc.Message}");
            }

        }

        public Task<IResult> ChangeActive(WaTemplateMessageDto entity, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public async Task<IResult<IEnumerable<WaTemplateMessageDto>>> GetAll(Expression<Func<WaTemplateMessageDto, bool>> expression, CancellationToken cancellationToken = default)
        {
            try
            {
                var mapExpr = _mapper.Map<Expression<Func<WaTemplateMessage, bool>>>(expression);
                var items = await _waRepositoryManager.WaTemplateMessageRepository.GetAll(mapExpr);
                var itemMap = _mapper.Map<IEnumerable<WaTemplateMessageDto>>(items);
                //if (items == null || items.Any() == false) return await Result<IEnumerable<WaTemplateMessageDto>>.FailAsync("No Data");
                return await Result<IEnumerable<WaTemplateMessageDto>>.SuccessAsync(itemMap);
            }
            catch (Exception exp)
            {
                return await Result<IEnumerable<WaTemplateMessageDto>>.FailAsync($"EXP in {this.GetType().Name} , Message: {exp.Message}");
            }
        }

        public Task<IResult<DtResult<WaTemplateMessageDto>>> GetAll(DtRequest dtRequest, Expression<Func<WaTemplateMessageDto, bool>> expression, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public async Task<IResult<IEnumerable<WaTemplateMessageDto>>> GetAll(CancellationToken cancellationToken = default)
        {
            var items = await _waRepositoryManager.WaTemplateMessageRepository.GetAll();


            if (items == null) return await Result<IEnumerable<WaTemplateMessageDto>>.FailAsync("No Data Found");
            var itemMap = _mapper.Map<IEnumerable<WaTemplateMessageDto>>(items);

            return await Result<IEnumerable<WaTemplateMessageDto>>.SuccessAsync(itemMap, "records retrieved");
        }

        public Task<IResult<DtResult<WaTemplateMessageDto>>> GetAll(DtRequest dtRequest, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public async Task<IResult<WaTemplateMessageDto>> GetById(int Id, CancellationToken cancellationToken = default)
        {
            try
            {
                var item = await _waRepositoryManager.WaTemplateMessageRepository.GetById(Id);
                if (item == null) return Result<WaTemplateMessageDto>.Fail($"--- there is no Data with this id: {Id}---");
                var newEntity = _mapper.Map<WaTemplateMessageDto>(item);
                return await Result<WaTemplateMessageDto>.SuccessAsync(newEntity, "");

            }
            catch (Exception ex)
            {
                return Result<WaTemplateMessageDto>.Fail($"Exp in get data by Id: {ex.Message} --- {(ex.InnerException != null ? "InnerExp: " + ex.InnerException.Message : "no inner")} .");
            }
        }

        public async Task<IResult<WaTemplateMessageDto>> GetById(long Id, CancellationToken cancellationToken = default)
        {
            try
            {
                var item = await _waRepositoryManager.WaTemplateMessageRepository.GetById(Id);
                if (item == null) return Result<WaTemplateMessageDto>.Fail($"--- there is no Data with this id: {Id}---");
                var newEntity = _mapper.Map<WaTemplateMessageDto>(item);
                return await Result<WaTemplateMessageDto>.SuccessAsync(newEntity, "");

            }
            catch (Exception ex)
            {
                return Result<WaTemplateMessageDto>.Fail($"Exp in get data by Id: {ex.Message} --- {(ex.InnerException != null ? "InnerExp: " + ex.InnerException.Message : "no inner")} .");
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




        public async Task<IResult<WaTemplateMessageDto>> Update(WaTemplateMessageDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<WaTemplateMessageDto>.FailAsync($"Error in {this.GetType()} : the passed entity IS NULL.");

            var item = await _waRepositoryManager.WaTemplateMessageRepository.GetById(entity.Id);

            if (item == null) return await Result<WaTemplateMessageDto>.FailAsync($"--- there is no Data with this id: {entity.Id}---");
            //item.ModifiedOn = DateTime.UtcNow;
            //item.ModifiedBy = session.GetData<SysUser>("user").Id;
            _mapper.Map(entity, item);

            _waRepositoryManager.WaTemplateMessageRepository.Update(item);

            try
            {
                await _waRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<WaTemplateMessageDto>.SuccessAsync(_mapper.Map<WaTemplateMessageDto>(item), "Item updated successfully");
            }
            catch (Exception exp)
            {
                Console.WriteLine($"EXP in Update at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
                return await Result<WaTemplateMessageDto>.FailAsync($"EXP in Update at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }



    }

}
