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
    public class BcmIapTrainingscheduleService : GenericQueryService<BcmIapTrainingschedule, BcmIapTrainingscheduleDto, BcmIapTrainingschedule>, IBcmIapTrainingscheduleService
    {


        private readonly IBcmIAPRepositoryManager bcmiapRepositoryManager;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;
        private readonly ILocalizationService localization;


        public BcmIapTrainingscheduleService(IQueryRepository<BcmIapTrainingschedule> queryRepository, IBcmIAPRepositoryManager bcmiapRepositoryManager, IMapper mapper, ISessionHelper session, ILocalizationService localization) : base(queryRepository, mapper)
        {


            this.bcmiapRepositoryManager = bcmiapRepositoryManager;
            this._mapper = mapper;

            this.session = session;
            this.localization = localization;

        }

        public async Task<IResult<BcmIapTrainingscheduleDto>> Add(BcmIapTrainingscheduleDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmIapTrainingscheduleDto>.FailAsync($"Error in Add of: {this.GetType()}, the passed entity is NULL !!!.");

            try
            {

                var item = _mapper.Map<BcmIapTrainingschedule>(entity);
                item.CreateBy = session.UserId;
                item.CreateOn = DateTime.Now;

                var newEntity = await bcmiapRepositoryManager.BcmIapTrainingscheduleRepository.AddAndReturn(item);

                await bcmiapRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                var entityMap = _mapper.Map<BcmIapTrainingscheduleDto>(newEntity);


                return await Result<BcmIapTrainingscheduleDto>.SuccessAsync(entityMap, localization.GetResource1("AddSuccess"));
            }
            catch (Exception exc)
            {

                return await Result<BcmIapTrainingscheduleDto>.FailAsync($"EXP in {this.GetType()}, Meesage: {exc.Message}");
            }
        }

        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            try
            {
                var item = await bcmiapRepositoryManager.BcmIapTrainingscheduleRepository.GetById(Id);
                if (item == null) return Result<BcmIapTrainingscheduleDto>.Fail($"--- there is no Data with this id: {Id}---");
                item.IsDeleted = true;
                item.ModifiedOn = DateTime.Now;
                item.ModifiedBy = session.UserId;
                bcmiapRepositoryManager.BcmIapTrainingscheduleRepository.Update(item);
                await bcmiapRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmIapTrainingscheduleDto>.SuccessAsync(_mapper.Map<BcmIapTrainingscheduleDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmIapTrainingscheduleDto>.FailAsync($"EXP in Remove at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            try
            {
                var item = await bcmiapRepositoryManager.BcmIapTrainingscheduleRepository.GetById(Id);
                if (item == null) return Result<BcmIapTrainingscheduleDto>.Fail($"--- there is no Data with this id: {Id}---");
                item.IsDeleted = true;
                item.ModifiedOn = DateTime.Now;
                item.ModifiedBy = session.UserId;
                bcmiapRepositoryManager.BcmIapTrainingscheduleRepository.Update(item);
                await bcmiapRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmIapTrainingscheduleDto>.SuccessAsync(_mapper.Map<BcmIapTrainingscheduleDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmIapTrainingscheduleDto>.FailAsync($"EXP in Remove at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult<BcmIapTrainingscheduleEditDto>> Update(BcmIapTrainingscheduleEditDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmIapTrainingscheduleEditDto>.FailAsync($"Error in {this.GetType()} : the passed entity IS NULL.");



            try
            {
                var item = await bcmiapRepositoryManager.BcmIapTrainingscheduleRepository.GetById(entity.Id);

                if (item == null) return await Result<BcmIapTrainingscheduleEditDto>.FailAsync($"--- there is no Data with this id: {entity.Id}---");
                item.ModifiedOn = DateTime.Now;
                item.ModifiedBy = session.UserId;

                _mapper.Map(entity, item);

                bcmiapRepositoryManager.BcmIapTrainingscheduleRepository.Update(item);
                await bcmiapRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmIapTrainingscheduleEditDto>.SuccessAsync(_mapper.Map<BcmIapTrainingscheduleEditDto>(item), "Item updated successfully");
            }
            catch (Exception exp)
            {
                Console.WriteLine($"EXP in Update at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
                return await Result<BcmIapTrainingscheduleEditDto>.FailAsync($"EXP in Update at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }
    }

}
