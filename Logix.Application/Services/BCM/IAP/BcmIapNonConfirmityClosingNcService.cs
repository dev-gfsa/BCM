using AutoMapper;
using Logix.Application.Common;
using Logix.Application.DTOs.BCM.IAP;
using Logix.Application.Interfaces.IRepositories;
using Logix.Application.Interfaces.IRepositories.BCM;
using Logix.Application.Interfaces.IServices.BCM.IAP;
using Logix.Application.Wrapper;
using Logix.Domain.BCM.IAP;

namespace Logix.Application.Services.BCM.IAP
{
    public class BcmIapNonConfirmityClosingNcService : GenericQueryService<BcmIapNonConfirmityClosingNc, BcmIapNonConfirmityClosingNcDto, BcmIapNonConfirmityClosingNcvw>, IBcmIapNonConfirmityClosingNcService
    {


        private readonly IBcmIAPRepositoryManager bcmiapRepositoryManager;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;
        private readonly ILocalizationService localization;


        public BcmIapNonConfirmityClosingNcService(IQueryRepository<BcmIapNonConfirmityClosingNc> queryRepository, IBcmIAPRepositoryManager bcmiapRepositoryManager, IMapper mapper, ISessionHelper session, ILocalizationService localization) : base(queryRepository, mapper)
        {


            this.bcmiapRepositoryManager = bcmiapRepositoryManager;
            this._mapper = mapper;

            this.session = session;
            this.localization = localization;

        }

        public async Task<IResult<BcmIapNonConfirmityClosingNcDto>> Add(BcmIapNonConfirmityClosingNcDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmIapNonConfirmityClosingNcDto>.FailAsync($"Error in Add of: {this.GetType()}, the passed entity is NULL !!!.");

            try
            {

                var item = _mapper.Map<BcmIapNonConfirmityClosingNc>(entity);
                item.CreateBy = session.UserId;
                item.CreateOn = DateTime.Now;

                var newEntity = await bcmiapRepositoryManager.BcmIapNonConfirmityClosingNcRepository.AddAndReturn(item);

                await bcmiapRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                var entityMap = _mapper.Map<BcmIapNonConfirmityClosingNcDto>(newEntity);


                return await Result<BcmIapNonConfirmityClosingNcDto>.SuccessAsync(entityMap, localization.GetResource1("AddSuccess"));
            }
            catch (Exception exc)
            {

                return await Result<BcmIapNonConfirmityClosingNcDto>.FailAsync($"EXP in {this.GetType()}, Meesage: {exc.Message}");
            }
        }

        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            try
            {
                var item = await bcmiapRepositoryManager.BcmIapNonConfirmityClosingNcRepository.GetById(Id);
                if (item == null) return Result<BcmIapNonConfirmityClosingNcDto>.Fail($"--- there is no Data with this id: {Id}---");
                item.IsDeleted = true;
                item.ModifiedOn = DateTime.Now;
                item.ModifiedBy = session.UserId;
                bcmiapRepositoryManager.BcmIapNonConfirmityClosingNcRepository.Update(item);
                await bcmiapRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmIapNonConfirmityClosingNcDto>.SuccessAsync(_mapper.Map<BcmIapNonConfirmityClosingNcDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmIapNonConfirmityClosingNcDto>.FailAsync($"EXP in Remove at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            try
            {
                var item = await bcmiapRepositoryManager.BcmIapNonConfirmityClosingNcRepository.GetById(Id);
                if (item == null) return Result<BcmIapNonConfirmityClosingNcDto>.Fail($"--- there is no Data with this id: {Id}---");
                item.IsDeleted = true;
                item.ModifiedOn = DateTime.Now;
                item.ModifiedBy = session.UserId;
                bcmiapRepositoryManager.BcmIapNonConfirmityClosingNcRepository.Update(item);
                await bcmiapRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmIapNonConfirmityClosingNcDto>.SuccessAsync(_mapper.Map<BcmIapNonConfirmityClosingNcDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmIapNonConfirmityClosingNcDto>.FailAsync($"EXP in Remove at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult<BcmIapNonConfirmityClosingNcEditDto>> Update(BcmIapNonConfirmityClosingNcEditDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmIapNonConfirmityClosingNcEditDto>.FailAsync($"Error in {this.GetType()} : the passed entity IS NULL.");



            try
            {
                var item = await bcmiapRepositoryManager.BcmIapNonConfirmityClosingNcRepository.GetById(entity.Id);

                if (item == null) return await Result<BcmIapNonConfirmityClosingNcEditDto>.FailAsync($"--- there is no Data with this id: {entity.Id}---");
                item.ModifiedOn = DateTime.Now;
                item.ModifiedBy = session.UserId;

                _mapper.Map(entity, item);

                bcmiapRepositoryManager.BcmIapNonConfirmityClosingNcRepository.Update(item);
                await bcmiapRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmIapNonConfirmityClosingNcEditDto>.SuccessAsync(_mapper.Map<BcmIapNonConfirmityClosingNcEditDto>(item), "Item updated successfully");
            }
            catch (Exception exp)
            {
                Console.WriteLine($"EXP in Update at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
                return await Result<BcmIapNonConfirmityClosingNcEditDto>.FailAsync($"EXP in Update at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }
    }

}
