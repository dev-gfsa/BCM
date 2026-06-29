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
    public class BcmBcaImprovementActionPlanReviewerService : GenericQueryService<BcmBcaImprovementActionPlanReviewer, BcmBcaImprovementActionPlanReviewerDto, BcmBcaImprovementActionPlanReviewersVw>, IBcmBcaImprovementActionPlanReviewerService
    {


        private readonly IBcaRepositoryManager bcaRepositoryManager;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;
        private readonly ILocalizationService localization;


        public BcmBcaImprovementActionPlanReviewerService(IQueryRepository<BcmBcaImprovementActionPlanReviewer> queryRepository, IBcaRepositoryManager bcaRepositoryManager, IMapper mapper, ISessionHelper session, ILocalizationService localization) : base(queryRepository, mapper)
        {


            this.bcaRepositoryManager = bcaRepositoryManager;
            this._mapper = mapper;

            this.session = session;
            this.localization = localization;

        }

        public async Task<IResult<BcmBcaImprovementActionPlanReviewerDto>> Add(BcmBcaImprovementActionPlanReviewerDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmBcaImprovementActionPlanReviewerDto>.FailAsync($"Error in Add of: {this.GetType()}, the passed entity is NULL !!!.");

            try
            {

                var item = _mapper.Map<BcmBcaImprovementActionPlanReviewer>(entity);
                item.CreateBy = session.UserId;
                item.CreateOn = DateTime.Now;

                var newEntity = await bcaRepositoryManager.BcmBcaImprovementActionPlanReviewerRepository.AddAndReturn(item);

                await bcaRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                var entityMap = _mapper.Map<BcmBcaImprovementActionPlanReviewerDto>(newEntity);


                return await Result<BcmBcaImprovementActionPlanReviewerDto>.SuccessAsync(entityMap, localization.GetResource1("AddSuccess"));
            }
            catch (Exception exc)
            {

                return await Result<BcmBcaImprovementActionPlanReviewerDto>.FailAsync($"EXP in {this.GetType()}, Meesage: {exc.Message}");
            }
        }

        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            try
            {
                var item = await bcaRepositoryManager.BcmBcaImprovementActionPlanReviewerRepository.GetById(Id);
                if (item == null) return Result<BcmBcaImprovementActionPlanReviewerDto>.Fail($"--- there is no Data with this id: {Id}---");
                item.IsDeleted = true;
                item.ModifiedOn = DateTime.Now;
                item.ModifiedBy = session.UserId;
                bcaRepositoryManager.BcmBcaImprovementActionPlanReviewerRepository.Update(item);
                await bcaRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmBcaImprovementActionPlanReviewerDto>.SuccessAsync(_mapper.Map<BcmBcaImprovementActionPlanReviewerDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmBcaImprovementActionPlanReviewerDto>.FailAsync($"EXP in Remove at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            try
            {
                var item = await bcaRepositoryManager.BcmBcaImprovementActionPlanReviewerRepository.GetById(Id);
                if (item == null) return Result<BcmBcaImprovementActionPlanReviewerDto>.Fail($"--- there is no Data with this id: {Id}---");
                item.IsDeleted = true;
                item.ModifiedOn = DateTime.Now;
                item.ModifiedBy = session.UserId;
                bcaRepositoryManager.BcmBcaImprovementActionPlanReviewerRepository.Update(item);
                await bcaRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmBcaImprovementActionPlanReviewerDto>.SuccessAsync(_mapper.Map<BcmBcaImprovementActionPlanReviewerDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmBcaImprovementActionPlanReviewerDto>.FailAsync($"EXP in Remove at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult<BcmBcaImprovementActionPlanReviewerEditDto>> Update(BcmBcaImprovementActionPlanReviewerEditDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmBcaImprovementActionPlanReviewerEditDto>.FailAsync($"Error in {this.GetType()} : the passed entity IS NULL.");



            try
            {
                var item = await bcaRepositoryManager.BcmBcaImprovementActionPlanReviewerRepository.GetById(entity.Id);

                if (item == null) return await Result<BcmBcaImprovementActionPlanReviewerEditDto>.FailAsync($"--- there is no Data with this id: {entity.Id}---");
                item.ModifiedOn = DateTime.Now;
                item.ModifiedBy = session.UserId;

                _mapper.Map(entity, item);

                bcaRepositoryManager.BcmBcaImprovementActionPlanReviewerRepository.Update(item);
                await bcaRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmBcaImprovementActionPlanReviewerEditDto>.SuccessAsync(_mapper.Map<BcmBcaImprovementActionPlanReviewerEditDto>(item), "Item updated successfully");
            }
            catch (Exception exp)
            {
                Console.WriteLine($"EXP in Update at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
                return await Result<BcmBcaImprovementActionPlanReviewerEditDto>.FailAsync($"EXP in Update at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }
    }
}
