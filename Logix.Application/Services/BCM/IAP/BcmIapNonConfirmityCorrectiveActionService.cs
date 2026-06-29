using AutoMapper;
using Logix.Application.Common;
using Logix.Application.DTOs.BCM.IAP;
using Logix.Application.Interfaces.IRepositories;
using Logix.Application.Interfaces.IRepositories.BCM;
using Logix.Application.Interfaces.IServices.BCM.IAP;
using Logix.Application.Wrapper;
using Logix.Domain.BCM.IAP;

namespace Logix.Application.Services.BCM.IAP
{
    public class BcmIapNonConfirmityCorrectiveActionService : GenericQueryService<BcmIapNonConfirmityCorrectiveAction, BcmIapNonConfirmityCorrectiveActionDto, BcmIapNonConfirmityCorrectiveActionsVw>, IBcmIapNonConfirmityCorrectiveActionService
    {


        private readonly IBcmIAPRepositoryManager apRepositoryManager;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;
        private readonly ILocalizationService localization;


        public BcmIapNonConfirmityCorrectiveActionService(IQueryRepository<BcmIapNonConfirmityCorrectiveAction> queryRepository, IBcmIAPRepositoryManager apRepositoryManager, IMapper mapper, ISessionHelper session, ILocalizationService localization) : base(queryRepository, mapper)
        {


            this.apRepositoryManager = apRepositoryManager;
            this._mapper = mapper;

            this.session = session;
            this.localization = localization;

        }

        public async Task<IResult<BcmIapNonConfirmityCorrectiveActionDto>> Add(BcmIapNonConfirmityCorrectiveActionDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmIapNonConfirmityCorrectiveActionDto>.FailAsync($"Error in Add of: {this.GetType()}, the passed entity is NULL !!!.");

            try
            {

                var item = _mapper.Map<BcmIapNonConfirmityCorrectiveAction>(entity);
                item.CreateBy = session.UserId;
                item.CreateOn = DateTime.Now;

                var newEntity = await apRepositoryManager.BcmIapNonConfirmityCorrectiveActionRepository.AddAndReturn(item);

                await apRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                var entityMap = _mapper.Map<BcmIapNonConfirmityCorrectiveActionDto>(newEntity);


                return await Result<BcmIapNonConfirmityCorrectiveActionDto>.SuccessAsync(entityMap, localization.GetResource1("AddSuccess"));
            }
            catch (Exception exc)
            {

                return await Result<BcmIapNonConfirmityCorrectiveActionDto>.FailAsync($"EXP in {this.GetType()}, Meesage: {exc.Message}");
            }
        }

        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            try
            {
                var item = await apRepositoryManager.BcmIapNonConfirmityCorrectiveActionRepository.GetById(Id);
                if (item == null) return Result<BcmIapNonConfirmityCorrectiveActionDto>.Fail($"--- there is no Data with this id: {Id}---");
                item.IsDeleted = true;
                item.ModifiedOn = DateTime.Now;
                item.ModifiedBy = session.UserId;
                apRepositoryManager.BcmIapNonConfirmityCorrectiveActionRepository.Update(item);
                await apRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmIapNonConfirmityCorrectiveActionDto>.SuccessAsync(_mapper.Map<BcmIapNonConfirmityCorrectiveActionDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmIapNonConfirmityCorrectiveActionDto>.FailAsync($"EXP in Remove at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            try
            {
                var item = await apRepositoryManager.BcmIapNonConfirmityCorrectiveActionRepository.GetById(Id);
                if (item == null) return Result<BcmIapNonConfirmityCorrectiveActionDto>.Fail($"--- there is no Data with this id: {Id}---");
                item.IsDeleted = true;
                item.ModifiedOn = DateTime.Now;
                item.ModifiedBy = session.UserId;
                apRepositoryManager.BcmIapNonConfirmityCorrectiveActionRepository.Update(item);
                await apRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmIapNonConfirmityCorrectiveActionDto>.SuccessAsync(_mapper.Map<BcmIapNonConfirmityCorrectiveActionDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmIapNonConfirmityCorrectiveActionDto>.FailAsync($"EXP in Remove at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult<BcmIapNonConfirmityCorrectiveActionEditDto>> Update(BcmIapNonConfirmityCorrectiveActionEditDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmIapNonConfirmityCorrectiveActionEditDto>.FailAsync($"Error in {this.GetType()} : the passed entity IS NULL.");



            try
            {
                var item = await apRepositoryManager.BcmIapNonConfirmityCorrectiveActionRepository.GetById(entity.Id);

                if (item == null) return await Result<BcmIapNonConfirmityCorrectiveActionEditDto>.FailAsync($"--- there is no Data with this id: {entity.Id}---");
                item.ModifiedOn = DateTime.Now;
                item.ModifiedBy = session.UserId;

                _mapper.Map(entity, item);

                apRepositoryManager.BcmIapNonConfirmityCorrectiveActionRepository.Update(item);
                await apRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmIapNonConfirmityCorrectiveActionEditDto>.SuccessAsync(_mapper.Map<BcmIapNonConfirmityCorrectiveActionEditDto>(item), "Item updated successfully");
            }
            catch (Exception exp)
            {
                Console.WriteLine($"EXP in Update at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
                return await Result<BcmIapNonConfirmityCorrectiveActionEditDto>.FailAsync($"EXP in Update at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }
    }

}
