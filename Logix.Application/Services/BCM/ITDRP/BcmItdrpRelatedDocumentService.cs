using AutoMapper;
using Logix.Application.Common;
using Logix.Application.DTOs.BCM.ITDRP;
using Logix.Application.Interfaces.IRepositories;
using Logix.Application.Interfaces.IRepositories.BCM;
using Logix.Application.Interfaces.IServices.BCM.ITDRP;
using Logix.Application.Wrapper;
using Logix.Domain.BCM.ITDRP;

namespace Logix.Application.Services.BCM.ITDRP
{
    public class BcmItdrpRelatedDocumentService : GenericQueryService<BcmItdrpRelatedDocument, BcmItdrpRelatedDocumentDto, BcmItdrDocumentsVw>, IBcmItdrpRelatedDocumentService
    {


        private readonly IBCMItdrpRepositoryManager bcmitdrpRepositoryManager;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;
        private readonly ILocalizationService localization;


        public BcmItdrpRelatedDocumentService(IQueryRepository<BcmItdrpRelatedDocument> queryRepository, IBCMItdrpRepositoryManager bcmitdrpRepositoryManager, IMapper mapper, ISessionHelper session, ILocalizationService localization) : base(queryRepository, mapper)
        {


            this.bcmitdrpRepositoryManager = bcmitdrpRepositoryManager;
            this._mapper = mapper;

            this.session = session;
            this.localization = localization;

        }

        public async Task<IResult<BcmItdrpRelatedDocumentDto>> Add(BcmItdrpRelatedDocumentDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmItdrpRelatedDocumentDto>.FailAsync($"Error in Add of: {this.GetType()}, the passed entity is NULL !!!.");

            try
            {

                var item = _mapper.Map<BcmItdrpRelatedDocument>(entity);
                item.CreateBy = session.UserId;
                item.CreateOn = DateTime.Now;

                var newEntity = await bcmitdrpRepositoryManager.BcmItdrpRelatedDocumentRepository.AddAndReturn(item);

                await bcmitdrpRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                var entityMap = _mapper.Map<BcmItdrpRelatedDocumentDto>(newEntity);


                return await Result<BcmItdrpRelatedDocumentDto>.SuccessAsync(entityMap, localization.GetResource1("AddSuccess"));
            }
            catch (Exception exc)
            {

                return await Result<BcmItdrpRelatedDocumentDto>.FailAsync($"EXP in {this.GetType()}, Meesage: {exc.Message}");
            }
        }

        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            try
            {
                var item = await bcmitdrpRepositoryManager.BcmItdrpRelatedDocumentRepository.GetById(Id);
                if (item == null) return Result<BcmItdrpRelatedDocumentDto>.Fail($"--- there is no Data with this id: {Id}---");
                item.IsDeleted = true;
                item.ModifiedOn = DateTime.Now;
                item.ModifiedBy = session.UserId;
                bcmitdrpRepositoryManager.BcmItdrpRelatedDocumentRepository.Update(item);
                await bcmitdrpRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmItdrpRelatedDocumentDto>.SuccessAsync(_mapper.Map<BcmItdrpRelatedDocumentDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmItdrpRelatedDocumentDto>.FailAsync($"EXP in Remove at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public async Task<IResult<BcmItdrpRelatedDocumentEditDto>> Update(BcmItdrpRelatedDocumentEditDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmItdrpRelatedDocumentEditDto>.FailAsync($"Error in {this.GetType()} : the passed entity IS NULL.");



            try
            {
                var item = await bcmitdrpRepositoryManager.BcmItdrpRelatedDocumentRepository.GetById(entity.Id);

                if (item == null) return await Result<BcmItdrpRelatedDocumentEditDto>.FailAsync($"--- there is no Data with this id: {entity.Id}---");
                item.ModifiedOn = DateTime.Now;
                item.ModifiedBy = session.UserId;

                _mapper.Map(entity, item);

                bcmitdrpRepositoryManager.BcmItdrpRelatedDocumentRepository.Update(item);
                await bcmitdrpRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmItdrpRelatedDocumentEditDto>.SuccessAsync(_mapper.Map<BcmItdrpRelatedDocumentEditDto>(item), "Item updated successfully");
            }
            catch (Exception exp)
            {
                Console.WriteLine($"EXP in Update at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
                return await Result<BcmItdrpRelatedDocumentEditDto>.FailAsync($"EXP in Update at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }
    }
}
