using AutoMapper;
using Logix.Application.Common;
using Logix.Application.DTOs.BCM.CDI;
using Logix.Application.Interfaces.IRepositories;
using Logix.Application.Interfaces.IRepositories.BCM;
using Logix.Application.Interfaces.IServices.BCM.CDI;
using Logix.Application.Wrapper;
using Logix.Domain.BCM.CDI;

namespace Logix.Application.Services.BCM.CDI
{


    public class BcmCdiDocumentsTypeService : GenericQueryService<BcmCdiDocumentsType, BcmCdiDocumentsTypeDto, BcmCdiDocumentsType>, IBcmCdiDocumentsTypeService //BcmCdiDocumentsType 
    {
        private readonly IBCMCDIRepositoryManager _bcmCdiRepositoryManager;

        private readonly IMapper _mapper;
        private readonly ISessionHelper session;
        public BcmCdiDocumentsTypeService(IQueryRepository<BcmCdiDocumentsType> queryRepository, IBCMCDIRepositoryManager cdiBcmCdiDocChangeReqRepositoryManager, IMapper mapper, ISessionHelper session) : base(queryRepository, mapper)
        {
            _bcmCdiRepositoryManager = cdiBcmCdiDocChangeReqRepositoryManager;
            _mapper = mapper;
            this.session = session;
        }
        public async Task<IResult<BcmCdiDocumentsTypeAddDto>> Add(BcmCdiDocumentsTypeAddDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmCdiDocumentsTypeAddDto>.FailAsync($"Error in Add of: {GetType()}, the passed entity is NULL !!!.");

            try
            {
                var item = _mapper.Map<BcmCdiDocumentsType>(entity);

                item.CreateBy = session.UserId;
                item.CreateOn = DateTime.UtcNow;

                var newEntity = await _bcmCdiRepositoryManager.BcmCdiDocumentsTypeRepository.AddAndReturn(item);

                await _bcmCdiRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                var entityMap = _mapper.Map<BcmCdiDocumentsTypeAddDto>(newEntity);


                return await Result<BcmCdiDocumentsTypeAddDto>.SuccessAsync(entityMap, "item added successfully");
            }
            catch (Exception exc)
            {

                return await Result<BcmCdiDocumentsTypeAddDto>.FailAsync($"EXP in {GetType()}, Meesage: {exc.Message}");
            }

        }

        public async Task<IResult<BcmCdiDocumentsTypeEditDto>> Update(BcmCdiDocumentsTypeEditDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmCdiDocumentsTypeEditDto>.FailAsync($"Error in {GetType()} : the passed entity IS NULL.");

            var item = await _bcmCdiRepositoryManager.BcmCdiDocumentsTypeRepository.GetById(entity.Id);

            if (item == null) return await Result<BcmCdiDocumentsTypeEditDto>.FailAsync($"--- there is no Data with this id: {entity.Id}---");

            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _mapper.Map(entity, item);

            _bcmCdiRepositoryManager.BcmCdiDocumentsTypeRepository.Update(item);

            try
            {
                await _bcmCdiRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmCdiDocumentsTypeEditDto>.SuccessAsync(_mapper.Map<BcmCdiDocumentsTypeEditDto>(item), "Item updated successfully");
            }
            catch (Exception exp)
            {
                Console.WriteLine($"EXP in Update at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
                return await Result<BcmCdiDocumentsTypeEditDto>.FailAsync($"EXP in Update at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            var item = await _bcmCdiRepositoryManager.BcmCdiDocumentsTypeRepository.GetById(Id);
            if (item == null) return Result<BcmCdiDocumentsTypeDto>.Fail($"--- there is no Data with this id: {Id}---");
            item.IsDeleted = true;
            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _bcmCdiRepositoryManager.BcmCdiDocumentsTypeRepository.Update(item);
            try
            {
                await _bcmCdiRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmCdiDocumentsTypeDto>.SuccessAsync(_mapper.Map<BcmCdiDocumentsTypeDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmCdiDocumentsTypeDto>.FailAsync($"EXP in Remove at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }


        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            var item = await _bcmCdiRepositoryManager.BcmCdiDocumentsTypeRepository.GetById(Id);
            if (item == null) return Result<BcmCdiDocumentsTypeDto>.Fail($"--- there is no Data with this id: {Id}---");

            item.IsDeleted = true;
            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _bcmCdiRepositoryManager.BcmCdiDocumentsTypeRepository.Update(item);
            try
            {
                await _bcmCdiRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmCdiDocumentsTypeDto>.SuccessAsync(_mapper.Map<BcmCdiDocumentsTypeDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmCdiDocumentsTypeDto>.FailAsync($"EXP in Remove at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }
    }
}
