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
    public class BcmCmpCrisisManagementPlanService : GenericQueryService<BcmCmpCrisisManagementPlan, BcmCmpCrisisManagementPlanDto, BcmCmpCrisisManagementPlanVw>, IBcmCmpCrisisManagementPlanService

    {
        private readonly IBCMCrisesRepositoryManager _repositoryManager;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;
        public BcmCmpCrisisManagementPlanService(IQueryRepository<BcmCmpCrisisManagementPlan> queryRepository, IMapper mapper, IBCMCrisesRepositoryManager bCMCrisesRepositoryManager, ISessionHelper session) : base(queryRepository, mapper)
        {
            this._repositoryManager = bCMCrisesRepositoryManager;
            this._mapper = mapper;
            this.session = session;
        }

        public async Task<IResult<BcmCmpCrisisManagementPlanAddDto>> Add(BcmCmpCrisisManagementPlanAddDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmCmpCrisisManagementPlanAddDto>.FailAsync($"faild Add,{entity}"); ;

            try
            {
                var item = _mapper.Map<BcmCmpCrisisManagementPlan>(entity);
                item.CreatedOn = DateTime.Now;
                item.CreatedBy = session.UserId;
                item.IsDeleted = false;
                var don = await _repositoryManager.BcmCmpCrisisManagementPlanRepository.AddAndReturn(item);
                await _repositoryManager.UnitOfWork.CompleteAsync(cancellationToken);
                var result = _mapper.Map<BcmCmpCrisisManagementPlanAddDto>(don);

                return await Result<BcmCmpCrisisManagementPlanAddDto>.SuccessAsync(result);


            }
            catch (Exception exc)
            {

                return await Result<BcmCmpCrisisManagementPlanAddDto>.FailAsync($"EXP in {this.GetType()}, Meesage: {exc.Message}");
            }
        }

        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            try
            {


                var item = await _repositoryManager.BcmCmpCrisisManagementPlanRepository.GetById(Id);
                if (item != null)
                {

                    item.IsDeleted = true;
                    _repositoryManager.BcmCmpCrisisManagementPlanRepository.Update(item);
                    await _repositoryManager.UnitOfWork.CompleteAsync(cancellationToken);
                    var result = _mapper.Map<BcmCmpCrisisManagementPlanDto>(item);
                    return await Result<BcmCmpCrisisManagementPlanDto>.SuccessAsync(result);
                }
                var items = _mapper.Map<BcmCmpCrisisManagementPlanDto>(item);
                return await Result<BcmCmpCrisisManagementPlanDto?>.FailAsync($"faild delet , massge: {items}");
            }
            catch (Exception exp)
            {


                return await Result<BcmCmpCrisisManagementPlanDto>.FailAsync($"EXP in Remove at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public async Task<IResult<BcmCmpCrisisManagementPlanEditDto>> Update(BcmCmpCrisisManagementPlanEditDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmCmpCrisisManagementPlanEditDto>.FailAsync($"faild Edit,{entity}"); ;

            try
            {
                var id = entity.Id;
                var item = await _repositoryManager.BcmCmpCrisisManagementPlanRepository.GetById(id);
                if (item == null) return await Result<BcmCmpCrisisManagementPlanEditDto>.FailAsync($"faild Edit By{id}"); ;

                _mapper.Map(entity, item);
                item.ModifiedOn = DateTime.UtcNow;
                item.ModifiedBy = session.UserId;

                _repositoryManager.BcmCmpCrisisManagementPlanRepository.Update(item);

                await _repositoryManager.UnitOfWork.CompleteAsync(cancellationToken);
                var resit = _mapper.Map<BcmCmpCrisisManagementPlanEditDto>(item);
                return await Result<BcmCmpCrisisManagementPlanEditDto>.SuccessAsync(resit);

            }
            catch (Exception exc)
            {
                return await Result<BcmCmpCrisisManagementPlanEditDto>.FailAsync($"{exc.Message} ");
            }

        }
    }
}
