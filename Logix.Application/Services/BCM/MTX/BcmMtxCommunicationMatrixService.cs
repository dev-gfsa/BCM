using AutoMapper;
using Logix.Application.Common;
using Logix.Application.DTOs.BCM.MTX;
using Logix.Application.Interfaces.IRepositories;
using Logix.Application.Interfaces.IRepositories.BCM;
using Logix.Application.Interfaces.IServices.BCM.MTX;
using Logix.Application.Wrapper;
using Logix.Domain.BCM.MTX;


namespace Logix.Application.Services.BCM.MTX
{
    public class BcmMtxCommunicationMatrixService : GenericQueryService<BcmMtxCommunicationMatrix, BcmMtxCommunicationMatrixDto, BcmMtxCommunicationMatrixVw>, IBcmMtxCommunicationMatrixService
    {


        private readonly IBCMMTXRepositoryManager bcmmtxRepositoryManager;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;
        private readonly ILocalizationService localization;


        public BcmMtxCommunicationMatrixService(IQueryRepository<BcmMtxCommunicationMatrix> queryRepository, IBCMMTXRepositoryManager bcmmtxRepositoryManager, IMapper mapper, ISessionHelper session, ILocalizationService localization) : base(queryRepository, mapper)
        {


            this.bcmmtxRepositoryManager = bcmmtxRepositoryManager;
            this._mapper = mapper;

            this.session = session;
            this.localization = localization;

        }

        public async Task<IResult<BcmMtxCommunicationMatrixDto>> Add(BcmMtxCommunicationMatrixDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmMtxCommunicationMatrixDto>.FailAsync($"Error in Add of: {this.GetType()}, the passed entity is NULL !!!.");

            try
            {

                var item = _mapper.Map<BcmMtxCommunicationMatrix>(entity);
                item.CreateBy = session.UserId;
                item.CreateOn = DateTime.Now;

                var newEntity = await bcmmtxRepositoryManager.BcmMtxCommunicationMatrixRepository.AddAndReturn(item);

                await bcmmtxRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                var entityMap = _mapper.Map<BcmMtxCommunicationMatrixDto>(newEntity);


                return await Result<BcmMtxCommunicationMatrixDto>.SuccessAsync(entityMap, localization.GetResource1("AddSuccess"));
            }
            catch (Exception exc)
            {

                return await Result<BcmMtxCommunicationMatrixDto>.FailAsync($"EXP in {this.GetType()}, Meesage: {exc.Message}");
            }
        }

        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            try
            {
                var item = await bcmmtxRepositoryManager.BcmMtxCommunicationMatrixRepository.GetById(Id);
                if (item == null) return Result<BcmMtxCommunicationMatrixDto>.Fail($"--- there is no Data with this id: {Id}---");
                item.IsDeleted = true;
                item.ModifiedOn = DateTime.Now;
                item.ModifiedBy = session.UserId;
                bcmmtxRepositoryManager.BcmMtxCommunicationMatrixRepository.Update(item);
                await bcmmtxRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmMtxCommunicationMatrixDto>.SuccessAsync(_mapper.Map<BcmMtxCommunicationMatrixDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmMtxCommunicationMatrixDto>.FailAsync($"EXP in Remove at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            try
            {
                var item = await bcmmtxRepositoryManager.BcmMtxCommunicationMatrixRepository.GetById(Id);
                if (item == null) return Result<BcmMtxCommunicationMatrixDto>.Fail($"--- there is no Data with this id: {Id}---");
                item.IsDeleted = true;
                item.ModifiedOn = DateTime.Now;
                item.ModifiedBy = session.UserId;
                bcmmtxRepositoryManager.BcmMtxCommunicationMatrixRepository.Update(item);
                await bcmmtxRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmMtxCommunicationMatrixDto>.SuccessAsync(_mapper.Map<BcmMtxCommunicationMatrixDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmMtxCommunicationMatrixDto>.FailAsync($"EXP in Remove at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult<BcmMtxCommunicationMatrixEditDto>> Update(BcmMtxCommunicationMatrixEditDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmMtxCommunicationMatrixEditDto>.FailAsync($"Error in {this.GetType()} : the passed entity IS NULL.");



            try
            {
                var item = await bcmmtxRepositoryManager.BcmMtxCommunicationMatrixRepository.GetById(entity.Id);

                if (item == null) return await Result<BcmMtxCommunicationMatrixEditDto>.FailAsync($"--- there is no Data with this id: {entity.Id}---");
                item.ModifiedOn = DateTime.Now;
                item.ModifiedBy = session.UserId;

                _mapper.Map(entity, item);

                bcmmtxRepositoryManager.BcmMtxCommunicationMatrixRepository.Update(item);
                await bcmmtxRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmMtxCommunicationMatrixEditDto>.SuccessAsync(_mapper.Map<BcmMtxCommunicationMatrixEditDto>(item), "Item updated successfully");
            }
            catch (Exception exp)
            {
                Console.WriteLine($"EXP in Update at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
                return await Result<BcmMtxCommunicationMatrixEditDto>.FailAsync($"EXP in Update at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }
    }
}


