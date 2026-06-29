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
    public class BcmCommitteeMeetingResolutionService : GenericQueryService<BcmCommitteeMeetingResolution, BcmCommitteeMeetingResolutionDto, BcmCommitteeMeetingResolution>, IBcmCommitteeMeetingResolutionService //CommitteeMeetingResolution 
    {
        private readonly IBCMFrameworkRepositoryManager _bCMFrameworkRepositoryManager;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;
        public BcmCommitteeMeetingResolutionService(IQueryRepository<BcmCommitteeMeetingResolution> queryRepository, IBCMFrameworkRepositoryManager frameworkRepositoryManager, IMapper mapper, ISessionHelper session) : base(queryRepository, mapper)
        {
            _bCMFrameworkRepositoryManager = frameworkRepositoryManager;
            _mapper = mapper;
            this.session = session;
        }
        public async Task<IResult<BcmCommitteeMeetingResolutionAddDto>> Add(BcmCommitteeMeetingResolutionAddDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmCommitteeMeetingResolutionAddDto>.FailAsync($"Error in Add of: {GetType()}, the passed entity is NULL !!!.");

            try
            {
                var item = _mapper.Map<BcmCommitteeMeetingResolution>(entity);

                item.CreatedBy = session.UserId;
                item.CreatedOn = DateTime.UtcNow;

                var newEntity = await _bCMFrameworkRepositoryManager.BcmCommitteeMeetingResolutionRepository.AddAndReturn(item);

                await _bCMFrameworkRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                var entityMap = _mapper.Map<BcmCommitteeMeetingResolutionAddDto>(newEntity);


                return await Result<BcmCommitteeMeetingResolutionAddDto>.SuccessAsync(entityMap, "item added successfully");
            }
            catch (Exception exc)
            {

                return await Result<BcmCommitteeMeetingResolutionAddDto>.FailAsync($"EXP in {GetType()}, Meesage: {exc.Message}");
            }

        }

        public async Task<IResult<BcmCommitteeMeetingResolutionEditDto>> Update(BcmCommitteeMeetingResolutionEditDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmCommitteeMeetingResolutionEditDto>.FailAsync($"Error in {GetType()} : the passed entity IS NULL.");

            var item = await _bCMFrameworkRepositoryManager.BcmCommitteeMeetingResolutionRepository.GetById(entity.Id);

            if (item == null) return await Result<BcmCommitteeMeetingResolutionEditDto>.FailAsync($"--- there is no Data with this id: {entity.Id}---");

            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _mapper.Map(entity, item);

            _bCMFrameworkRepositoryManager.BcmCommitteeMeetingResolutionRepository.Update(item);

            try
            {
                await _bCMFrameworkRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmCommitteeMeetingResolutionEditDto>.SuccessAsync(_mapper.Map<BcmCommitteeMeetingResolutionEditDto>(item), "Item updated successfully");
            }
            catch (Exception exp)
            {
                Console.WriteLine($"EXP in Update at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
                return await Result<BcmCommitteeMeetingResolutionEditDto>.FailAsync($"EXP in Update at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            var item = await _bCMFrameworkRepositoryManager.BcmCommitteeMeetingResolutionRepository.GetById(Id);
            if (item == null) return Result<BcmCommitteeMeetingResolutionDto>.Fail($"--- there is no Data with this id: {Id}---");
            item.IsDeleted = true;
            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _bCMFrameworkRepositoryManager.BcmCommitteeMeetingResolutionRepository.Update(item);
            try
            {
                await _bCMFrameworkRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmCommitteeMeetingResolutionDto>.SuccessAsync(_mapper.Map<BcmCommitteeMeetingResolutionDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmCommitteeMeetingResolutionDto>.FailAsync($"EXP in Remove at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            var item = await _bCMFrameworkRepositoryManager.BcmCommitteeMeetingResolutionRepository.GetById(Id);
            if (item == null) return Result<BcmCommitteeMeetingResolutionDto>.Fail($"--- there is no Data with this id: {Id}---");

            item.IsDeleted = true;
            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _bCMFrameworkRepositoryManager.BcmCommitteeMeetingResolutionRepository.Update(item);
            try
            {
                await _bCMFrameworkRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmCommitteeMeetingResolutionDto>.SuccessAsync(_mapper.Map<BcmCommitteeMeetingResolutionDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmCommitteeMeetingResolutionDto>.FailAsync($"EXP in Remove at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }
    }
}
