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
    public class BcmCommitteeMeetingTopicService : GenericQueryService<BcmCommitteeMeetingTopic, BcmCommitteeMeetingTopicDto, BcmCommitteeMeetingTopic>, IBcmCommitteeMeetingTopicService //CommitteeMeetingTopic 
    {
        private readonly IBCMFrameworkRepositoryManager _bCMFrameworkRepositoryManager;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;
        public BcmCommitteeMeetingTopicService(IQueryRepository<BcmCommitteeMeetingTopic> queryRepository, IBCMFrameworkRepositoryManager frameworkRepositoryManager, IMapper mapper, ISessionHelper session) : base(queryRepository, mapper)
        {
            _bCMFrameworkRepositoryManager = frameworkRepositoryManager;
            _mapper = mapper;
            this.session = session;
        }
        public async Task<IResult<BcmCommitteeMeetingTopicAddDto>> Add(BcmCommitteeMeetingTopicAddDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmCommitteeMeetingTopicAddDto>.FailAsync($"Error in Add of: {GetType()}, the passed entity is NULL !!!.");

            try
            {
                var item = _mapper.Map<BcmCommitteeMeetingTopic>(entity);

                item.CreatedBy = session.UserId;
                item.CreatedOn = DateTime.UtcNow;

                var newEntity = await _bCMFrameworkRepositoryManager.BcmCommitteeMeetingTopicRepository.AddAndReturn(item);

                await _bCMFrameworkRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                var entityMap = _mapper.Map<BcmCommitteeMeetingTopicAddDto>(newEntity);


                return await Result<BcmCommitteeMeetingTopicAddDto>.SuccessAsync(entityMap, "item added successfully");
            }
            catch (Exception exc)
            {

                return await Result<BcmCommitteeMeetingTopicAddDto>.FailAsync($"EXP in {GetType()}, Meesage: {exc.Message}");
            }

        }

        public async Task<IResult<BcmCommitteeMeetingTopicEditDto>> Update(BcmCommitteeMeetingTopicEditDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmCommitteeMeetingTopicEditDto>.FailAsync($"Error in {GetType()} : the passed entity IS NULL.");

            var item = await _bCMFrameworkRepositoryManager.BcmCommitteeMeetingTopicRepository.GetById(entity.Id);

            if (item == null) return await Result<BcmCommitteeMeetingTopicEditDto>.FailAsync($"--- there is no Data with this id: {entity.Id}---");

            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _mapper.Map(entity, item);

            _bCMFrameworkRepositoryManager.BcmCommitteeMeetingTopicRepository.Update(item);

            try
            {
                await _bCMFrameworkRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmCommitteeMeetingTopicEditDto>.SuccessAsync(_mapper.Map<BcmCommitteeMeetingTopicEditDto>(item), "Item updated successfully");
            }
            catch (Exception exp)
            {
                Console.WriteLine($"EXP in Update at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
                return await Result<BcmCommitteeMeetingTopicEditDto>.FailAsync($"EXP in Update at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            var item = await _bCMFrameworkRepositoryManager.BcmCommitteeMeetingTopicRepository.GetById(Id);
            if (item == null) return Result<BcmCommitteeMeetingTopicDto>.Fail($"--- there is no Data with this id: {Id}---");
            item.IsDeleted = true;
            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _bCMFrameworkRepositoryManager.BcmCommitteeMeetingTopicRepository.Update(item);
            try
            {
                await _bCMFrameworkRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmCommitteeMeetingTopicDto>.SuccessAsync(_mapper.Map<BcmCommitteeMeetingTopicDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmCommitteeMeetingTopicDto>.FailAsync($"EXP in Remove at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            var item = await _bCMFrameworkRepositoryManager.BcmCommitteeMeetingTopicRepository.GetById(Id);
            if (item == null) return Result<BcmCommitteeMeetingTopicDto>.Fail($"--- there is no Data with this id: {Id}---");

            item.IsDeleted = true;
            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _bCMFrameworkRepositoryManager.BcmCommitteeMeetingTopicRepository.Update(item);
            try
            {
                await _bCMFrameworkRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmCommitteeMeetingTopicDto>.SuccessAsync(_mapper.Map<BcmCommitteeMeetingTopicDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmCommitteeMeetingTopicDto>.FailAsync($"EXP in Remove at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }
    }
}
