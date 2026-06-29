using AutoMapper;
using Logix.Application.Common;
using Logix.Application.DTOs.BCM.CM;
using Logix.Application.Interfaces.IRepositories;
using Logix.Application.Interfaces.IRepositories.BCM;
using Logix.Application.Interfaces.IServices.BCM.CM;
using Logix.Application.Wrapper;
using Logix.Domain.BCM.CM;

namespace Logix.Application.Services.BCM.CM
{
    public class BcmCmAffectedDocumentService : GenericQueryService<BcmCmAffectedDocument, BcmCmAffectedDocumentDto, BcmCmAffectedDocumentVw>, IBcmCmAffectedDocumentService
    {

        private readonly IBCMChangeManagemntRepositoryManager _ChangeManagemntrepositoryManager;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;
        public BcmCmAffectedDocumentService(IQueryRepository<BcmCmAffectedDocument> queryRepository, IMapper mapper, IBCMChangeManagemntRepositoryManager RepositoryManager, ISessionHelper session) : base(queryRepository, mapper)
        {
            this._ChangeManagemntrepositoryManager = RepositoryManager;
            this._mapper = mapper;
            this.session = session;
        }

        public async Task<IResult<BcmCmAffectedDocumentAddDto>> Add(BcmCmAffectedDocumentAddDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmCmAffectedDocumentAddDto>.FailAsync($"Error in Add of: {GetType()}, the passed entity is NULL !!!.");

            try
            {
                var item = _mapper.Map<BcmCmAffectedDocument>(entity);

                item.CreatedBy = session.UserId;
                item.CreatedOn = DateTime.UtcNow;

                var newEntity = await _ChangeManagemntrepositoryManager.BcmCmAffectedDocumentRepository.AddAndReturn(item);

                await _ChangeManagemntrepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                var entityMap = _mapper.Map<BcmCmAffectedDocumentAddDto>(newEntity);


                return await Result<BcmCmAffectedDocumentAddDto>.SuccessAsync(entityMap, "item added successfully");
            }
            catch (Exception exc)
            {

                return await Result<BcmCmAffectedDocumentAddDto>.FailAsync($"EXP in {GetType()}, Meesage: {exc.Message}");
            }
        }

        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            var item = await _ChangeManagemntrepositoryManager.BcmCmAffectedDocumentRepository.GetById(Id);
            if (item == null) return Result<BcmCmAffectedDocumentDto>.Fail($"--- there is no Data with this id: {Id}---");

            item.IsDeleted = true;
            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _ChangeManagemntrepositoryManager.BcmCmAffectedDocumentRepository.Update(item);
            try
            {
                await _ChangeManagemntrepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmCmAffectedDocumentDto>.SuccessAsync(_mapper.Map<BcmCmAffectedDocumentDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmCmAffectedDocumentDto>.FailAsync($"EXP in Remove at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public async Task<IResult<BcmCmAffectedDocumentEditDto>> Update(BcmCmAffectedDocumentEditDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmCmAffectedDocumentEditDto>.FailAsync($"Error in {GetType()} : the passed entity IS NULL.");

            var item = await _ChangeManagemntrepositoryManager.BcmCmAffectedDocumentRepository.GetById(entity.Id);

            if (item == null) return await Result<BcmCmAffectedDocumentEditDto>.FailAsync($"--- there is no Data with this id: {entity.Id}---");

            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _mapper.Map(entity, item);

            _ChangeManagemntrepositoryManager.BcmCmAffectedDocumentRepository.Update(item);

            try
            {
                await _ChangeManagemntrepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmCmAffectedDocumentEditDto>.SuccessAsync(_mapper.Map<BcmCmAffectedDocumentEditDto>(item), "Item updated successfully");
            }
            catch (Exception exp)
            {
                Console.WriteLine($"EXP in Update at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
                return await Result<BcmCmAffectedDocumentEditDto>.FailAsync($"EXP in Update at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }
    }
}
