using AutoMapper;
using Logix.Application.Common;
using Logix.Application.DTOs.BCM.Exercises;
using Logix.Application.Interfaces.IRepositories;
using Logix.Application.Interfaces.IRepositories.BCM;
using Logix.Application.Interfaces.IServices.BCM.Exercises;
using Logix.Application.Wrapper;
using Logix.Domain.BCM.Exercises;

namespace Logix.Application.Services.BCM.Exercises
{
    public class BcmEtTableTopRecoveryPlanService : GenericQueryService<BcmEtTableTopRecoveryPlan, BcmEtTableTopRecoveryPlanDto, BcmEtTableTopRecoveryPlanVw>, IBcmEtTableTopRecoveryPlanService
    {
        private readonly IBCMExercisesManagerRepository _repositoryManager;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;
        public BcmEtTableTopRecoveryPlanService(IQueryRepository<BcmEtTableTopRecoveryPlan> queryRepository, IBCMExercisesManagerRepository bCMExcersiseManagerRepository, IMapper mapper, ISessionHelper session) : base(queryRepository, mapper)
        {
            this._repositoryManager = bCMExcersiseManagerRepository;
            this._mapper = mapper;
            this.session = session;
        }

        public async Task<IResult<BcmEtTableTopRecoveryPlanAddDto>> Add(BcmEtTableTopRecoveryPlanAddDto entity, CancellationToken cancellationToken = default)
        {
            try
            {

                var map = _mapper.Map<BcmEtTableTopRecoveryPlan>(entity);
                map.IsDeleted = false;
                map.CreatedBy = session.UserId;
                map.CreatedOn = DateTime.UtcNow;

                var item = await _repositoryManager.BcmEtTableTopRecoveryPlanRepository.AddAndReturn(map);
                await _repositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmEtTableTopRecoveryPlanAddDto>.SuccessAsync(_mapper.Map<BcmEtTableTopRecoveryPlanAddDto>(item), "succeeded Add");


            }
            catch (Exception ex)
            {
                return await Result<BcmEtTableTopRecoveryPlanAddDto>.FailAsync($"{ex.Message}");
            }
        }

        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            var result = await _repositoryManager.BcmEtTableTopRecoveryPlanRepository.GetById(Id);
            if (result == null) return await Result<BcmEtTableTopRecoveryPlanDto>.FailAsync($"There is no data that has this identifier : {Id}");


            try
            {
                result.ModifiedBy = session.UserId;
                result.ModifiedOn = DateTime.UtcNow;
                result.IsDeleted = true;
                _repositoryManager.BcmEtTableTopRecoveryPlanRepository.Update(result);
                await _repositoryManager.UnitOfWork.CompleteAsync(cancellationToken);
                return await Result<BcmEtTableTopRecoveryPlanDto>.SuccessAsync(_mapper.Map<BcmEtTableTopRecoveryPlanDto>(result), "succeeded Deleted");


            }
            catch (Exception exp)
            {
                return await Result<BcmEtTableTopRecoveryPlanAddDto>.FailAsync($"EXP in Remove at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }

        }

        public Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public async Task<IResult<BcmEtTableTopRecoveryPlanEditDto>> Update(BcmEtTableTopRecoveryPlanEditDto entity, CancellationToken cancellationToken = default)
        {

            var item = await _repositoryManager.BcmEtTableTopRecoveryPlanRepository.GetById((long)entity.Id);
            if (item == null) return await Result<BcmEtTableTopRecoveryPlanEditDto>.FailAsync($"There is no data that has this identifier in Edit ( {GetType()} ) : {entity.Id}");
            try
            {
                _mapper.Map(entity, item);
                item.ModifiedBy = session.UserId;
                item.ModifiedOn = DateTime.UtcNow;
                _repositoryManager.BcmEtTableTopRecoveryPlanRepository.Update(item);
                await _repositoryManager.UnitOfWork.CompleteAsync(cancellationToken);
                return await Result<BcmEtTableTopRecoveryPlanEditDto>.SuccessAsync(entity, $"succeeded Edit");

            }
            catch (Exception exp)
            {
                return await Result<BcmEtTableTopRecoveryPlanEditDto>.FailAsync($"EXP in Edit at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }
    }
}
