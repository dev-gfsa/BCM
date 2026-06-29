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

    public class BcmTeamMemberService : GenericQueryService<BcmTeamMember, BcmTeamMemberDto, BcmTeamMemberVw>, IBcmTeamMemberService //BcmTeamMember <AccAccount, AccAccountDto, AccAccountsVw>, IAccAccountService
    {
        private readonly IBCMCRRepositoryManager _bcmTeamMemRepositoryManager;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;
        public BcmTeamMemberService(IQueryRepository<BcmTeamMember> queryRepository, IBCMCRRepositoryManager teamMemRepositoryManager, IMapper mapper, ISessionHelper session) : base(queryRepository, mapper)
        {
            _bcmTeamMemRepositoryManager = teamMemRepositoryManager;
            _mapper = mapper;
            this.session = session;
        }
        public async Task<IResult<BcmTeamMemberAddDto>> Add(BcmTeamMemberAddDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmTeamMemberAddDto>.FailAsync($"Error in Add of: {GetType()}, the passed entity is NULL !!!.");

            try
            {
                // var test = await _bcmTeamMemRepositoryManager.BcmTeamMemberRepository.GetAllFromView(x=>x.IsDeleted==false);
                var item = _mapper.Map<BcmTeamMember>(entity);

                item.CreatedBy = session.UserId;
                item.CreatedOn = DateTime.UtcNow;
                item.ModifiedOn = DateTime.UtcNow;

                var newEntity = await _bcmTeamMemRepositoryManager.BcmTeamMemberRepository.AddAndReturn(item);

                await _bcmTeamMemRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                var entityMap = _mapper.Map<BcmTeamMemberAddDto>(newEntity);


                return await Result<BcmTeamMemberAddDto>.SuccessAsync(entityMap, "item added successfully");
            }
            catch (Exception exc)
            {

                return await Result<BcmTeamMemberAddDto>.FailAsync($"EXP in {GetType()}, Meesage: {exc.Message}");
            }
        }


        public async Task<IResult<BcmTeamMemberEditDto>> Update(BcmTeamMemberEditDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmTeamMemberEditDto>.FailAsync($"Error in {GetType()} : the passed entity IS NULL.");

            var item = await _bcmTeamMemRepositoryManager.BcmTeamMemberRepository.GetById(entity.Id);

            if (item == null) return await Result<BcmTeamMemberEditDto>.FailAsync($"--- there is no Data with this id: {entity.Id}---");

            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _mapper.Map(entity, item);

            _bcmTeamMemRepositoryManager.BcmTeamMemberRepository.Update(item);

            try
            {
                await _bcmTeamMemRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmTeamMemberEditDto>.SuccessAsync(_mapper.Map<BcmTeamMemberEditDto>(item), "Item updated successfully");
            }
            catch (Exception exp)
            {
                Console.WriteLine($"EXP in Update at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
                return await Result<BcmTeamMemberEditDto>.FailAsync($"EXP in Update at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            var item = await _bcmTeamMemRepositoryManager.BcmTeamMemberRepository.GetById(Id);
            if (item == null) return Result<BcmTeamMemberDto>.Fail($"--- there is no Data with this id: {Id}---");
            item.IsDeleted = true;
            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _bcmTeamMemRepositoryManager.BcmTeamMemberRepository.Update(item);
            try
            {
                await _bcmTeamMemRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmTeamMemberDto>.SuccessAsync(_mapper.Map<BcmTeamMemberDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmTeamMemberDto>.FailAsync($"EXP in Remove at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }


        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            var item = await _bcmTeamMemRepositoryManager.BcmTeamMemberRepository.GetById(Id);
            if (item == null) return Result<BcmTeamMemberDto>.Fail($"--- there is no Data with this id: {Id}---");

            item.IsDeleted = true;
            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _bcmTeamMemRepositoryManager.BcmTeamMemberRepository.Update(item);
            try
            {
                await _bcmTeamMemRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmTeamMemberDto>.SuccessAsync(_mapper.Map<BcmTeamMemberDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmTeamMemberDto>.FailAsync($"EXP in Remove at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }


        public async Task<IResult> UpdateParentId(long Id, CancellationToken cancellationToken = default)
        {
            var item = await _bcmTeamMemRepositoryManager.BcmTeamMemberRepository.GetById(Id);
            if (item == null) return Result<BcmTeamMemberDto>.Fail($"--- there is no Data with this id: {Id}---");
            item.IsDeleted = false;
            item.MemberId = item.Id;
            _bcmTeamMemRepositoryManager.BcmTeamMemberRepository.Update(item);
            try
            {
                await _bcmTeamMemRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmTeamMemberDto>.SuccessAsync(_mapper.Map<BcmTeamMemberDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmTeamMemberDto>.FailAsync($"EXP in Remove at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

    }


}
