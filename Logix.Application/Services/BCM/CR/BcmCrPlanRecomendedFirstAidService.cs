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
    public class BcmCrPlanRecomendedFirstAidService : GenericQueryService<BcmCrPlanRecomendedFirstAid, BcmCrPlanRecomendedFirstAidDto, BcmCrPlanRecomendedFirstAidVw>, IBcmCrPlanRecomendedFirstAidService //BcmCrPlanRecomendedFirstAid 
    {
        private readonly IBCMCRRepositoryManager _bcmCrPlanRecAidRepositoryManager;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;
        public BcmCrPlanRecomendedFirstAidService(IQueryRepository<BcmCrPlanRecomendedFirstAid> queryRepository, IBCMCRRepositoryManager crPlanRecAidRepositoryManager, IMapper mapper, ISessionHelper session) : base(queryRepository, mapper)
        {
            _bcmCrPlanRecAidRepositoryManager = crPlanRecAidRepositoryManager;
            _mapper = mapper;
            this.session = session;
        }
        public async Task<IResult<BcmCrPlanRecomendedFirstAidAddDto>> Add(BcmCrPlanRecomendedFirstAidAddDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmCrPlanRecomendedFirstAidAddDto>.FailAsync($"Error in Add of: {GetType()}, the passed entity is NULL !!!.");

            try
            {
                var item = _mapper.Map<BcmCrPlanRecomendedFirstAid>(entity);

                item.CreatedBy = session.UserId;
                item.CreatedOn = DateTime.UtcNow;

                var newEntity = await _bcmCrPlanRecAidRepositoryManager.BcmCrPlanRecomendedFirstAidRepository.AddAndReturn(item);

                await _bcmCrPlanRecAidRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                var entityMap = _mapper.Map<BcmCrPlanRecomendedFirstAidAddDto>(newEntity);


                return await Result<BcmCrPlanRecomendedFirstAidAddDto>.SuccessAsync(entityMap, "item added successfully");
            }
            catch (Exception exc)
            {

                return await Result<BcmCrPlanRecomendedFirstAidAddDto>.FailAsync($"EXP in {GetType()}, Meesage: {exc.Message}");
            }

        }

        public async Task<IResult<BcmCrPlanRecomendedFirstAidEditDto>> Update(BcmCrPlanRecomendedFirstAidEditDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmCrPlanRecomendedFirstAidEditDto>.FailAsync($"Error in {GetType()} : the passed entity IS NULL.");

            var item = await _bcmCrPlanRecAidRepositoryManager.BcmCrPlanRecomendedFirstAidRepository.GetById(entity.Id);

            if (item == null) return await Result<BcmCrPlanRecomendedFirstAidEditDto>.FailAsync($"--- there is no Data with this id: {entity.Id}---");

            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _mapper.Map(entity, item);

            _bcmCrPlanRecAidRepositoryManager.BcmCrPlanRecomendedFirstAidRepository.Update(item);

            try
            {
                await _bcmCrPlanRecAidRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmCrPlanRecomendedFirstAidEditDto>.SuccessAsync(_mapper.Map<BcmCrPlanRecomendedFirstAidEditDto>(item), "Item updated successfully");
            }
            catch (Exception exp)
            {
                Console.WriteLine($"EXP in Update at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
                return await Result<BcmCrPlanRecomendedFirstAidEditDto>.FailAsync($"EXP in Update at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            var item = await _bcmCrPlanRecAidRepositoryManager.BcmCrPlanRecomendedFirstAidRepository.GetById(Id);
            if (item == null) return Result<BcmCrPlanRecomendedFirstAidDto>.Fail($"--- there is no Data with this id: {Id}---");
            item.IsDeleted = true;
            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _bcmCrPlanRecAidRepositoryManager.BcmCrPlanRecomendedFirstAidRepository.Update(item);
            try
            {
                await _bcmCrPlanRecAidRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmCrPlanRecomendedFirstAidDto>.SuccessAsync(_mapper.Map<BcmCrPlanRecomendedFirstAidDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmCrPlanRecomendedFirstAidDto>.FailAsync($"EXP in Remove at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }


        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            var item = await _bcmCrPlanRecAidRepositoryManager.BcmCrPlanRecomendedFirstAidRepository.GetById(Id);
            if (item == null) return Result<BcmCrPlanRecomendedFirstAidDto>.Fail($"--- there is no Data with this id: {Id}---");

            item.IsDeleted = true;
            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _bcmCrPlanRecAidRepositoryManager.BcmCrPlanRecomendedFirstAidRepository.Update(item);
            try
            {
                await _bcmCrPlanRecAidRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmCrPlanRecomendedFirstAidDto>.SuccessAsync(_mapper.Map<BcmCrPlanRecomendedFirstAidDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmCrPlanRecomendedFirstAidDto>.FailAsync($"EXP in Remove at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }
    }
}

