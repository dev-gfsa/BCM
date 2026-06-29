using AutoMapper;
using Logix.Application.Common;
using Logix.Application.DTOs.BCM.MTX;
using Logix.Application.Interfaces.IRepositories;
using Logix.Application.Interfaces.IRepositories.BCM;
using Logix.Application.Interfaces.IServices.BCM.MTX;
using Logix.Application.Wrapper;
using Logix.Domain.BCM.MTX;

namespace Logix.Application.Services.BCM.ITDRP
{
    public class BcmMtxResourceMatrixItemService : GenericQueryService<BcmMtxResourceMatrixItem, BcmMtxResourceMatrixItemDto, BcmMtxResourceMatrixItem>, IBcmMtxResourceMatrixItemService
    {


        private readonly IBCMMTXRepositoryManager bcmmtxRepositoryManager;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;
        private readonly ILocalizationService localization;


        public BcmMtxResourceMatrixItemService(IQueryRepository<BcmMtxResourceMatrixItem> queryRepository, IBCMMTXRepositoryManager bcmmtxRepositoryManager, IMapper mapper, ISessionHelper session, ILocalizationService localization) : base(queryRepository, mapper)
        {


            this.bcmmtxRepositoryManager = bcmmtxRepositoryManager;
            this._mapper = mapper;

            this.session = session;
            this.localization = localization;

        }

        public async Task<IResult<BcmMtxResourceMatrixItemDto>> Add(BcmMtxResourceMatrixItemDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmMtxResourceMatrixItemDto>.FailAsync($"Error in Add of: {this.GetType()}, the passed entity is NULL !!!.");

            try
            {

                var item = _mapper.Map<BcmMtxResourceMatrixItem>(entity);
                item.CreateBy = session.UserId;
                item.CreateOn = DateTime.Now;

                var newEntity = await bcmmtxRepositoryManager.BcmMtxResourceMatrixItemRepository.AddAndReturn(item);

                await bcmmtxRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                var entityMap = _mapper.Map<BcmMtxResourceMatrixItemDto>(newEntity);


                return await Result<BcmMtxResourceMatrixItemDto>.SuccessAsync(entityMap, localization.GetResource1("AddSuccess"));
            }
            catch (Exception exc)
            {

                return await Result<BcmMtxResourceMatrixItemDto>.FailAsync($"EXP in {this.GetType()}, Meesage: {exc.Message}");
            }
        }

        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            try
            {
                var item = await bcmmtxRepositoryManager.BcmMtxResourceMatrixItemRepository.GetById(Id);
                if (item == null) return Result<BcmMtxResourceMatrixItemDto>.Fail($"--- there is no Data with this id: {Id}---");
                item.IsDeleted = true;
                item.ModifiedOn = DateTime.Now;
                item.ModifiedBy = session.UserId;
                bcmmtxRepositoryManager.BcmMtxResourceMatrixItemRepository.Update(item);
                await bcmmtxRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmMtxResourceMatrixItemDto>.SuccessAsync(_mapper.Map<BcmMtxResourceMatrixItemDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmMtxResourceMatrixItemDto>.FailAsync($"EXP in Remove at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            try
            {
                var item = await bcmmtxRepositoryManager.BcmMtxResourceMatrixItemRepository.GetById(Id);
                if (item == null) return Result<BcmMtxResourceMatrixItemDto>.Fail($"--- there is no Data with this id: {Id}---");
                item.IsDeleted = true;
                item.ModifiedOn = DateTime.Now;
                item.ModifiedBy = session.UserId;
                bcmmtxRepositoryManager.BcmMtxResourceMatrixItemRepository.Update(item);
                await bcmmtxRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmMtxResourceMatrixItemDto>.SuccessAsync(_mapper.Map<BcmMtxResourceMatrixItemDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmMtxResourceMatrixItemDto>.FailAsync($"EXP in Remove at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult<BcmMtxResourceMatrixItemEditDto>> Update(BcmMtxResourceMatrixItemEditDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmMtxResourceMatrixItemEditDto>.FailAsync($"Error in {this.GetType()} : the passed entity IS NULL.");



            try
            {
                var item = await bcmmtxRepositoryManager.BcmMtxResourceMatrixItemRepository.GetById(entity.Id);

                if (item == null) return await Result<BcmMtxResourceMatrixItemEditDto>.FailAsync($"--- there is no Data with this id: {entity.Id}---");
                item.ModifiedOn = DateTime.Now;
                item.ModifiedBy = session.UserId;

                _mapper.Map(entity, item);

                bcmmtxRepositoryManager.BcmMtxResourceMatrixItemRepository.Update(item);
                await bcmmtxRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmMtxResourceMatrixItemEditDto>.SuccessAsync(_mapper.Map<BcmMtxResourceMatrixItemEditDto>(item), "Item updated successfully");
            }
            catch (Exception exp)
            {
                Console.WriteLine($"EXP in Update at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
                return await Result<BcmMtxResourceMatrixItemEditDto>.FailAsync($"EXP in Update at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }
    }
}

