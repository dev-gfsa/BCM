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
    public class BcmCrLikelyHoodLookUpService : GenericQueryService<BcmCrLikelyHoodLookUp, BcmCrLikelyHoodLookUpDto, BcmCrLikelyHoodLookUp>, IBcmCrLikelyHoodLookUpService //BcmCrLikelyHoodLookUp 
    {
        private readonly IBCMCRRepositoryManager _bCMCrLikeHLookRepositoryManager;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;
        public BcmCrLikelyHoodLookUpService(IQueryRepository<BcmCrLikelyHoodLookUp> queryRepository, IBCMCRRepositoryManager crLikeHLookRepositoryManager, IMapper mapper, ISessionHelper session) : base(queryRepository, mapper)
        {
            _bCMCrLikeHLookRepositoryManager = crLikeHLookRepositoryManager;
            _mapper = mapper;
            this.session = session;
        }
        public async Task<IResult<BcmCrLikelyHoodLookUpAddDto>> Add(BcmCrLikelyHoodLookUpAddDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmCrLikelyHoodLookUpAddDto>.FailAsync($"Error in Add of: {GetType()}, the passed entity is NULL !!!.");

            try
            {
                var item = _mapper.Map<BcmCrLikelyHoodLookUp>(entity);

                item.CreatedBy = session.UserId;
                item.CreatedOn = DateTime.UtcNow;

                var newEntity = await _bCMCrLikeHLookRepositoryManager.BcmCrLikelyHoodLookUpRepository.AddAndReturn(item);

                await _bCMCrLikeHLookRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                var entityMap = _mapper.Map<BcmCrLikelyHoodLookUpAddDto>(newEntity);


                return await Result<BcmCrLikelyHoodLookUpAddDto>.SuccessAsync(entityMap, "item added successfully");
            }
            catch (Exception exc)
            {

                return await Result<BcmCrLikelyHoodLookUpAddDto>.FailAsync($"EXP in {GetType()}, Meesage: {exc.Message}");
            }

        }

        public async Task<IResult<BcmCrLikelyHoodLookUpEditDto>> Update(BcmCrLikelyHoodLookUpEditDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmCrLikelyHoodLookUpEditDto>.FailAsync($"Error in {GetType()} : the passed entity IS NULL.");

            var item = await _bCMCrLikeHLookRepositoryManager.BcmCrLikelyHoodLookUpRepository.GetById(entity.Id);

            if (item == null) return await Result<BcmCrLikelyHoodLookUpEditDto>.FailAsync($"--- there is no Data with this id: {entity.Id}---");

            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _mapper.Map(entity, item);

            _bCMCrLikeHLookRepositoryManager.BcmCrLikelyHoodLookUpRepository.Update(item);

            try
            {
                await _bCMCrLikeHLookRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmCrLikelyHoodLookUpEditDto>.SuccessAsync(_mapper.Map<BcmCrLikelyHoodLookUpEditDto>(item), "Item updated successfully");
            }
            catch (Exception exp)
            {
                Console.WriteLine($"EXP in Update at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
                return await Result<BcmCrLikelyHoodLookUpEditDto>.FailAsync($"EXP in Update at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            var item = await _bCMCrLikeHLookRepositoryManager.BcmCrLikelyHoodLookUpRepository.GetById(Id);
            if (item == null) return Result<BcmCrLikelyHoodLookUpDto>.Fail($"--- there is no Data with this id: {Id}---");
            item.IsDeleted = true;
            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _bCMCrLikeHLookRepositoryManager.BcmCrLikelyHoodLookUpRepository.Update(item);
            try
            {
                await _bCMCrLikeHLookRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmCrLikelyHoodLookUpDto>.SuccessAsync(_mapper.Map<BcmCrLikelyHoodLookUpDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmCrLikelyHoodLookUpDto>.FailAsync($"EXP in Remove at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }


        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            var item = await _bCMCrLikeHLookRepositoryManager.BcmCrLikelyHoodLookUpRepository.GetById(Id);
            if (item == null) return Result<BcmCrLikelyHoodLookUpDto>.Fail($"--- there is no Data with this id: {Id}---");

            item.IsDeleted = true;
            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _bCMCrLikeHLookRepositoryManager.BcmCrLikelyHoodLookUpRepository.Update(item);
            try
            {
                await _bCMCrLikeHLookRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmCrLikelyHoodLookUpDto>.SuccessAsync(_mapper.Map<BcmCrLikelyHoodLookUpDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmCrLikelyHoodLookUpDto>.FailAsync($"EXP in Remove at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }
    }
}
