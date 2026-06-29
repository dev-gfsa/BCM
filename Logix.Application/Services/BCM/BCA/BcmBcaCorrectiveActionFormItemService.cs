using AutoMapper;
using Logix.Application.Common;
using Logix.Application.DTOs.BCM.BCA;
using Logix.Application.Interfaces.IRepositories;
using Logix.Application.Interfaces.IServices.BCA;
using Logix.Application.Wrapper;
using Logix.Domain.BCM.BCA;

namespace Logix.Application.Services.BCA
{
    public class BcmBcaCorrectiveActionFormItemService : GenericQueryService<BcmBcaCorrectiveActionFormItem, BcmBcaCorrectiveActionFormItemDto, BcmBcaCorrectiveActionFormItemsVw>, IBcmBcaCorrectiveActionFormItemService
    {


        private readonly IBcaRepositoryManager bcaRepositoryManager;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;
        private readonly ILocalizationService localization;


        public BcmBcaCorrectiveActionFormItemService(IQueryRepository<BcmBcaCorrectiveActionFormItem> queryRepository, IBcaRepositoryManager bcaRepositoryManager, IMapper mapper, ISessionHelper session, ILocalizationService localization) : base(queryRepository, mapper)
        {


            this.bcaRepositoryManager = bcaRepositoryManager;
            this._mapper = mapper;

            this.session = session;
            this.localization = localization;

        }

        public async Task<IResult<BcmBcaCorrectiveActionFormItemDto>> Add(BcmBcaCorrectiveActionFormItemDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmBcaCorrectiveActionFormItemDto>.FailAsync($"Error in Add of: {this.GetType()}, the passed entity is NULL !!!.");

            try
            {

                var item = _mapper.Map<BcmBcaCorrectiveActionFormItem>(entity);
                item.CreateBy = session.UserId;
                item.CreateOn = DateTime.Now;


                var newEntity = await bcaRepositoryManager.BcmBcaCorrectiveActionFormItemRepository.AddAndReturn(item);

                await bcaRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                var entityMap = _mapper.Map<BcmBcaCorrectiveActionFormItemDto>(newEntity);


                return await Result<BcmBcaCorrectiveActionFormItemDto>.SuccessAsync(entityMap, localization.GetResource1("AddSuccess"));
            }
            catch (Exception exc)
            {

                return await Result<BcmBcaCorrectiveActionFormItemDto>.FailAsync($"EXP in {this.GetType()}, Meesage: {exc.Message}");
            }
        }

        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            try
            {
                var item = await bcaRepositoryManager.BcmBcaCorrectiveActionFormItemRepository.GetById(Id);
                if (item == null) return Result<BcmBcaCorrectiveActionFormItemDto>.Fail($"--- there is no Data with this id: {Id}---");
                item.IsDeleted = true;
                item.ModifiedOn = DateTime.Now;
                item.ModifiedBy = session.UserId;
                bcaRepositoryManager.BcmBcaCorrectiveActionFormItemRepository.Update(item);
                await bcaRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmBcaCorrectiveActionFormItemDto>.SuccessAsync(_mapper.Map<BcmBcaCorrectiveActionFormItemDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmBcaCorrectiveActionFormItemDto>.FailAsync($"EXP in Remove at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            try
            {
                var item = await bcaRepositoryManager.BcmBcaCorrectiveActionFormItemRepository.GetById(Id);
                if (item == null) return Result<BcmBcaCorrectiveActionFormItemDto>.Fail($"--- there is no Data with this id: {Id}---");
                item.IsDeleted = true;
                item.ModifiedOn = DateTime.Now;
                item.ModifiedBy = session.UserId;
                bcaRepositoryManager.BcmBcaCorrectiveActionFormItemRepository.Update(item);
                await bcaRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmBcaCorrectiveActionFormItemDto>.SuccessAsync(_mapper.Map<BcmBcaCorrectiveActionFormItemDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmBcaCorrectiveActionFormItemDto>.FailAsync($"EXP in Remove at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult<BcmBcaCorrectiveActionFormItemEditDto>> Update(BcmBcaCorrectiveActionFormItemEditDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmBcaCorrectiveActionFormItemEditDto>.FailAsync($"Error in {this.GetType()} : the passed entity IS NULL.");



            try
            {
                var item = await bcaRepositoryManager.BcmBcaCorrectiveActionFormItemRepository.GetById(entity.Id);

                if (item == null) return await Result<BcmBcaCorrectiveActionFormItemEditDto>.FailAsync($"--- there is no Data with this id: {entity.Id}---");
                item.ModifiedOn = DateTime.Now;
                item.ModifiedBy = session.UserId;

                _mapper.Map(entity, item);

                bcaRepositoryManager.BcmBcaCorrectiveActionFormItemRepository.Update(item);
                await bcaRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmBcaCorrectiveActionFormItemEditDto>.SuccessAsync(_mapper.Map<BcmBcaCorrectiveActionFormItemEditDto>(item), "Item updated successfully");
            }
            catch (Exception exp)
            {
                Console.WriteLine($"EXP in Update at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
                return await Result<BcmBcaCorrectiveActionFormItemEditDto>.FailAsync($"EXP in Update at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }
    }
}