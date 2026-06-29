using AutoMapper;
using Logix.Application.Common;
using Logix.Application.DTOs.BCM.ITDRP;
using Logix.Application.Interfaces.IRepositories;
using Logix.Application.Interfaces.IRepositories.BCM;
using Logix.Application.Interfaces.IServices.BCM.ITDRP;
using Logix.Application.Wrapper;
using Logix.Domain.BCM.ITDRP;

namespace Logix.Application.Services.BCM.ITDRP
{
    public class BcmItdrpPlanRelatedCriseEventService : GenericQueryService<BcmItdrpPlanRelatedCriseEvent, BcmItdrpPlanRelatedCriseEventDto, BcmItdrpPlanRelatedCriseEvent>, IBcmItdrpPlanRelatedCriseEventService
    {


        private readonly IBCMItdrpRepositoryManager bcmitdrpRepositoryManager;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;
        private readonly ILocalizationService localization;


        public BcmItdrpPlanRelatedCriseEventService(IQueryRepository<BcmItdrpPlanRelatedCriseEvent> queryRepository,
            IBCMItdrpRepositoryManager bcmitdrpRepositoryManager,
            IMapper mapper, ISessionHelper session,
            ILocalizationService localization) : base(queryRepository, mapper)
        {


            this.bcmitdrpRepositoryManager = bcmitdrpRepositoryManager;
            this._mapper = mapper;

            this.session = session;
            this.localization = localization;

        }

        public async Task<IResult<BcmItdrpPlanRelatedCriseEventAddDto>> Add(BcmItdrpPlanRelatedCriseEventAddDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmItdrpPlanRelatedCriseEventAddDto>.FailAsync($"Error in Add of: {this.GetType()}, the passed entity is NULL !!!.");

            try
            {

                var item = _mapper.Map<BcmItdrpPlanRelatedCriseEvent>(entity);
                item.CreatedBy = session.UserId;
                item.CreatedOn = DateTime.Now;
                item.IsDeleted = false;

                var newEntity = await bcmitdrpRepositoryManager.BcmItdrpPlanRelatedCriseEventRepository.AddAndReturn(item);

                await bcmitdrpRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                var entityMap = _mapper.Map<BcmItdrpPlanRelatedCriseEventAddDto>(newEntity);


                return await Result<BcmItdrpPlanRelatedCriseEventAddDto>.SuccessAsync(entityMap);
            }
            catch (Exception exc)
            {

                return await Result<BcmItdrpPlanRelatedCriseEventAddDto>.FailAsync($"EXP in {this.GetType()}, Message: {exc.Message}");
            }
        }

        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            try
            {
                var item = await bcmitdrpRepositoryManager.BcmItdrpPlanRelatedCriseEventRepository.GetById(Id);
                if (item == null) return Result<BcmItdrpPlanRelatedCriseEventDto>.Fail($"--- there is no Data with this id: {Id}---");
                item.IsDeleted = true;
                item.ModifiedOn = DateTime.Now;
                item.ModifiedBy = session.UserId;
                bcmitdrpRepositoryManager.BcmItdrpPlanRelatedCriseEventRepository.Update(item);
                await bcmitdrpRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmItdrpPlanRelatedCriseEventDto>.SuccessAsync(_mapper.Map<BcmItdrpPlanRelatedCriseEventDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmItdrpPlanRelatedCriseEventDto>.FailAsync($"EXP in Remove at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public async Task<IResult<BcmItdrpPlanRelatedCriseEventEditDto>> Update(BcmItdrpPlanRelatedCriseEventEditDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmItdrpPlanRelatedCriseEventEditDto>.FailAsync($"Error in {this.GetType()} : the passed entity IS NULL.");



            try
            {
                var item = await bcmitdrpRepositoryManager.BcmItdrpPlanRelatedCriseEventRepository.GetById(entity.Id);

                if (item == null) return await Result<BcmItdrpPlanRelatedCriseEventEditDto>.FailAsync($"--- there is no Data with this id: {entity.Id}---");
                item.ModifiedOn = DateTime.Now;
                item.ModifiedBy = session.UserId;

                _mapper.Map(entity, item);

                bcmitdrpRepositoryManager.BcmItdrpPlanRelatedCriseEventRepository.Update(item);
                await bcmitdrpRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmItdrpPlanRelatedCriseEventEditDto>.SuccessAsync(_mapper.Map<BcmItdrpPlanRelatedCriseEventEditDto>(item), "Item updated successfully");
            }
            catch (Exception exp)
            {
                Console.WriteLine($"EXP in Update at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
                return await Result<BcmItdrpPlanRelatedCriseEventEditDto>.FailAsync($"EXP in Update at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }
    }
}
