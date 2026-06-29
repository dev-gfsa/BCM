using AutoMapper;
using Logix.Application.Common;
using Logix.Application.DTOs.BCM.CR;
using Logix.Application.Interfaces.IRepositories;
using Logix.Application.Interfaces.IRepositories.BCM;
using Logix.Application.Interfaces.IServices.BCM.CR;
using Logix.Application.Wrapper;
using Logix.Domain.BCM.BCM_CR;

namespace Logix.Application.Services.BCM.CR
{
    namespace Logix.Application.Services.BCM.CR
    {
        public class BcmCrCrisisResponsePlanService : GenericQueryService<BcmCrCrisisResponsePlan, BcmCrCrisisResponsePlanDto, BcmCrCrisisResponsePlan>, IBcmCrCrisisResponsePlanService //BcmCrCrisisResponsePlan 
        {
            private readonly IBCMCRRepositoryManager _bcmCrResPlanRepositoryManager;
            private readonly IMapper _mapper;
            private readonly ISessionHelper session;
            public BcmCrCrisisResponsePlanService(IQueryRepository<BcmCrCrisisResponsePlan> queryRepository, IBCMCRRepositoryManager crResPlanRepositoryManager, IMapper mapper, ISessionHelper session) : base(queryRepository, mapper)
            {
                _bcmCrResPlanRepositoryManager = crResPlanRepositoryManager;
                _mapper = mapper;
                this.session = session;
            }
            public async Task<IResult<BcmCrCrisisResponsePlanAddDto>> Add(BcmCrCrisisResponsePlanAddDto entity, CancellationToken cancellationToken = default)
            {
                if (entity == null) return await Result<BcmCrCrisisResponsePlanAddDto>.FailAsync($"Error in Add of: {GetType()}, the passed entity is NULL !!!.");

                try
                {
                    var item = _mapper.Map<BcmCrCrisisResponsePlan>(entity);

                    item.CreatedBy = session.UserId;
                    item.CreatedOn = DateTime.UtcNow;

                    var newEntity = await _bcmCrResPlanRepositoryManager.BcmCrCrisisResponsePlanRepository.AddAndReturn(item);

                    await _bcmCrResPlanRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                    var entityMap = _mapper.Map<BcmCrCrisisResponsePlanAddDto>(newEntity);


                    return await Result<BcmCrCrisisResponsePlanAddDto>.SuccessAsync(entityMap, "item added successfully");
                }
                catch (Exception exc)
                {

                    return await Result<BcmCrCrisisResponsePlanAddDto>.FailAsync($"EXP in {GetType()}, Meesage: {exc.Message}");
                }

            }

            public async Task<IResult<BcmCrCrisisResponsePlanEditDto>> Update(BcmCrCrisisResponsePlanEditDto entity, CancellationToken cancellationToken = default)
            {
                if (entity == null) return await Result<BcmCrCrisisResponsePlanEditDto>.FailAsync($"Error in {GetType()} : the passed entity IS NULL.");

                var item = await _bcmCrResPlanRepositoryManager.BcmCrCrisisResponsePlanRepository.GetById(entity.Id);

                if (item == null) return await Result<BcmCrCrisisResponsePlanEditDto>.FailAsync($"--- there is no Data with this id: {entity.Id}---");

                item.ModifiedOn = DateTime.UtcNow;
                item.ModifiedBy = session.UserId;

                _mapper.Map(entity, item);

                _bcmCrResPlanRepositoryManager.BcmCrCrisisResponsePlanRepository.Update(item);

                try
                {
                    await _bcmCrResPlanRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                    return await Result<BcmCrCrisisResponsePlanEditDto>.SuccessAsync(_mapper.Map<BcmCrCrisisResponsePlanEditDto>(item), "Item updated successfully");
                }
                catch (Exception exp)
                {
                    Console.WriteLine($"EXP in Update at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
                    return await Result<BcmCrCrisisResponsePlanEditDto>.FailAsync($"EXP in Update at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
                }
            }

            public async Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
            {
                var item = await _bcmCrResPlanRepositoryManager.BcmCrCrisisResponsePlanRepository.GetById(Id);
                if (item == null) return Result<BcmCrCrisisResponsePlanDto>.Fail($"--- there is no Data with this id: {Id}---");
                item.IsDeleted = true;
                item.ModifiedOn = DateTime.UtcNow;
                item.ModifiedBy = session.UserId;

                _bcmCrResPlanRepositoryManager.BcmCrCrisisResponsePlanRepository.Update(item);
                try
                {
                    await _bcmCrResPlanRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                    return await Result<BcmCrCrisisResponsePlanDto>.SuccessAsync(_mapper.Map<BcmCrCrisisResponsePlanDto>(item), " record removed");
                }
                catch (Exception exp)
                {
                    return await Result<BcmCrCrisisResponsePlanDto>.FailAsync($"EXP in Remove at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
                }
            }


            public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
            {
                var item = await _bcmCrResPlanRepositoryManager.BcmCrCrisisResponsePlanRepository.GetById(Id);
                if (item == null) return Result<BcmCrCrisisResponsePlanDto>.Fail($"--- there is no Data with this id: {Id}---");

                item.IsDeleted = true;
                item.ModifiedOn = DateTime.UtcNow;
                item.ModifiedBy = session.UserId;

                _bcmCrResPlanRepositoryManager.BcmCrCrisisResponsePlanRepository.Update(item);
                try
                {
                    await _bcmCrResPlanRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                    return await Result<BcmCrCrisisResponsePlanDto>.SuccessAsync(_mapper.Map<BcmCrCrisisResponsePlanDto>(item), " record removed");
                }
                catch (Exception exp)
                {
                    return await Result<BcmCrCrisisResponsePlanDto>.FailAsync($"EXP in Remove at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
                }
            }
        }
    }
}
