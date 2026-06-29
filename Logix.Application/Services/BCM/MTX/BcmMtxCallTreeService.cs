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
    public class BcmMtxCallTreeService : GenericQueryService<BcmMtxCallTree, BcmMtxCallTreeDto, BcmMtxCallTree>, IBcmMtxCallTreeService
    {


        private readonly IBCMMTXRepositoryManager bcmmtxRepositoryManager;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;
        private readonly ILocalizationService localization;


        public BcmMtxCallTreeService(IQueryRepository<BcmMtxCallTree> queryRepository, IBCMMTXRepositoryManager bcmmtxRepositoryManager, IMapper mapper, ISessionHelper session, ILocalizationService localization) : base(queryRepository, mapper)
        {


            this.bcmmtxRepositoryManager = bcmmtxRepositoryManager;
            this._mapper = mapper;

            this.session = session;
            this.localization = localization;

        }

        public async Task<IResult<BcmMtxCallTreeDto>> Add(BcmMtxCallTreeDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmMtxCallTreeDto>.FailAsync($"Error in Add of: {this.GetType()}, the passed entity is NULL !!!.");

            try
            {

                var item = _mapper.Map<BcmMtxCallTree>(entity);
                item.CreateBy = session.UserId;
                item.CreateOn = DateTime.Now;

                var newEntity = await bcmmtxRepositoryManager.BcmMtxCallTreeRepository.AddAndReturn(item);

                await bcmmtxRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                var entityMap = _mapper.Map<BcmMtxCallTreeDto>(newEntity);


                return await Result<BcmMtxCallTreeDto>.SuccessAsync(entityMap, localization.GetResource1("AddSuccess"));
            }
            catch (Exception exc)
            {

                return await Result<BcmMtxCallTreeDto>.FailAsync($"EXP in {this.GetType()}, Meesage: {exc.Message}");
            }
        }

        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            try
            {
                var item = await bcmmtxRepositoryManager.BcmMtxCallTreeRepository.GetById(Id);
                if (item == null) return Result<BcmMtxCallTreeDto>.Fail($"--- there is no Data with this id: {Id}---");
                item.IsDeleted = true;
                item.ModifiedOn = DateTime.Now;
                item.ModifiedBy = session.UserId;
                bcmmtxRepositoryManager.BcmMtxCallTreeRepository.Update(item);
                await bcmmtxRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmMtxCallTreeDto>.SuccessAsync(_mapper.Map<BcmMtxCallTreeDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmMtxCallTreeDto>.FailAsync($"EXP in Remove at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            try
            {
                var item = await bcmmtxRepositoryManager.BcmMtxCallTreeRepository.GetById(Id);
                if (item == null) return Result<BcmMtxCallTreeDto>.Fail($"--- there is no Data with this id: {Id}---");
                item.IsDeleted = true;
                item.ModifiedOn = DateTime.Now;
                item.ModifiedBy = session.UserId;
                bcmmtxRepositoryManager.BcmMtxCallTreeRepository.Update(item);
                await bcmmtxRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmMtxCallTreeDto>.SuccessAsync(_mapper.Map<BcmMtxCallTreeDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmMtxCallTreeDto>.FailAsync($"EXP in Remove at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult<BcmMtxCallTreeEditDto>> Update(BcmMtxCallTreeEditDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmMtxCallTreeEditDto>.FailAsync($"Error in {this.GetType()} : the passed entity IS NULL.");



            try
            {
                var item = await bcmmtxRepositoryManager.BcmMtxCallTreeRepository.GetById(entity.Id);

                if (item == null) return await Result<BcmMtxCallTreeEditDto>.FailAsync($"--- there is no Data with this id: {entity.Id}---");
                item.ModifiedOn = DateTime.Now;
                item.ModifiedBy = session.UserId;

                _mapper.Map(entity, item);

                bcmmtxRepositoryManager.BcmMtxCallTreeRepository.Update(item);
                await bcmmtxRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmMtxCallTreeEditDto>.SuccessAsync(_mapper.Map<BcmMtxCallTreeEditDto>(item), "Item updated successfully");
            }
            catch (Exception exp)
            {
                Console.WriteLine($"EXP in Update at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
                return await Result<BcmMtxCallTreeEditDto>.FailAsync($"EXP in Update at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }
    }
}



