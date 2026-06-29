using AutoMapper;
using Logix.Application.Common;
using Logix.Application.DTOs.WH;
using Logix.Application.Interfaces.IRepositories;
using Logix.Application.Interfaces.IServices.WH;
using Logix.Application.Wrapper;
using Logix.Domain.WH;

namespace Logix.Application.Services.WH
{

    public class WhInventoryService : GenericQueryService<WhInventory, WhInventoryDto>, IWhInventoryService
    {

        private readonly IMapper _mapper;
        private readonly IWhRepositoryManager whRepositoryManager;
        private readonly ISessionHelper session;

        public WhInventoryService(IQueryRepository<WhInventory> queryRepository, IWhRepositoryManager whRepositoryManager, IMapper mapper, ISessionHelper session) : base(queryRepository, mapper)
        {


            this.whRepositoryManager = whRepositoryManager;
            this._mapper = mapper;
            this.session = session;
        }
        public async Task<IResult<WhInventoryDto>> Add(WhInventoryDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<WhInventoryDto>.FailAsync($"Error in Add of: {this.GetType()}, the passed entity is NULL !!!.");

            try
            {

                var item = _mapper.Map<WhInventory>(entity);
                var newEntity = await whRepositoryManager.WhInventoryRepository.AddAndReturn(item);

                await whRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                var entityMap = _mapper.Map<WhInventoryDto>(newEntity);


                return await Result<WhInventoryDto>.SuccessAsync(entityMap, "item added successfully");
            }
            catch (Exception exc)
            {

                return await Result<WhInventoryDto>.FailAsync($"EXP in {this.GetType()}, Meesage: {exc.Message}");
            }

        }

        public async Task<IResult<WhInventoryEditDto>> Update(WhInventoryEditDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<WhInventoryEditDto>.FailAsync($"Error in {this.GetType()} : the passed entity IS NULL.");

            var item = await whRepositoryManager.WhInventoryRepository.GetById(entity.Id);

            if (item == null) return await Result<WhInventoryEditDto>.FailAsync($"--- there is no Data with this id: {entity.Id}---");
            item.ModifiedOn = DateTime.UtcNow;

            item.ModifiedBy = session.UserId;

            _mapper.Map(entity, item);

            whRepositoryManager.WhInventoryRepository.Update(item);

            try
            {
                await whRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<WhInventoryEditDto>.SuccessAsync(_mapper.Map<WhInventoryEditDto>(item), "Item updated successfully");
            }
            catch (Exception exp)
            {
                Console.WriteLine($"EXP in Update at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
                return await Result<WhInventoryEditDto>.FailAsync($"EXP in Update at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }


        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            var item = await whRepositoryManager.WhInventoryRepository.GetById(Id);
            if (item == null) return Result<WhInventoryDto>.Fail($"--- there is no Data with this id: {Id}---");
            item.IsDeleted = true;
            item.ModifiedOn = DateTime.UtcNow;

            item.ModifiedBy = session.UserId;

            whRepositoryManager.WhInventoryRepository.Update(item);
            try
            {
                await whRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<WhInventoryDto>.SuccessAsync(_mapper.Map<WhInventoryDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<WhInventoryDto>.FailAsync($"EXP in Remove at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            var item = await whRepositoryManager.WhInventoryRepository.GetById(Id);
            if (item == null) return Result<WhInventoryDto>.Fail($"--- there is no Data with this id: {Id}---");
            item.IsDeleted = true;
            item.ModifiedOn = DateTime.UtcNow;

            item.ModifiedBy = session.UserId;

            whRepositoryManager.WhInventoryRepository.Update(item);
            try
            {
                await whRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<WhInventoryDto>.SuccessAsync(_mapper.Map<WhInventoryDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<WhInventoryDto>.FailAsync($"EXP in Remove at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }
    }

}

