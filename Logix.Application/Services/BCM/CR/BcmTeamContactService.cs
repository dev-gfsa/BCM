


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

    public class BcmTeamContactService : GenericQueryService<BcmTeamContact, BcmTeamContactDto, BcmTeamContactVw>, IBcmTeamContactService //BcmTeamContact <AccAccount, AccAccountDto, AccAccountsVw>, IAccAccountService
    {
        private readonly IBCMCRRepositoryManager _bcmTeamContactRepositoryManager;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;
        public BcmTeamContactService(IQueryRepository<BcmTeamContact> queryRepository, IBCMCRRepositoryManager teamContactRepositoryManager, IMapper mapper, ISessionHelper session) : base(queryRepository, mapper)
        {
            _bcmTeamContactRepositoryManager = teamContactRepositoryManager;
            _mapper = mapper;
            this.session = session;
        }
        public async Task<IResult<BcmTeamContactAddDto>> Add(BcmTeamContactAddDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmTeamContactAddDto>.FailAsync($"Error in Add of: {GetType()}, the passed entity is NULL !!!.");

            try
            {
                // var test = await _bcmTeamContactRepositoryManager.BcmTeamContactRepository.GetAllFromView(x=>x.IsDeleted==false);
                var item = _mapper.Map<BcmTeamContact>(entity);

                item.CreatedBy = session.UserId;
                item.CreatedOn = DateTime.UtcNow;
                item.ModifiedOn = DateTime.UtcNow;

                var newEntity = await _bcmTeamContactRepositoryManager.BcmTeamContactRepository.AddAndReturn(item);

                await _bcmTeamContactRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                var entityMap = _mapper.Map<BcmTeamContactAddDto>(newEntity);


                return await Result<BcmTeamContactAddDto>.SuccessAsync(entityMap, "item added successfully");
            }
            catch (Exception exc)
            {

                return await Result<BcmTeamContactAddDto>.FailAsync($"EXP in {GetType()}, Meesage: {exc.Message}");
            }
        }


        public async Task<IResult<BcmTeamContactEditDto>> Update(BcmTeamContactEditDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmTeamContactEditDto>.FailAsync($"Error in {GetType()} : the passed entity IS NULL.");

            var item = await _bcmTeamContactRepositoryManager.BcmTeamContactRepository.GetById(entity.Id);

            if (item == null) return await Result<BcmTeamContactEditDto>.FailAsync($"--- there is no Data with this id: {entity.Id}---");

            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _mapper.Map(entity, item);

            _bcmTeamContactRepositoryManager.BcmTeamContactRepository.Update(item);

            try
            {
                await _bcmTeamContactRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmTeamContactEditDto>.SuccessAsync(_mapper.Map<BcmTeamContactEditDto>(item), "Item updated successfully");
            }
            catch (Exception exp)
            {
                Console.WriteLine($"EXP in Update at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
                return await Result<BcmTeamContactEditDto>.FailAsync($"EXP in Update at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            var item = await _bcmTeamContactRepositoryManager.BcmTeamContactRepository.GetById(Id);
            if (item == null) return Result<BcmTeamContactDto>.Fail($"--- there is no Data with this id: {Id}---");
            item.IsDeleted = true;
            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _bcmTeamContactRepositoryManager.BcmTeamContactRepository.Update(item);
            try
            {
                await _bcmTeamContactRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmTeamContactDto>.SuccessAsync(_mapper.Map<BcmTeamContactDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmTeamContactDto>.FailAsync($"EXP in Remove at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }


        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            var item = await _bcmTeamContactRepositoryManager.BcmTeamContactRepository.GetById(Id);
            if (item == null) return Result<BcmTeamContactDto>.Fail($"--- there is no Data with this id: {Id}---");

            item.IsDeleted = true;
            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _bcmTeamContactRepositoryManager.BcmTeamContactRepository.Update(item);
            try
            {
                await _bcmTeamContactRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmTeamContactDto>.SuccessAsync(_mapper.Map<BcmTeamContactDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmTeamContactDto>.FailAsync($"EXP in Remove at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }


        public async Task<IResult> UpdateParentId(long Id, CancellationToken cancellationToken = default)
        {
            var item = await _bcmTeamContactRepositoryManager.BcmTeamContactRepository.GetById(Id);
            if (item == null) return Result<BcmTeamContactDto>.Fail($"--- there is no Data with this id: {Id}---");
            item.IsDeleted = false;
            item.BcmteamId = item.Id;
            _bcmTeamContactRepositoryManager.BcmTeamContactRepository.Update(item);
            try
            {
                await _bcmTeamContactRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmTeamContactDto>.SuccessAsync(_mapper.Map<BcmTeamContactDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmTeamContactDto>.FailAsync($"EXP in Remove at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

    }


}

