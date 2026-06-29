using AutoMapper;
using Logix.Application.Common;
using Logix.Application.DTOs.BCM.Risk;
using Logix.Application.Interfaces.IRepositories;
using Logix.Application.Interfaces.IRepositories.BCM;
using Logix.Application.Interfaces.IServices.BCM.Risk;
using Logix.Application.Wrapper;
using Logix.Domain.BCM.Risk;

namespace Logix.Application.Services.BCM.Risk
{
    public class BcmRiskMitigationPlanStatusService : GenericQueryService<BcmRiskMitigationPlanStatus, BcmRiskMitigationPlanStatusDto, BcmRiskMitigationPlanStatus>, IBcmRiskMitigationPlanStatusService
    {


        private readonly IBcmRiskRepositoryManager bcmRiskRepositoryManager;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;
        private readonly ILocalizationService localization;


        public BcmRiskMitigationPlanStatusService(IQueryRepository<BcmRiskMitigationPlanStatus> queryRepository, IBcmRiskRepositoryManager bcmRiskRepositoryManager, IMapper mapper, ISessionHelper session, ILocalizationService localization) : base(queryRepository, mapper)
        {


            this.bcmRiskRepositoryManager = bcmRiskRepositoryManager;
            this._mapper = mapper;

            this.session = session;
            this.localization = localization;

        }

        public async Task<IResult<BcmRiskMitigationPlanStatusDto>> Add(BcmRiskMitigationPlanStatusDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmRiskMitigationPlanStatusDto>.FailAsync($"Error in Add of: {this.GetType()}, the passed entity is NULL !!!.");

            try
            {

                var item = _mapper.Map<BcmRiskMitigationPlanStatus>(entity);
                item.CreateBy = session.UserId;
                item.CreateOn = DateTime.Now;

                var newEntity = await bcmRiskRepositoryManager.BcmRiskMitigationPlanStatusRepository.AddAndReturn(item);

                await bcmRiskRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                var entityMap = _mapper.Map<BcmRiskMitigationPlanStatusDto>(newEntity);


                return await Result<BcmRiskMitigationPlanStatusDto>.SuccessAsync(entityMap, localization.GetResource1("AddSuccess"));
            }
            catch (Exception exc)
            {

                return await Result<BcmRiskMitigationPlanStatusDto>.FailAsync($"EXP in {this.GetType()}, Meesage: {exc.Message}");
            }
        }

        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            try
            {
                var item = await bcmRiskRepositoryManager.BcmRiskMitigationPlanStatusRepository.GetById(Id);
                if (item == null) return Result<BcmRiskMitigationPlanStatusDto>.Fail($"--- there is no Data with this id: {Id}---");
                item.IsDeleted = true;
                item.ModifiedOn = DateTime.Now;
                item.ModifiedBy = session.UserId;
                bcmRiskRepositoryManager.BcmRiskMitigationPlanStatusRepository.Update(item);
                await bcmRiskRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmRiskMitigationPlanStatusDto>.SuccessAsync(_mapper.Map<BcmRiskMitigationPlanStatusDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmRiskMitigationPlanStatusDto>.FailAsync($"EXP in Remove at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            try
            {
                var item = await bcmRiskRepositoryManager.BcmRiskMitigationPlanStatusRepository.GetById(Id);
                if (item == null) return Result<BcmRiskDto>.Fail($"--- there is no Data with this id: {Id}---");
                item.IsDeleted = true;
                item.ModifiedOn = DateTime.Now;
                item.ModifiedBy = session.UserId;
                bcmRiskRepositoryManager.BcmRiskMitigationPlanStatusRepository.Update(item);
                await bcmRiskRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmRiskMitigationPlanStatusDto>.SuccessAsync(_mapper.Map<BcmRiskMitigationPlanStatusDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmRiskMitigationPlanStatusDto>.FailAsync($"EXP in Remove at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult<BcmRiskMitigationPlanStatusEditDto>> Update(BcmRiskMitigationPlanStatusEditDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmRiskMitigationPlanStatusEditDto>.FailAsync($"Error in {this.GetType()} : the passed entity IS NULL.");



            try
            {
                var item = await bcmRiskRepositoryManager.BcmRiskMitigationPlanStatusRepository.GetById(entity.Id);

                if (item == null) return await Result<BcmRiskMitigationPlanStatusEditDto>.FailAsync($"--- there is no Data with this id: {entity.Id}---");
                item.ModifiedOn = DateTime.Now;
                item.ModifiedBy = session.UserId;

                _mapper.Map(entity, item);

                bcmRiskRepositoryManager.BcmRiskMitigationPlanStatusRepository.Update(item);
                await bcmRiskRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmRiskMitigationPlanStatusEditDto>.SuccessAsync(_mapper.Map<BcmRiskMitigationPlanStatusEditDto>(item), "Item updated successfully");
            }
            catch (Exception exp)
            {
                Console.WriteLine($"EXP in Update at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
                return await Result<BcmRiskMitigationPlanStatusEditDto>.FailAsync($"EXP in Update at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }
    }
}
