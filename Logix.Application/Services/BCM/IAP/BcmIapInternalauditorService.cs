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
    public class BcmIapInternalauditorService : GenericQueryService<BcmIapInternalauditor, BcmIapInternalauditorDto, BcmIapInternalauditorsVw>, IBcmIapInternalauditorService
    {


        private readonly IBcmIAPRepositoryManager apRepositoryManager;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;
        private readonly ILocalizationService localization;


        public BcmIapInternalauditorService(IQueryRepository<BcmIapInternalauditor> queryRepository, IBcmIAPRepositoryManager apRepositoryManager, IMapper mapper, ISessionHelper session, ILocalizationService localization) : base(queryRepository, mapper)
        {


            this.apRepositoryManager = apRepositoryManager;
            this._mapper = mapper;

            this.session = session;
            this.localization = localization;

        }

        public async Task<IResult<BcmIapInternalauditorDto>> Add(BcmIapInternalauditorDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmIapInternalauditorDto>.FailAsync($"Error in Add of: {this.GetType()}, the passed entity is NULL !!!.");

            try
            {

                var item = _mapper.Map<BcmIapInternalauditor>(entity);
                item.CreateBy = session.UserId;
                item.CreateOn = DateTime.Now;

                var newEntity = await apRepositoryManager.BcmIapInternalauditorRepository.AddAndReturn(item);

                await apRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                var entityMap = _mapper.Map<BcmIapInternalauditorDto>(newEntity);


                return await Result<BcmIapInternalauditorDto>.SuccessAsync(entityMap, localization.GetResource1("AddSuccess"));
            }
            catch (Exception exc)
            {

                return await Result<BcmIapInternalauditorDto>.FailAsync($"EXP in {this.GetType()}, Meesage: {exc.Message}");
            }
        }

        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            try
            {
                var item = await apRepositoryManager.BcmIapInternalauditorRepository.GetById(Id);
                if (item == null) return Result<BcmIapInternalauditorDto>.Fail($"--- there is no Data with this id: {Id}---");
                item.IsDeleted = true;
                item.ModifiedOn = DateTime.Now;
                item.ModifiedBy = session.UserId;
                apRepositoryManager.BcmIapInternalauditorRepository.Update(item);
                await apRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmIapInternalauditorDto>.SuccessAsync(_mapper.Map<BcmIapInternalauditorDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmIapInternalauditorDto>.FailAsync($"EXP in Remove at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            try
            {
                var item = await apRepositoryManager.BcmIapInternalauditorRepository.GetById(Id);
                if (item == null) return Result<BcmIapInternalauditorDto>.Fail($"--- there is no Data with this id: {Id}---");
                item.IsDeleted = true;
                item.ModifiedOn = DateTime.Now;
                item.ModifiedBy = session.UserId;
                apRepositoryManager.BcmIapInternalauditorRepository.Update(item);
                await apRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmIapInternalauditorDto>.SuccessAsync(_mapper.Map<BcmIapInternalauditorDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmIapInternalauditorDto>.FailAsync($"EXP in Remove at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult<BcmIapInternalauditorEditDto>> Update(BcmIapInternalauditorEditDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmIapInternalauditorEditDto>.FailAsync($"Error in {this.GetType()} : the passed entity IS NULL.");



            try
            {
                var item = await apRepositoryManager.BcmIapInternalauditorRepository.GetById(entity.Id);

                if (item == null) return await Result<BcmIapInternalauditorEditDto>.FailAsync($"--- there is no Data with this id: {entity.Id}---");
                item.ModifiedOn = DateTime.Now;
                item.ModifiedBy = session.UserId;

                _mapper.Map(entity, item);

                apRepositoryManager.BcmIapInternalauditorRepository.Update(item);
                await apRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmIapInternalauditorEditDto>.SuccessAsync(_mapper.Map<BcmIapInternalauditorEditDto>(item), "Item updated successfully");
            }
            catch (Exception exp)
            {
                Console.WriteLine($"EXP in Update at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
                return await Result<BcmIapInternalauditorEditDto>.FailAsync($"EXP in Update at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }
    }
}
