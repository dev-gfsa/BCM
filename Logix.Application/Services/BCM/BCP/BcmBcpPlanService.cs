using AutoMapper;
using Logix.Application.Common;
using Logix.Application.DTOs.BCM.BCP;
using Logix.Application.Interfaces.IRepositories;
using Logix.Application.Interfaces.IRepositories.BCM;
using Logix.Application.Interfaces.IServices.BCM.BCP;
using Logix.Application.Wrapper;
using Logix.Domain.BCM.BCP;

namespace Logix.Application.Services.BCM.BCP
{
    public class BcmBcpPlanService : GenericQueryService<BcmBcpPlan, BcmBcpPlanDto, BcmBcpPlan>, IBcmBcpPlanService //BcpPlan 
    {
        private readonly IBCMBCPRepositoryManager _bCMBCPRepositoryManager;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;
        public BcmBcpPlanService(IQueryRepository<BcmBcpPlan> queryRepository, IBCMBCPRepositoryManager BCPRepositoryManager, IMapper mapper, ISessionHelper session) : base(queryRepository, mapper)
        {
            _bCMBCPRepositoryManager = BCPRepositoryManager;
            _mapper = mapper;
            this.session = session;
        }
        public async Task<IResult<BcmBcpPlanAddDto>> Add(BcmBcpPlanAddDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmBcpPlanAddDto>.FailAsync($"Error in Add of: {GetType()}, the passed entity is NULL !!!.");

            try
            {
                var item = _mapper.Map<BcmBcpPlan>(entity);

                item.CreatedBy = session.UserId;
                item.CreatedOn = DateTime.UtcNow;

                var newEntity = await _bCMBCPRepositoryManager.BcmBcpPlanRepository.AddAndReturn(item);

                await _bCMBCPRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                var entityMap = _mapper.Map<BcmBcpPlanAddDto>(newEntity);


                return await Result<BcmBcpPlanAddDto>.SuccessAsync(entityMap, "item added successfully");
            }
            catch (Exception exc)
            {

                return await Result<BcmBcpPlanAddDto>.FailAsync($"EXP in {GetType()}, Message: {exc.Message}");
            }

        }

        public async Task<IResult<BcmBcpPlanEditDto>> Update(BcmBcpPlanEditDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmBcpPlanEditDto>.FailAsync($"Error in {GetType()} : the passed entity IS NULL.");

            var item = await _bCMBCPRepositoryManager.BcmBcpPlanRepository.GetById(entity.Id);

            if (item == null) return await Result<BcmBcpPlanEditDto>.FailAsync($"--- there is no Data with this id: {entity.Id}---");

            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _mapper.Map(entity, item);

            _bCMBCPRepositoryManager.BcmBcpPlanRepository.Update(item);

            try
            {
                await _bCMBCPRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmBcpPlanEditDto>.SuccessAsync(_mapper.Map<BcmBcpPlanEditDto>(item), "Item updated successfully");
            }
            catch (Exception exp)
            {
                Console.WriteLine($"EXP in Update at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
                return await Result<BcmBcpPlanEditDto>.FailAsync($"EXP in Update at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            var item = await _bCMBCPRepositoryManager.BcmBcpPlanRepository.GetById(Id);
            if (item == null) return Result<BcmBcpPlanDto>.Fail($"--- there is no Data with this id: {Id}---");
            item.IsDeleted = true;
            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _bCMBCPRepositoryManager.BcmBcpPlanRepository.Update(item);
            try
            {
                await _bCMBCPRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmBcpPlanDto>.SuccessAsync(_mapper.Map<BcmBcpPlanDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmBcpPlanDto>.FailAsync($"EXP in Remove at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            var item = await _bCMBCPRepositoryManager.BcmBcpPlanRepository.GetById(Id);
            if (item == null) return Result<BcmBcpPlanDto>.Fail($"--- there is no Data with this id: {Id}---");

            item.IsDeleted = true;
            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _bCMBCPRepositoryManager.BcmBcpPlanRepository.Update(item);
            try
            {
                await _bCMBCPRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmBcpPlanDto>.SuccessAsync(_mapper.Map<BcmBcpPlanDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmBcpPlanDto>.FailAsync($"EXP in Remove at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }
    }
}
