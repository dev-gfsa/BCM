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
    public class BcmIapNcrauditorService : GenericQueryService<BcmIapNcrauditor, BcmIapNcrauditorDto, BcmIapNcrauditorsVw>, IBcmIapNcrauditorService
    {


        private readonly IBcmIAPRepositoryManager apRepositoryManager;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;
        private readonly ILocalizationService localization;


        public BcmIapNcrauditorService(IQueryRepository<BcmIapNcrauditor> queryRepository, IBcmIAPRepositoryManager apRepositoryManager, IMapper mapper, ISessionHelper session, ILocalizationService localization) : base(queryRepository, mapper)
        {


            this.apRepositoryManager = apRepositoryManager;
            this._mapper = mapper;

            this.session = session;
            this.localization = localization;

        }

        public async Task<IResult<BcmIapNcrauditorDto>> Add(BcmIapNcrauditorDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmIapNcrauditorDto>.FailAsync($"Error in Add of: {this.GetType()}, the passed entity is NULL !!!.");

            try
            {

                var item = _mapper.Map<BcmIapNcrauditor>(entity);
                item.CreateBy = session.UserId;
                item.CreateOn = DateTime.Now;

                var newEntity = await apRepositoryManager.BcmIapNcrauditorRepository.AddAndReturn(item);

                await apRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                var entityMap = _mapper.Map<BcmIapNcrauditorDto>(newEntity);


                return await Result<BcmIapNcrauditorDto>.SuccessAsync(entityMap, localization.GetResource1("AddSuccess"));
            }
            catch (Exception exc)
            {

                return await Result<BcmIapNcrauditorDto>.FailAsync($"EXP in {this.GetType()}, Meesage: {exc.Message}");
            }
        }

        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            try
            {
                var item = await apRepositoryManager.BcmIapNcrauditorRepository.GetById(Id);
                if (item == null) return Result<BcmIapNcrauditorDto>.Fail($"--- there is no Data with this id: {Id}---");
                item.IsDeleted = true;
                item.ModifiedOn = DateTime.Now;
                item.ModifiedBy = session.UserId;
                apRepositoryManager.BcmIapNcrauditorRepository.Update(item);
                await apRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmIapNcrauditorDto>.SuccessAsync(_mapper.Map<BcmIapNcrauditorDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmIapNcrauditorDto>.FailAsync($"EXP in Remove at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            try
            {
                var item = await apRepositoryManager.BcmIapNcrauditorRepository.GetById(Id);
                if (item == null) return Result<BcmIapNcrauditorDto>.Fail($"--- there is no Data with this id: {Id}---");
                item.IsDeleted = true;
                item.ModifiedOn = DateTime.Now;
                item.ModifiedBy = session.UserId;
                apRepositoryManager.BcmIapNcrauditorRepository.Update(item);
                await apRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmIapNcrauditorDto>.SuccessAsync(_mapper.Map<BcmIapNcrauditorDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmIapNcrauditorDto>.FailAsync($"EXP in Remove at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult<BcmIapNcrauditorEditDto>> Update(BcmIapNcrauditorEditDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmIapNcrauditorEditDto>.FailAsync($"Error in {this.GetType()} : the passed entity IS NULL.");



            try
            {
                var item = await apRepositoryManager.BcmIapNcrauditorRepository.GetById(entity.Id);

                if (item == null) return await Result<BcmIapNcrauditorEditDto>.FailAsync($"--- there is no Data with this id: {entity.Id}---");
                item.ModifiedOn = DateTime.Now;
                item.ModifiedBy = session.UserId;

                _mapper.Map(entity, item);

                apRepositoryManager.BcmIapNcrauditorRepository.Update(item);
                await apRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmIapNcrauditorEditDto>.SuccessAsync(_mapper.Map<BcmIapNcrauditorEditDto>(item), "Item updated successfully");
            }
            catch (Exception exp)
            {
                Console.WriteLine($"EXP in Update at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
                return await Result<BcmIapNcrauditorEditDto>.FailAsync($"EXP in Update at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }
    }

}
