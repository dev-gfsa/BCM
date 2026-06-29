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
    public class BcmCommitteeMeetingMemberService : GenericQueryService<BcmCommitteeMeetingMember, BcmCommitteeMeetingMemberDto, BcmCommitteeMeetingMember>, IBcmCommitteeMeetingMemberService //CommitteeMeetingMember 
    {
        private readonly IBCMFrameworkRepositoryManager _bCMFrameworkRepositoryManager;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;
        public BcmCommitteeMeetingMemberService(IQueryRepository<BcmCommitteeMeetingMember> queryRepository, IBCMFrameworkRepositoryManager frameworkRepositoryManager, IMapper mapper, ISessionHelper session) : base(queryRepository, mapper)
        {
            _bCMFrameworkRepositoryManager = frameworkRepositoryManager;
            _mapper = mapper;
            this.session = session;
        }
        public async Task<IResult<BcmCommitteeMeetingMemberAddDto>> Add(BcmCommitteeMeetingMemberAddDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmCommitteeMeetingMemberAddDto>.FailAsync($"Error in Add of: {GetType()}, the passed entity is NULL !!!.");

            try
            {
                var item = _mapper.Map<BcmCommitteeMeetingMember>(entity);

                item.CreatedBy = session.UserId;
                item.CreatedOn = DateTime.UtcNow;

                var newEntity = await _bCMFrameworkRepositoryManager.BcmCommitteeMeetingMemberRepository.AddAndReturn(item);

                await _bCMFrameworkRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                var entityMap = _mapper.Map<BcmCommitteeMeetingMemberAddDto>(newEntity);


                return await Result<BcmCommitteeMeetingMemberAddDto>.SuccessAsync(entityMap, "item added successfully");
            }
            catch (Exception exc)
            {

                return await Result<BcmCommitteeMeetingMemberAddDto>.FailAsync($"EXP in {GetType()}, Meesage: {exc.Message}");
            }

        }

        public async Task<IResult<BcmCommitteeMeetingMemberEditDto>> Update(BcmCommitteeMeetingMemberEditDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmCommitteeMeetingMemberEditDto>.FailAsync($"Error in {GetType()} : the passed entity IS NULL.");

            var item = await _bCMFrameworkRepositoryManager.BcmCommitteeMeetingMemberRepository.GetById(entity.Id);

            if (item == null) return await Result<BcmCommitteeMeetingMemberEditDto>.FailAsync($"--- there is no Data with this id: {entity.Id}---");

            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _mapper.Map(entity, item);

            _bCMFrameworkRepositoryManager.BcmCommitteeMeetingMemberRepository.Update(item);

            try
            {
                await _bCMFrameworkRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmCommitteeMeetingMemberEditDto>.SuccessAsync(_mapper.Map<BcmCommitteeMeetingMemberEditDto>(item), "Item updated successfully");
            }
            catch (Exception exp)
            {
                Console.WriteLine($"EXP in Update at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
                return await Result<BcmCommitteeMeetingMemberEditDto>.FailAsync($"EXP in Update at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            var item = await _bCMFrameworkRepositoryManager.BcmCommitteeMeetingMemberRepository.GetById(Id);
            if (item == null) return Result<BcmCommitteeMeetingMemberDto>.Fail($"--- there is no Data with this id: {Id}---");
            item.IsDeleted = true;
            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _bCMFrameworkRepositoryManager.BcmCommitteeMeetingMemberRepository.Update(item);
            try
            {
                await _bCMFrameworkRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmCommitteeMeetingMemberDto>.SuccessAsync(_mapper.Map<BcmCommitteeMeetingMemberDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmCommitteeMeetingMemberDto>.FailAsync($"EXP in Remove at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            var item = await _bCMFrameworkRepositoryManager.BcmCommitteeMeetingMemberRepository.GetById(Id);
            if (item == null) return Result<BcmCommitteeMeetingMemberDto>.Fail($"--- there is no Data with this id: {Id}---");

            item.IsDeleted = true;
            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _bCMFrameworkRepositoryManager.BcmCommitteeMeetingMemberRepository.Update(item);
            try
            {
                await _bCMFrameworkRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmCommitteeMeetingMemberDto>.SuccessAsync(_mapper.Map<BcmCommitteeMeetingMemberDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmCommitteeMeetingMemberDto>.FailAsync($"EXP in Remove at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }
    }
}
