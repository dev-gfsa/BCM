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


    public class BcmCdiDocumentChangeRequestService : GenericQueryService<BcmCdiDocumentChangeRequest, BcmCdiDocumentChangeRequestDto, BcmCdiDocumentChangeRequestVw>, IBcmCdiDocumentChangeRequestService //BcmCdiDocumentChangeRequest 
    {
        private readonly IBCMCDIRepositoryManager _bcmCdiRepositoryManager;

        private readonly IMapper _mapper;
        private readonly ISessionHelper session;
        public BcmCdiDocumentChangeRequestService(IQueryRepository<BcmCdiDocumentChangeRequest> queryRepository, IBCMCDIRepositoryManager cdiBcmCdiDocChangeReqRepositoryManager, IMapper mapper, ISessionHelper session) : base(queryRepository, mapper)
        {
            _bcmCdiRepositoryManager = cdiBcmCdiDocChangeReqRepositoryManager;
            _mapper = mapper;
            this.session = session;
        }
        public async Task<IResult<BcmCdiDocumentChangeRequestAddDto>> Add(BcmCdiDocumentChangeRequestAddDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmCdiDocumentChangeRequestAddDto>.FailAsync($"Error in Add of: {GetType()}, the passed entity is NULL !!!.");

            try
            {
                var item = _mapper.Map<BcmCdiDocumentChangeRequest>(entity);

                item.CreateBy = session.UserId;
                item.CreateOn = DateTime.UtcNow;

                var newEntity = await _bcmCdiRepositoryManager.BcmCdiDocumentChangeRequestRepository.AddAndReturn(item);

                await _bcmCdiRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                var entityMap = _mapper.Map<BcmCdiDocumentChangeRequestAddDto>(newEntity);


                return await Result<BcmCdiDocumentChangeRequestAddDto>.SuccessAsync(entityMap, "item added successfully");
            }
            catch (Exception exc)
            {

                return await Result<BcmCdiDocumentChangeRequestAddDto>.FailAsync($"EXP in {GetType()}, Meesage: {exc.Message}");
            }

        }

        public async Task<IResult<BcmCdiDocumentChangeRequestEditDto>> Update(BcmCdiDocumentChangeRequestEditDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmCdiDocumentChangeRequestEditDto>.FailAsync($"Error in {GetType()} : the passed entity IS NULL.");

            var item = await _bcmCdiRepositoryManager.BcmCdiDocumentChangeRequestRepository.GetById(entity.Id);

            if (item == null) return await Result<BcmCdiDocumentChangeRequestEditDto>.FailAsync($"--- there is no Data with this id: {entity.Id}---");

            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _mapper.Map(entity, item);

            _bcmCdiRepositoryManager.BcmCdiDocumentChangeRequestRepository.Update(item);

            try
            {
                await _bcmCdiRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmCdiDocumentChangeRequestEditDto>.SuccessAsync(_mapper.Map<BcmCdiDocumentChangeRequestEditDto>(item), "Item updated successfully");
            }
            catch (Exception exp)
            {
                Console.WriteLine($"EXP in Update at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
                return await Result<BcmCdiDocumentChangeRequestEditDto>.FailAsync($"EXP in Update at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            var item = await _bcmCdiRepositoryManager.BcmCdiDocumentChangeRequestRepository.GetById(Id);
            if (item == null) return Result<BcmCdiDocumentChangeRequestDto>.Fail($"--- there is no Data with this id: {Id}---");
            item.IsDeleted = true;
            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _bcmCdiRepositoryManager.BcmCdiDocumentChangeRequestRepository.Update(item);
            try
            {
                await _bcmCdiRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmCdiDocumentChangeRequestDto>.SuccessAsync(_mapper.Map<BcmCdiDocumentChangeRequestDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmCdiDocumentChangeRequestDto>.FailAsync($"EXP in Remove at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }


        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            var item = await _bcmCdiRepositoryManager.BcmCdiDocumentChangeRequestRepository.GetById(Id);
            if (item == null) return Result<BcmCdiDocumentChangeRequestDto>.Fail($"--- there is no Data with this id: {Id}---");

            item.IsDeleted = true;
            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _bcmCdiRepositoryManager.BcmCdiDocumentChangeRequestRepository.Update(item);
            try
            {
                await _bcmCdiRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmCdiDocumentChangeRequestDto>.SuccessAsync(_mapper.Map<BcmCdiDocumentChangeRequestDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmCdiDocumentChangeRequestDto>.FailAsync($"EXP in Remove at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }
    }
}
