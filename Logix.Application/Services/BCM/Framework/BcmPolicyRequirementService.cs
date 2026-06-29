using AutoMapper;
using Logix.Application.Common;
using Logix.Application.DTOs.BCM.Framework;
using Logix.Application.Interfaces.IRepositories;
using Logix.Application.Interfaces.IRepositories.BCM;
using Logix.Application.Interfaces.IServices.BCM.Framework;
using Logix.Application.Wrapper;
using Logix.Domain.BCM.Framework;

namespace Logix.Application.Services.BCM.Framework
{
    public class BcmPolicyRequirementService : GenericQueryService<BcmPolicyRequirement, BcmPolicyRequirementDto, BcmPolicyRequirement>, IBcmPolicyRequirementService //PolicyRequirement 
    {
        private readonly IBCMFrameworkRepositoryManager _bCMFrameworkRepositoryManager;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;
        public BcmPolicyRequirementService(IQueryRepository<BcmPolicyRequirement> queryRepository, IBCMFrameworkRepositoryManager frameworkRepositoryManager, IMapper mapper, ISessionHelper session) : base(queryRepository, mapper)
        {
            _bCMFrameworkRepositoryManager = frameworkRepositoryManager;
            _mapper = mapper;
            this.session = session;
        }
        public async Task<IResult<BcmPolicyRequirementAddDto>> Add(BcmPolicyRequirementAddDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmPolicyRequirementAddDto>.FailAsync($"Error in Add of: {GetType()}, the passed entity is NULL !!!.");

            try
            {
                var item = _mapper.Map<BcmPolicyRequirement>(entity);

                item.CreatedBy = session.UserId;
                item.CreatedOn = DateTime.UtcNow;

                var newEntity = await _bCMFrameworkRepositoryManager.BcmPolicyRequirementRepository.AddAndReturn(item);

                await _bCMFrameworkRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                var entityMap = _mapper.Map<BcmPolicyRequirementAddDto>(newEntity);


                return await Result<BcmPolicyRequirementAddDto>.SuccessAsync(entityMap, "item added successfully");
            }
            catch (Exception exc)
            {

                return await Result<BcmPolicyRequirementAddDto>.FailAsync($"EXP in {GetType()}, Meesage: {exc.Message}");
            }

        }

        public async Task<IResult<BcmPolicyRequirementEditDto>> Update(BcmPolicyRequirementEditDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmPolicyRequirementEditDto>.FailAsync($"Error in {GetType()} : the passed entity IS NULL.");

            var item = await _bCMFrameworkRepositoryManager.BcmPolicyRequirementRepository.GetById(entity.Id);

            if (item == null) return await Result<BcmPolicyRequirementEditDto>.FailAsync($"--- there is no Data with this id: {entity.Id}---");

            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _mapper.Map(entity, item);

            _bCMFrameworkRepositoryManager.BcmPolicyRequirementRepository.Update(item);

            try
            {
                await _bCMFrameworkRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmPolicyRequirementEditDto>.SuccessAsync(_mapper.Map<BcmPolicyRequirementEditDto>(item), "Item updated successfully");
            }
            catch (Exception exp)
            {
                Console.WriteLine($"EXP in Update at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
                return await Result<BcmPolicyRequirementEditDto>.FailAsync($"EXP in Update at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            var item = await _bCMFrameworkRepositoryManager.BcmPolicyRequirementRepository.GetById(Id);
            if (item == null) return Result<BcmPolicyRequirementDto>.Fail($"--- there is no Data with this id: {Id}---");
            item.IsDeleted = true;
            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _bCMFrameworkRepositoryManager.BcmPolicyRequirementRepository.Update(item);
            try
            {
                await _bCMFrameworkRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmPolicyRequirementDto>.SuccessAsync(_mapper.Map<BcmPolicyRequirementDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmPolicyRequirementDto>.FailAsync($"EXP in Remove at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            var item = await _bCMFrameworkRepositoryManager.BcmPolicyRequirementRepository.GetById(Id);
            if (item == null) return Result<BcmPolicyRequirementDto>.Fail($"--- there is no Data with this id: {Id}---");

            item.IsDeleted = true;
            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _bCMFrameworkRepositoryManager.BcmPolicyRequirementRepository.Update(item);
            try
            {
                await _bCMFrameworkRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmPolicyRequirementDto>.SuccessAsync(_mapper.Map<BcmPolicyRequirementDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmPolicyRequirementDto>.FailAsync($"EXP in Remove at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }
    }
}
