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


    public class BcmCrImpactsLookUpService : GenericQueryService<BcmCrImpactsLookUp, BcmCrImpactsLookUpDto, BcmCrImpactsLookUp>, IBcmCrImpactsLookUpService //BcmCrImpactsLookUp 
    {
        private readonly IBCMCRRepositoryManager _bCMCrImpLookRepositoryManager;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;
        public BcmCrImpactsLookUpService(IQueryRepository<BcmCrImpactsLookUp> queryRepository, IBCMCRRepositoryManager crImpLookRepositoryManager, IMapper mapper, ISessionHelper session) : base(queryRepository, mapper)
        {
            _bCMCrImpLookRepositoryManager = crImpLookRepositoryManager;
            _mapper = mapper;
            this.session = session;
        }
        public async Task<IResult<BcmCrImpactsLookUpAddDto>> Add(BcmCrImpactsLookUpAddDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmCrImpactsLookUpAddDto>.FailAsync($"Error in Add of: {GetType()}, the passed entity is NULL !!!.");

            try
            {
                var item = _mapper.Map<BcmCrImpactsLookUp>(entity);

                item.CreatedBy = session.UserId;
                item.CreatedOn = DateTime.UtcNow;

                var newEntity = await _bCMCrImpLookRepositoryManager.BcmCrImpactsLookUpRepository.AddAndReturn(item);

                await _bCMCrImpLookRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                var entityMap = _mapper.Map<BcmCrImpactsLookUpAddDto>(newEntity);


                return await Result<BcmCrImpactsLookUpAddDto>.SuccessAsync(entityMap, "item added successfully");
            }
            catch (Exception exc)
            {

                return await Result<BcmCrImpactsLookUpAddDto>.FailAsync($"EXP in {GetType()}, Meesage: {exc.Message}");
            }

        }

        public async Task<IResult<BcmCrImpactsLookUpEditDto>> Update(BcmCrImpactsLookUpEditDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmCrImpactsLookUpEditDto>.FailAsync($"Error in {GetType()} : the passed entity IS NULL.");

            var item = await _bCMCrImpLookRepositoryManager.BcmCrImpactsLookUpRepository.GetById(entity.Id);

            if (item == null) return await Result<BcmCrImpactsLookUpEditDto>.FailAsync($"--- there is no Data with this id: {entity.Id}---");

            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _mapper.Map(entity, item);

            _bCMCrImpLookRepositoryManager.BcmCrImpactsLookUpRepository.Update(item);

            try
            {
                await _bCMCrImpLookRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmCrImpactsLookUpEditDto>.SuccessAsync(_mapper.Map<BcmCrImpactsLookUpEditDto>(item), "Item updated successfully");
            }
            catch (Exception exp)
            {
                Console.WriteLine($"EXP in Update at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
                return await Result<BcmCrImpactsLookUpEditDto>.FailAsync($"EXP in Update at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            var item = await _bCMCrImpLookRepositoryManager.BcmCrImpactsLookUpRepository.GetById(Id);
            if (item == null) return Result<BcmCrImpactsLookUpDto>.Fail($"--- there is no Data with this id: {Id}---");
            item.IsDeleted = true;
            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _bCMCrImpLookRepositoryManager.BcmCrImpactsLookUpRepository.Update(item);
            try
            {
                await _bCMCrImpLookRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmCrImpactsLookUpDto>.SuccessAsync(_mapper.Map<BcmCrImpactsLookUpDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmCrImpactsLookUpDto>.FailAsync($"EXP in Remove at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }


        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            var item = await _bCMCrImpLookRepositoryManager.BcmCrImpactsLookUpRepository.GetById(Id);
            if (item == null) return Result<BcmCrImpactsLookUpDto>.Fail($"--- there is no Data with this id: {Id}---");

            item.IsDeleted = true;
            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _bCMCrImpLookRepositoryManager.BcmCrImpactsLookUpRepository.Update(item);
            try
            {
                await _bCMCrImpLookRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmCrImpactsLookUpDto>.SuccessAsync(_mapper.Map<BcmCrImpactsLookUpDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmCrImpactsLookUpDto>.FailAsync($"EXP in Remove at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }
    }

}

