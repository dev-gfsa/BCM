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
    public class BcmIapNonConfirmityRootCauseService : GenericQueryService<BcmIapNonConfirmityRootCause, BcmIapNonConfirmityRootCauseDto, BcmIapNonConfirmityRootCause>, IBcmIapNonConfirmityRootCauseService
    {


        private readonly IBcmIAPRepositoryManager apRepositoryManager;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;
        private readonly ILocalizationService localization;


        public BcmIapNonConfirmityRootCauseService(IQueryRepository<BcmIapNonConfirmityRootCause> queryRepository, IBcmIAPRepositoryManager apRepositoryManager, IMapper mapper, ISessionHelper session, ILocalizationService localization) : base(queryRepository, mapper)
        {


            this.apRepositoryManager = apRepositoryManager;
            this._mapper = mapper;

            this.session = session;
            this.localization = localization;

        }

        public async Task<IResult<BcmIapNonConfirmityRootCauseDto>> Add(BcmIapNonConfirmityRootCauseDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmIapNonConfirmityRootCauseDto>.FailAsync($"Error in Add of: {this.GetType()}, the passed entity is NULL !!!.");

            try
            {

                var item = _mapper.Map<BcmIapNonConfirmityRootCause>(entity);
                item.CreateBy = session.UserId;
                item.CreateOn = DateTime.Now;

                var newEntity = await apRepositoryManager.BcmIapNonConfirmityRootCauseRepository.AddAndReturn(item);

                await apRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                var entityMap = _mapper.Map<BcmIapNonConfirmityRootCauseDto>(newEntity);


                return await Result<BcmIapNonConfirmityRootCauseDto>.SuccessAsync(entityMap, localization.GetResource1("AddSuccess"));
            }
            catch (Exception exc)
            {

                return await Result<BcmIapNonConfirmityRootCauseDto>.FailAsync($"EXP in {this.GetType()}, Meesage: {exc.Message}");
            }
        }

        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            try
            {
                var item = await apRepositoryManager.BcmIapNonConfirmityRootCauseRepository.GetById(Id);
                if (item == null) return Result<BcmIapNonConfirmityRootCauseDto>.Fail($"--- there is no Data with this id: {Id}---");
                item.IsDeleted = true;
                item.ModifiedOn = DateTime.Now;
                item.ModifiedBy = session.UserId;
                apRepositoryManager.BcmIapNonConfirmityRootCauseRepository.Update(item);
                await apRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmIapNonConfirmityRootCauseDto>.SuccessAsync(_mapper.Map<BcmIapNonConfirmityRootCauseDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmIapNonConfirmityRootCauseDto>.FailAsync($"EXP in Remove at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            try
            {
                var item = await apRepositoryManager.BcmIapNonConfirmityRootCauseRepository.GetById(Id);
                if (item == null) return Result<BcmIapNonConfirmityRootCauseDto>.Fail($"--- there is no Data with this id: {Id}---");
                item.IsDeleted = true;
                item.ModifiedOn = DateTime.Now;
                item.ModifiedBy = session.UserId;
                apRepositoryManager.BcmIapNonConfirmityRootCauseRepository.Update(item);
                await apRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmIapNonConfirmityRootCauseDto>.SuccessAsync(_mapper.Map<BcmIapNonConfirmityRootCauseDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmIapNonConfirmityRootCauseDto>.FailAsync($"EXP in Remove at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult<BcmIapNonConfirmityRootCauseEditDto>> Update(BcmIapNonConfirmityRootCauseEditDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmIapNonConfirmityRootCauseEditDto>.FailAsync($"Error in {this.GetType()} : the passed entity IS NULL.");



            try
            {
                var item = await apRepositoryManager.BcmIapNonConfirmityRootCauseRepository.GetById(entity.Id);

                if (item == null) return await Result<BcmIapNonConfirmityRootCauseEditDto>.FailAsync($"--- there is no Data with this id: {entity.Id}---");
                item.ModifiedOn = DateTime.Now;
                item.ModifiedBy = session.UserId;

                _mapper.Map(entity, item);

                apRepositoryManager.BcmIapNonConfirmityRootCauseRepository.Update(item);
                await apRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmIapNonConfirmityRootCauseEditDto>.SuccessAsync(_mapper.Map<BcmIapNonConfirmityRootCauseEditDto>(item), "Item updated successfully");
            }
            catch (Exception exp)
            {
                Console.WriteLine($"EXP in Update at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
                return await Result<BcmIapNonConfirmityRootCauseEditDto>.FailAsync($"EXP in Update at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }
    }

}
