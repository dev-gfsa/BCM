using AutoMapper;
using Logix.Application.Common;
using Logix.Application.DTOs.BCM.Crises;
using Logix.Application.Interfaces.IRepositories;
using Logix.Application.Interfaces.IRepositories.BCM;
using Logix.Application.Interfaces.IServices.BCM.Crises;
using Logix.Application.Wrapper;
using Logix.Domain.BCM.Crises;

namespace Logix.Application.Services.BCM.Crises
{
    public class BcmCmpCrisisEventManagementPlanService : GenericQueryService<BcmCmpCrisisEventManagementPlan, BcmCmpCrisisEventManagementPlanDto, BcmCmpCrisisEventManagementPlansVw>, IBcmCmpCrisisEventManagementPlanService

    {
        private readonly IBCMCrisesRepositoryManager _repositoryManager;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;
        public BcmCmpCrisisEventManagementPlanService(IQueryRepository<BcmCmpCrisisEventManagementPlan> queryRepository, IMapper mapper, IBCMCrisesRepositoryManager bCMCrisesRepositoryManager, ISessionHelper session) : base(queryRepository, mapper)
        {
            this._repositoryManager = bCMCrisesRepositoryManager;
            this._mapper = mapper;
            this.session = session;
        }

        public async Task<IResult<BcmCmpCrisisEventManagementPlanAddDto>> Add(BcmCmpCrisisEventManagementPlanAddDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmCmpCrisisEventManagementPlanAddDto>.FailAsync($"failed {GetType}Add,{entity}"); ;

            try
            {
                var item = _mapper.Map<BcmCmpCrisisEventManagementPlan>(entity);
                item.CreatedOn = DateTime.Now;
                item.CreatedBy = session.UserId;
                item.IsDeleted = false;
                var don = await _repositoryManager.BcmCmpCrisisEventManagementPlanRepository.AddAndReturn(item);
                await _repositoryManager.UnitOfWork.CompleteAsync(cancellationToken);
                var result = _mapper.Map<BcmCmpCrisisEventManagementPlanAddDto>(don);

                return await Result<BcmCmpCrisisEventManagementPlanAddDto>.SuccessAsync(result);


            }
            catch (Exception exc)
            {

                return await Result<BcmCmpCrisisEventManagementPlanAddDto>.FailAsync($"EXP in {this.GetType()}, Message: {exc.Message}");
            }
        }

        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            try
            {


                var item = await _repositoryManager.BcmCmpCrisisEventManagementPlanRepository.GetById(Id);
                if (item != null)
                {

                    item.IsDeleted = true;
                    _repositoryManager.BcmCmpCrisisEventManagementPlanRepository.Update(item);
                    await _repositoryManager.UnitOfWork.CompleteAsync(cancellationToken);
                    var result = _mapper.Map<BcmCmpCrisisEventManagementPlanDto>(item);
                    return await Result<BcmCmpCrisisEventManagementPlanDto>.SuccessAsync(result);
                }
                var items = _mapper.Map<BcmCmpCrisisEventManagementPlanDto>(item);
                return await Result<BcmCmpCrisisEventManagementPlanDto?>.FailAsync($"failed delete , message: {items}");
            }
            catch (Exception exp)
            {


                return await Result<BcmCmpCrisisEventManagementPlanDto>.FailAsync($"EXP in Remove at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public async Task<IResult<BcmCmpCrisisEventManagementPlanEditDto>> Update(BcmCmpCrisisEventManagementPlanEditDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmCmpCrisisEventManagementPlanEditDto>.FailAsync($"faild Edit,{entity}"); ;

            try
            {
                var id = entity.Id;
                var item = await _repositoryManager.BcmCmpCrisisEventManagementPlanRepository.GetById(id);
                if (item == null) return await Result<BcmCmpCrisisEventManagementPlanEditDto>.FailAsync($"faild Edit By{id}"); ;

                _mapper.Map(entity, item);
                item.ModifiedOn = DateTime.UtcNow;
                item.ModifiedBy = session.UserId;

                _repositoryManager.BcmCmpCrisisEventManagementPlanRepository.Update(item);

                await _repositoryManager.UnitOfWork.CompleteAsync(cancellationToken);
                var resit = _mapper.Map<BcmCmpCrisisEventManagementPlanEditDto>(item);
                return await Result<BcmCmpCrisisEventManagementPlanEditDto>.SuccessAsync(resit);

            }
            catch (Exception exc)
            {
                return await Result<BcmCmpCrisisEventManagementPlanEditDto>.FailAsync($"{exc.Message} ");
            }
        }
    }
}
