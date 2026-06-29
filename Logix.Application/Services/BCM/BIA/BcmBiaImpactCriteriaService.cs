using AutoMapper;
using Logix.Application.Common;
using Logix.Application.DTOs.BCM.BIA;
using Logix.Application.Interfaces.IRepositories;
using Logix.Application.Interfaces.IRepositories.BCM;
using Logix.Application.Interfaces.IServices.BCM.BIA;
using Logix.Application.Wrapper;
using Logix.Domain.BCM.BIA;

namespace Logix.Application.Services.BCM.BIA
{
    public class BcmBiaImpactCriteriaService : GenericQueryService<BcmBiaImpactCriteria, BcmBiaImpactCriteriaDto, BcmBiaImpactCriteria>, IBcmBiaImpactCriteriaService //BiaImpactCriteria 
    {
        private readonly IBCMBIARepositoryManager _bCMBIARepositoryManager;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;
        public BcmBiaImpactCriteriaService(IQueryRepository<BcmBiaImpactCriteria> queryRepository, IBCMBIARepositoryManager BIARepositoryManager, IMapper mapper, ISessionHelper session) : base(queryRepository, mapper)
        {
            _bCMBIARepositoryManager = BIARepositoryManager;
            _mapper = mapper;
            this.session = session;
        }
        public async Task<IResult<BcmBiaImpactCriteriaAddDto>> Add(BcmBiaImpactCriteriaAddDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmBiaImpactCriteriaAddDto>.FailAsync($"Error in Add of: {GetType()}, the passed entity is NULL !!!.");

            try
            {
                var item = _mapper.Map<BcmBiaImpactCriteria>(entity);

                item.CreatedBy = session.UserId;
                item.CreatedOn = DateTime.UtcNow;

                var newEntity = await _bCMBIARepositoryManager.BcmBiaImpactCriteriaRepository.AddAndReturn(item);

                await _bCMBIARepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                var entityMap = _mapper.Map<BcmBiaImpactCriteriaAddDto>(newEntity);


                return await Result<BcmBiaImpactCriteriaAddDto>.SuccessAsync(entityMap, "item added successfully");
            }
            catch (Exception exc)
            {

                return await Result<BcmBiaImpactCriteriaAddDto>.FailAsync($"EXP in {GetType()}, Meesage: {exc.Message}");
            }

        }

        public async Task<IResult<BcmBiaImpactCriteriaEditDto>> Update(BcmBiaImpactCriteriaEditDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmBiaImpactCriteriaEditDto>.FailAsync($"Error in {GetType()} : the passed entity IS NULL.");

            var item = await _bCMBIARepositoryManager.BcmBiaImpactCriteriaRepository.GetById(entity.Id);

            if (item == null) return await Result<BcmBiaImpactCriteriaEditDto>.FailAsync($"--- there is no Data with this id: {entity.Id}---");

            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _mapper.Map(entity, item);

            _bCMBIARepositoryManager.BcmBiaImpactCriteriaRepository.Update(item);

            try
            {
                await _bCMBIARepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmBiaImpactCriteriaEditDto>.SuccessAsync(_mapper.Map<BcmBiaImpactCriteriaEditDto>(item), "Item updated successfully");
            }
            catch (Exception exp)
            {
                Console.WriteLine($"EXP in Update at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
                return await Result<BcmBiaImpactCriteriaEditDto>.FailAsync($"EXP in Update at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            var item = await _bCMBIARepositoryManager.BcmBiaImpactCriteriaRepository.GetById(Id);
            if (item == null) return Result<BcmBiaImpactCriteriaDto>.Fail($"--- there is no Data with this id: {Id}---");
            item.IsDeleted = true;
            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _bCMBIARepositoryManager.BcmBiaImpactCriteriaRepository.Update(item);
            try
            {
                await _bCMBIARepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmBiaImpactCriteriaDto>.SuccessAsync(_mapper.Map<BcmBiaImpactCriteriaDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmBiaImpactCriteriaDto>.FailAsync($"EXP in Remove at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            var item = await _bCMBIARepositoryManager.BcmBiaImpactCriteriaRepository.GetById(Id);
            if (item == null) return Result<BcmBiaImpactCriteriaDto>.Fail($"--- there is no Data with this id: {Id}---");

            item.IsDeleted = true;
            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _bCMBIARepositoryManager.BcmBiaImpactCriteriaRepository.Update(item);
            try
            {
                await _bCMBIARepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmBiaImpactCriteriaDto>.SuccessAsync(_mapper.Map<BcmBiaImpactCriteriaDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmBiaImpactCriteriaDto>.FailAsync($"EXP in Remove at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }
    }
}
