using AutoMapper;
using Logix.Application.Common;
using Logix.Application.DTOs.BCA;
using Logix.Application.Interfaces.IRepositories;
using Logix.Application.Interfaces.IServices.BCA;
using Logix.Application.Wrapper;
using Logix.Domain.BCA;
using Logix.Domain.BCM.BCA;


namespace Logix.Application.Services.BCA
{
    public class BcmBcaImprovementActionPlanService : GenericQueryService<BcmBcaImprovementActionPlan, BcmBcaImprovementActionPlanDto, BcmBcaImprovementActionPlanVw>, IBcmBcaImprovementActionPlanService
    {


        private readonly IBcaRepositoryManager bcaRepositoryManager;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;
        private readonly ILocalizationService localization;


        public BcmBcaImprovementActionPlanService(IQueryRepository<BcmBcaImprovementActionPlan> queryRepository, IBcaRepositoryManager bcaRepositoryManager, IMapper mapper, ISessionHelper session, ILocalizationService localization) : base(queryRepository, mapper)
        {


            this.bcaRepositoryManager = bcaRepositoryManager;
            this._mapper = mapper;

            this.session = session;
            this.localization = localization;

        }

        public async Task<IResult<BcmBcaImprovementActionPlanDto>> Add(BcmBcaImprovementActionPlanDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmBcaImprovementActionPlanDto>.FailAsync($"Error in Add of: {this.GetType()}, the passed entity is NULL !!!.");

            try
            {

                var item = _mapper.Map<BcmBcaImprovementActionPlan>(entity);
                item.CreateBy = session.UserId;
                item.CreateOn = DateTime.Now;

                var newEntity = await bcaRepositoryManager.BcmBcaImprovementActionPlanRepository.AddAndReturn(item);

                await bcaRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                var entityMap = _mapper.Map<BcmBcaImprovementActionPlanDto>(newEntity);


                return await Result<BcmBcaImprovementActionPlanDto>.SuccessAsync(entityMap, localization.GetResource1("AddSuccess"));
            }
            catch (Exception exc)
            {

                return await Result<BcmBcaImprovementActionPlanDto>.FailAsync($"EXP in {this.GetType()}, Meesage: {exc.Message}");
            }
        }

        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            try
            {
                var item = await bcaRepositoryManager.BcmBcaImprovementActionPlanRepository.GetById(Id);
                if (item == null) return Result<BcmBcaImprovementActionPlanDto>.Fail($"--- there is no Data with this id: {Id}---");
                item.IsDeleted = true;
                item.ModifiedOn = DateTime.Now;
                item.ModifiedBy = session.UserId;

                bcaRepositoryManager.BcmBcaImprovementActionPlanRepository.Update(item);
                await bcaRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmBcaImprovementActionPlanDto>.SuccessAsync(_mapper.Map<BcmBcaImprovementActionPlanDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmBcaImprovementActionPlanDto>.FailAsync($"EXP in Remove at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public async Task<IResult<BcmBcaImprovementActionPlanEditDto>> Update(BcmBcaImprovementActionPlanEditDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmBcaImprovementActionPlanEditDto>.FailAsync($"Error in {this.GetType()} : the passed entity IS NULL.");



            try
            {
                var item = await bcaRepositoryManager.BcmBcaImprovementActionPlanRepository.GetById(entity.Id);

                if (item == null) return await Result<BcmBcaImprovementActionPlanEditDto>.FailAsync($"--- there is no Data with this id: {entity.Id}---");
                item.ModifiedOn = DateTime.Now;
                item.ModifiedBy = session.UserId;

                _mapper.Map(entity, item);

                bcaRepositoryManager.BcmBcaImprovementActionPlanRepository.Update(item);
                await bcaRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmBcaImprovementActionPlanEditDto>.SuccessAsync(_mapper.Map<BcmBcaImprovementActionPlanEditDto>(item), "Item updated successfully");
            }
            catch (Exception exp)
            {
                Console.WriteLine($"EXP in Update at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
                return await Result<BcmBcaImprovementActionPlanEditDto>.FailAsync($"EXP in Update at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }
    }
}
