using AutoMapper;
using Logix.Application.Common;
using Logix.Application.DTOs.BCM.FRP;
using Logix.Application.Interfaces.IRepositories;
using Logix.Application.Interfaces.IRepositories.BCM;
using Logix.Application.Interfaces.IServices.BCM.FRP;
using Logix.Application.Wrapper;
using Logix.Domain.BCM.FRP;

namespace Logix.Application.Services.BCM.FRP
{
    public class BcmFrpInternalContactListService : GenericQueryService<BcmFrpInternalContactList, BcmFrpInternalContactListDto, BcmFrpInternalContactListVw>, IBcmFrpInternalContactListService //BcmFrpInternalContactList 
    {
        private readonly IBCMFRPRepositoryManager _bcmFRPRepositoryManager;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;
        public BcmFrpInternalContactListService(IQueryRepository<BcmFrpInternalContactList> queryRepository, IBCMFRPRepositoryManager frpRepositoryManager, IMapper mapper, ISessionHelper session) : base(queryRepository, mapper)
        {
            this._bcmFRPRepositoryManager = frpRepositoryManager;
            _mapper = mapper;
            this.session = session;
        }
        public async Task<IResult<BcmFrpInternalContactListDto>> Add(BcmFrpInternalContactListDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmFrpInternalContactListDto>.FailAsync($"Error in Add of: {GetType()}, the passed entity is NULL !!!.");

            try
            {
                var item = _mapper.Map<BcmFrpInternalContactList>(entity);

                item.CreatedBy = session.UserId;
                item.CreatedOn = DateTime.UtcNow;

                var newEntity = await _bcmFRPRepositoryManager.BcmFrpInternalContactListRepository.AddAndReturn(item);

                await _bcmFRPRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                var entityMap = _mapper.Map<BcmFrpInternalContactListDto>(newEntity);


                return await Result<BcmFrpInternalContactListDto>.SuccessAsync(entityMap, "item added successfully");
            }
            catch (Exception exc)
            {

                return await Result<BcmFrpInternalContactListDto>.FailAsync($"EXP in {GetType()}, Meesage: {exc.Message}");
            }

        }

        public async Task<IResult<BcmFrpInternalContactListEditDto>> Update(BcmFrpInternalContactListEditDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmFrpInternalContactListEditDto>.FailAsync($"Error in {GetType()} : the passed entity IS NULL.");

            var item = await _bcmFRPRepositoryManager.BcmFrpInternalContactListRepository.GetById(entity.Id);

            if (item == null) return await Result<BcmFrpInternalContactListEditDto>.FailAsync($"--- there is no Data with this id: {entity.Id}---");

            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _mapper.Map(entity, item);

            _bcmFRPRepositoryManager.BcmFrpInternalContactListRepository.Update(item);

            try
            {
                await _bcmFRPRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmFrpInternalContactListEditDto>.SuccessAsync(_mapper.Map<BcmFrpInternalContactListEditDto>(item), "Item updated successfully");
            }
            catch (Exception exp)
            {
                Console.WriteLine($"EXP in Update at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
                return await Result<BcmFrpInternalContactListEditDto>.FailAsync($"EXP in Update at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            var item = await _bcmFRPRepositoryManager.BcmFrpInternalContactListRepository.GetById(Id);
            if (item == null) return Result<BcmFrpInternalContactListDto>.Fail($"--- there is no Data with this id: {Id}---");
            item.IsDeleted = true;
            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _bcmFRPRepositoryManager.BcmFrpInternalContactListRepository.Update(item);
            try
            {
                await _bcmFRPRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmFrpInternalContactListDto>.SuccessAsync(_mapper.Map<BcmFrpInternalContactListDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmFrpInternalContactListDto>.FailAsync($"EXP in Remove at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }


        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            var item = await _bcmFRPRepositoryManager.BcmFrpInternalContactListRepository.GetById(Id);
            if (item == null) return Result<BcmFrpInternalContactListDto>.Fail($"--- there is no Data with this id: {Id}---");

            item.IsDeleted = true;
            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _bcmFRPRepositoryManager.BcmFrpInternalContactListRepository.Update(item);
            try
            {
                await _bcmFRPRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmFrpInternalContactListDto>.SuccessAsync(_mapper.Map<BcmFrpInternalContactListDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmFrpInternalContactListDto>.FailAsync($"EXP in Remove at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }
    }
}
