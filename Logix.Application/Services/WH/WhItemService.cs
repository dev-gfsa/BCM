using AutoMapper;
using Logix.Application.Common;
using Logix.Application.DTOs.WH;
using Logix.Application.Interfaces.IRepositories;
using Logix.Application.Interfaces.IServices.WH;
using Logix.Application.Wrapper;
using Logix.Domain.WH;

namespace Logix.Application.Services.WH
{

    public class WhItemService : GenericQueryService<WhItem, WhItemDto>, IWhItemService
    {

        private readonly IMapper _mapper;
        private readonly IWhRepositoryManager whRepositoryManager;
        private readonly ISessionHelper session;

        public WhItemService(IQueryRepository<WhItem> queryRepository, IWhRepositoryManager whRepositoryManager, IMapper mapper, ISessionHelper session) : base(queryRepository, mapper)
        {


            this.whRepositoryManager = whRepositoryManager;
            this._mapper = mapper;
            this.session = session;
        }
        public async Task<IResult<WhItemDto>> Add(WhItemDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<WhItemDto>.FailAsync($"Error in Add of: {this.GetType()}, the passed entity is NULL !!!.");

            try
            {

                var item = _mapper.Map<WhItem>(entity);
                var newEntity = await whRepositoryManager.WhItemRepository.AddAndReturn(item);

                await whRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                var entityMap = _mapper.Map<WhItemDto>(newEntity);


                return await Result<WhItemDto>.SuccessAsync(entityMap, "item added successfully");
            }
            catch (Exception exc)
            {

                return await Result<WhItemDto>.FailAsync($"EXP in {this.GetType()}, Meesage: {exc.Message}");
            }

        }

        public async Task<IResult<WhItemEditDto>> Update(WhItemEditDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<WhItemEditDto>.FailAsync($"Error in {this.GetType()} : the passed entity IS NULL.");

            var item = await whRepositoryManager.WhItemRepository.GetById(entity.Id);

            if (item == null) return await Result<WhItemEditDto>.FailAsync($"--- there is no Data with this id: {entity.Id}---");
            item.ModifiedOn = DateTime.UtcNow;

            item.ModifiedBy = session.UserId;

            _mapper.Map(entity, item);

            whRepositoryManager.WhItemRepository.Update(item);

            try
            {
                await whRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<WhItemEditDto>.SuccessAsync(_mapper.Map<WhItemEditDto>(item), "Item updated successfully");
            }
            catch (Exception exp)
            {
                Console.WriteLine($"EXP in Update at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
                return await Result<WhItemEditDto>.FailAsync($"EXP in Update at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }


        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            var item = await whRepositoryManager.WhItemRepository.GetById(Id);
            if (item == null) return Result<WhItemDto>.Fail($"--- there is no Data with this id: {Id}---");
            item.IsDeleted = true;
            item.ModifiedOn = DateTime.UtcNow;

            item.ModifiedBy = session.UserId;

            whRepositoryManager.WhItemRepository.Update(item);
            try
            {
                await whRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<WhItemDto>.SuccessAsync(_mapper.Map<WhItemDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<WhItemDto>.FailAsync($"EXP in Remove at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            var item = await whRepositoryManager.WhItemRepository.GetById(Id);
            if (item == null) return Result<WhItemDto>.Fail($"--- there is no Data with this id: {Id}---");
            item.IsDeleted = true;
            item.ModifiedOn = DateTime.UtcNow;

            item.ModifiedBy = session.UserId;

            whRepositoryManager.WhItemRepository.Update(item);
            try
            {
                await whRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<WhItemDto>.SuccessAsync(_mapper.Map<WhItemDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<WhItemDto>.FailAsync($"EXP in Remove at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }
    }

}


