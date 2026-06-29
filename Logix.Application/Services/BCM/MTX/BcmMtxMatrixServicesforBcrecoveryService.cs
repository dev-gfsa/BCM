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
    public class BcmMtxMatrixServicesforBcrecoveryService : GenericQueryService<BcmMtxMatrixServicesforBcrecovery, BcmMtxMatrixServicesforBcrecoveryDto, BcmMtxMatrixServicesforBcrecoveryVw>, IBcmMtxMatrixServicesforBcrecoveryService
    {


        private readonly IBCMMTXRepositoryManager bcmmtxRepositoryManager;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;
        private readonly ILocalizationService localization;


        public BcmMtxMatrixServicesforBcrecoveryService(IQueryRepository<BcmMtxMatrixServicesforBcrecovery> queryRepository, IBCMMTXRepositoryManager bcmmtxRepositoryManager, IMapper mapper, ISessionHelper session, ILocalizationService localization) : base(queryRepository, mapper)
        {


            this.bcmmtxRepositoryManager = bcmmtxRepositoryManager;
            this._mapper = mapper;

            this.session = session;
            this.localization = localization;

        }

        public async Task<IResult<BcmMtxMatrixServicesforBcrecoveryDto>> Add(BcmMtxMatrixServicesforBcrecoveryDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmMtxMatrixServicesforBcrecoveryDto>.FailAsync($"Error in Add of: {this.GetType()}, the passed entity is NULL !!!.");

            try
            {

                var item = _mapper.Map<BcmMtxMatrixServicesforBcrecovery>(entity);
                item.CreateBy = session.UserId;
                item.CreateOn = DateTime.Now;

                var newEntity = await bcmmtxRepositoryManager.BcmMtxMatrixServicesforBcrecoveryRepository.AddAndReturn(item);

                await bcmmtxRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                var entityMap = _mapper.Map<BcmMtxMatrixServicesforBcrecoveryDto>(newEntity);


                return await Result<BcmMtxMatrixServicesforBcrecoveryDto>.SuccessAsync(entityMap, localization.GetResource1("AddSuccess"));
            }
            catch (Exception exc)
            {

                return await Result<BcmMtxMatrixServicesforBcrecoveryDto>.FailAsync($"EXP in {this.GetType()}, Meesage: {exc.Message}");
            }
        }

        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            try
            {
                var item = await bcmmtxRepositoryManager.BcmMtxMatrixServicesforBcrecoveryRepository.GetById(Id);
                if (item == null) return Result<BcmMtxMatrixServicesforBcrecoveryDto>.Fail($"--- there is no Data with this id: {Id}---");
                item.IsDeleted = true;
                item.ModifiedOn = DateTime.Now;
                item.ModifiedBy = session.UserId;
                bcmmtxRepositoryManager.BcmMtxMatrixServicesforBcrecoveryRepository.Update(item);
                await bcmmtxRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmMtxMatrixServicesforBcrecoveryDto>.SuccessAsync(_mapper.Map<BcmMtxMatrixServicesforBcrecoveryDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmMtxMatrixServicesforBcrecoveryDto>.FailAsync($"EXP in Remove at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            try
            {
                var item = await bcmmtxRepositoryManager.BcmMtxMatrixServicesforBcrecoveryRepository.GetById(Id);
                if (item == null) return Result<BcmMtxMatrixServicesforBcrecoveryDto>.Fail($"--- there is no Data with this id: {Id}---");
                item.IsDeleted = true;
                item.ModifiedOn = DateTime.Now;
                item.ModifiedBy = session.UserId;
                bcmmtxRepositoryManager.BcmMtxMatrixServicesforBcrecoveryRepository.Update(item);
                await bcmmtxRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmMtxMatrixServicesforBcrecoveryDto>.SuccessAsync(_mapper.Map<BcmMtxMatrixServicesforBcrecoveryDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmMtxMatrixServicesforBcrecoveryDto>.FailAsync($"EXP in Remove at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult<BcmMtxMatrixServicesforBcrecoveryEditDto>> Update(BcmMtxMatrixServicesforBcrecoveryEditDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmMtxMatrixServicesforBcrecoveryEditDto>.FailAsync($"Error in {this.GetType()} : the passed entity IS NULL.");



            try
            {
                var item = await bcmmtxRepositoryManager.BcmMtxMatrixServicesforBcrecoveryRepository.GetById(entity.Id);

                if (item == null) return await Result<BcmMtxMatrixServicesforBcrecoveryEditDto>.FailAsync($"--- there is no Data with this id: {entity.Id}---");
                item.ModifiedOn = DateTime.Now;
                item.ModifiedBy = session.UserId;

                _mapper.Map(entity, item);

                bcmmtxRepositoryManager.BcmMtxMatrixServicesforBcrecoveryRepository.Update(item);
                await bcmmtxRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmMtxMatrixServicesforBcrecoveryEditDto>.SuccessAsync(_mapper.Map<BcmMtxMatrixServicesforBcrecoveryEditDto>(item), "Item updated successfully");
            }
            catch (Exception exp)
            {
                Console.WriteLine($"EXP in Update at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
                return await Result<BcmMtxMatrixServicesforBcrecoveryEditDto>.FailAsync($"EXP in Update at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }
    }
}
