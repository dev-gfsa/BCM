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

    public class BcmCrResponseMeasureService : GenericQueryService<BcmCrResponseMeasure, BcmCrResponseMeasureDto, BcmCrResponseMeasuresVw>, IBcmCrResponseMeasureService //BcmCrResponseMeasure 
    {
        private readonly IBCMCRRepositoryManager _bcmCrResMeasureRepositoryManager;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;
        public BcmCrResponseMeasureService(IQueryRepository<BcmCrResponseMeasure> queryRepository, IBCMCRRepositoryManager crResMeasureRepositoryManager, IMapper mapper, ISessionHelper session) : base(queryRepository, mapper)
        {
            _bcmCrResMeasureRepositoryManager = crResMeasureRepositoryManager;
            _mapper = mapper;
            this.session = session;
        }
        public async Task<IResult<BcmCrResponseMeasureAddDto>> Add(BcmCrResponseMeasureAddDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmCrResponseMeasureAddDto>.FailAsync($"Error in Add of: {GetType()}, the passed entity is NULL !!!.");

            try
            {
                var item = _mapper.Map<BcmCrResponseMeasure>(entity);

                item.CreatedBy = session.UserId;
                item.CreatedOn = DateTime.UtcNow;

                var newEntity = await _bcmCrResMeasureRepositoryManager.BcmCrResponseMeasureRepository.AddAndReturn(item);

                await _bcmCrResMeasureRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                var entityMap = _mapper.Map<BcmCrResponseMeasureAddDto>(newEntity);


                return await Result<BcmCrResponseMeasureAddDto>.SuccessAsync(entityMap, "item added successfully");
            }
            catch (Exception exc)
            {

                return await Result<BcmCrResponseMeasureAddDto>.FailAsync($"EXP in {GetType()}, Meesage: {exc.Message}");
            }

        }

        public async Task<IResult<BcmCrResponseMeasureEditDto>> Update(BcmCrResponseMeasureEditDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmCrResponseMeasureEditDto>.FailAsync($"Error in {GetType()} : the passed entity IS NULL.");

            var item = await _bcmCrResMeasureRepositoryManager.BcmCrResponseMeasureRepository.GetById(entity.Id);

            if (item == null) return await Result<BcmCrResponseMeasureEditDto>.FailAsync($"--- there is no Data with this id: {entity.Id}---");

            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _mapper.Map(entity, item);

            _bcmCrResMeasureRepositoryManager.BcmCrResponseMeasureRepository.Update(item);

            try
            {
                await _bcmCrResMeasureRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmCrResponseMeasureEditDto>.SuccessAsync(_mapper.Map<BcmCrResponseMeasureEditDto>(item), "Item updated successfully");
            }
            catch (Exception exp)
            {
                Console.WriteLine($"EXP in Update at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
                return await Result<BcmCrResponseMeasureEditDto>.FailAsync($"EXP in Update at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            var item = await _bcmCrResMeasureRepositoryManager.BcmCrResponseMeasureRepository.GetById(Id);
            if (item == null) return Result<BcmCrResponseMeasureDto>.Fail($"--- there is no Data with this id: {Id}---");
            item.IsDeleted = true;
            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _bcmCrResMeasureRepositoryManager.BcmCrResponseMeasureRepository.Update(item);
            try
            {
                await _bcmCrResMeasureRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmCrResponseMeasureDto>.SuccessAsync(_mapper.Map<BcmCrResponseMeasureDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmCrResponseMeasureDto>.FailAsync($"EXP in Remove at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }


        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            var item = await _bcmCrResMeasureRepositoryManager.BcmCrResponseMeasureRepository.GetById(Id);
            if (item == null) return Result<BcmCrResponseMeasureDto>.Fail($"--- there is no Data with this id: {Id}---");

            item.IsDeleted = true;
            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _bcmCrResMeasureRepositoryManager.BcmCrResponseMeasureRepository.Update(item);
            try
            {
                await _bcmCrResMeasureRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmCrResponseMeasureDto>.SuccessAsync(_mapper.Map<BcmCrResponseMeasureDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmCrResponseMeasureDto>.FailAsync($"EXP in Remove at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }
    }
}
