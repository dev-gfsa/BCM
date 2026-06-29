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
    public class BcmCrThreatsPlanService : GenericQueryService<BcmCrThreatsPlan, BcmCrThreatsPlanDto, BcmCrThreatsPlansVw>, IBcmCrThreatsPlanService //BcmCrThreatsPlan 
    {
        private readonly IBCMCRRepositoryManager _bCMCrThreatsPlanRepositoryManager;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;
        public BcmCrThreatsPlanService(IQueryRepository<BcmCrThreatsPlan> queryRepository, IBCMCRRepositoryManager crThrPlanRepositoryManager, IMapper mapper, ISessionHelper session) : base(queryRepository, mapper)
        {
            _bCMCrThreatsPlanRepositoryManager = crThrPlanRepositoryManager;
            _mapper = mapper;
            this.session = session;
        }
        public async Task<IResult<BcmCrThreatsPlanAddDto>> Add(BcmCrThreatsPlanAddDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmCrThreatsPlanAddDto>.FailAsync($"Error in Add of: {GetType()}, the passed entity is NULL !!!.");

            try
            {
                var item = _mapper.Map<BcmCrThreatsPlan>(entity);

                item.CreatedBy = session.UserId;
                item.CreatedOn = DateTime.Now;

                item.IsDeleted = false;

                var newEntity = await _bCMCrThreatsPlanRepositoryManager.BcmCrThreatsPlanRepository.AddAndReturn(item);

                await _bCMCrThreatsPlanRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                var entityMap = _mapper.Map<BcmCrThreatsPlanAddDto>(newEntity);


                return await Result<BcmCrThreatsPlanAddDto>.SuccessAsync(entityMap, "item added successfully");
            }
            catch (Exception exc)
            {

                return await Result<BcmCrThreatsPlanAddDto>.FailAsync($"EXP in {GetType()}, Meesage: {exc.Message}");
            }

        }

        public async Task<IResult<BcmCrThreatsPlanEditDto>> Update(BcmCrThreatsPlanEditDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmCrThreatsPlanEditDto>.FailAsync($"Error in {GetType()} : the passed entity IS NULL.");

            var item = await _bCMCrThreatsPlanRepositoryManager.BcmCrThreatsPlanRepository.GetById(entity.Id);

            if (item == null) return await Result<BcmCrThreatsPlanEditDto>.FailAsync($"--- there is no Data with this id: {entity.Id}---");

            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _mapper.Map(entity, item);

            _bCMCrThreatsPlanRepositoryManager.BcmCrThreatsPlanRepository.Update(item);

            try
            {
                await _bCMCrThreatsPlanRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmCrThreatsPlanEditDto>.SuccessAsync(_mapper.Map<BcmCrThreatsPlanEditDto>(item), "Item updated successfully");
            }
            catch (Exception exp)
            {
                Console.WriteLine($"EXP in Update at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
                return await Result<BcmCrThreatsPlanEditDto>.FailAsync($"EXP in Update at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            var item = await _bCMCrThreatsPlanRepositoryManager.BcmCrThreatsPlanRepository.GetById(Id);
            if (item == null) return Result<BcmCrThreatsPlanDto>.Fail($"--- there is no Data with this id: {Id}---");
            item.IsDeleted = true;
            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _bCMCrThreatsPlanRepositoryManager.BcmCrThreatsPlanRepository.Update(item);
            try
            {
                await _bCMCrThreatsPlanRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmCrThreatsPlanDto>.SuccessAsync(_mapper.Map<BcmCrThreatsPlanDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmCrThreatsPlanDto>.FailAsync($"EXP in Remove at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }


        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            var item = await _bCMCrThreatsPlanRepositoryManager.BcmCrThreatsPlanRepository.GetById(Id);
            if (item == null) return Result<BcmCrThreatsPlanDto>.Fail($"--- there is no Data with this id: {Id}---");

            item.IsDeleted = true;
            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _bCMCrThreatsPlanRepositoryManager.BcmCrThreatsPlanRepository.Update(item);
            try
            {
                await _bCMCrThreatsPlanRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmCrThreatsPlanDto>.SuccessAsync(_mapper.Map<BcmCrThreatsPlanDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmCrThreatsPlanDto>.FailAsync($"EXP in Remove at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }
    }
}
