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
    public class BcmCmpRelatedComuncationPlanService : GenericQueryService<BcmCmpRelatedComuncationPlan, BcmCmpRelatedComuncationPlanDto, BcmCmpRelatedPlanVw>, IBcmCmpRelatedComuncationPlanService //BcmCmpRelatedComuncationPlan
    {
        private readonly IBCMCrisesRepositoryManager _criserepositoryManager;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;
        public BcmCmpRelatedComuncationPlanService(IQueryRepository<BcmCmpRelatedComuncationPlan> queryRepository, IBCMCrisesRepositoryManager crisesRepositoryManager, IMapper mapper, ISessionHelper session) : base(queryRepository, mapper)
        {
            this._criserepositoryManager = crisesRepositoryManager;
            this._mapper = mapper;
            this.session = session;
        }

        public async Task<IResult<BcmCmpRelatedComuncationPlanAddDto>> Add(BcmCmpRelatedComuncationPlanAddDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmCmpRelatedComuncationPlanAddDto>.FailAsync($"Error in Add of: {GetType()}, the passed entity is NULL !!!.");

            try
            {
                var item = _mapper.Map<BcmCmpRelatedComuncationPlan>(entity);

                item.CreatedBy = session.UserId;
                item.CreatedOn = DateTime.UtcNow;
                item.IsDeleted = false;

                var newEntity = await _criserepositoryManager.BcmCmpRelatedComuncationPlanRepository.AddAndReturn(item);

                await _criserepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                var entityMap = _mapper.Map<BcmCmpRelatedComuncationPlanAddDto>(newEntity);


                return await Result<BcmCmpRelatedComuncationPlanAddDto>.SuccessAsync(entityMap, "item added successfully");
            }
            catch (Exception exc)
            {

                return await Result<BcmCmpRelatedComuncationPlanAddDto>.FailAsync($"EXP in {GetType()}, Meesage: {exc.Message}");
            }
        }

        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            var item = await _criserepositoryManager.BcmCmpRelatedComuncationPlanRepository.GetById(Id);
            if (item != null)
            {
                item.IsDeleted = true;
                _criserepositoryManager.BcmCmpRelatedComuncationPlanRepository.Update(item);
                await _criserepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);
                var result = _mapper.Map<BcmCmpRelatedComuncationPlanDto>(item);
                return await Result<BcmCmpRelatedComuncationPlanDto>.SuccessAsync(result);
            }
            var items = _mapper.Map<BcmCmpRelatedComuncationPlanDto>(item);
            return await Result<BcmCmpRelatedComuncationPlanDto?>.FailAsync($"faild delet , massge: {items}");
        }

        public Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public async Task<IResult<BcmCmpRelatedComuncationPlanEditDto>> Update(BcmCmpRelatedComuncationPlanEditDto entity, CancellationToken cancellationToken = default)
        {

            if (entity == null) return await Result<BcmCmpRelatedComuncationPlanEditDto>.FailAsync($"Error in Edit of: {GetType()}, the passed entity is NULL !!!.");

            try
            {
                var id = entity.Id;
                var item = await _criserepositoryManager.BcmCmpRelatedComuncationPlanRepository.GetById(entity.Id);
                if (item == null) return await Result<BcmCmpRelatedComuncationPlanEditDto>.FailAsync($"Id {entity.Id}");


                _mapper.Map(entity, item);
                item.ModifiedOn = DateTime.UtcNow;
                item.ModifiedBy = session.UserId;
                _criserepositoryManager.BcmCmpRelatedComuncationPlanRepository.Update(item);
                await _criserepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);
                var result = _mapper.Map<BcmCmpRelatedComuncationPlanEditDto>(item);
                return await Result<BcmCmpRelatedComuncationPlanEditDto>.SuccessAsync(result);
            }
            catch (Exception ex)
            {
                return await Result<BcmCmpRelatedComuncationPlanEditDto>.FailAsync($"{ex.Message}");
            }
        }
    }
}
