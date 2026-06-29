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
    public class BcmBcaImprovementActionPlanDetailService : GenericQueryService<BcmBcaImprovementActionPlanDetail, BcmBcaImprovementActionPlanDetailDto, BcmBcaImprovementActionPlanDetailsVw>, IBcmBcaImprovementActionPlanDetailService
    {


        private readonly IBcaRepositoryManager bcaRepositoryManager;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;
        private readonly ILocalizationService localization;


        public BcmBcaImprovementActionPlanDetailService(IQueryRepository<BcmBcaImprovementActionPlanDetail> queryRepository, IBcaRepositoryManager bcaRepositoryManager, IMapper mapper, ISessionHelper session, ILocalizationService localization) : base(queryRepository, mapper)
        {


            this.bcaRepositoryManager = bcaRepositoryManager;
            this._mapper = mapper;

            this.session = session;
            this.localization = localization;

        }

        public async Task<IResult<BcmBcaImprovementActionPlanDetailDto>> Add(BcmBcaImprovementActionPlanDetailDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmBcaImprovementActionPlanDetailDto>.FailAsync($"Error in Add of: {this.GetType()}, the passed entity is NULL !!!.");

            try
            {

                var item = _mapper.Map<BcmBcaImprovementActionPlanDetail>(entity);
                item.CreateBy = session.UserId;
                item.CreateOn = DateTime.Now;

                var newEntity = await bcaRepositoryManager.BcmBcaImprovementActionPlanDetailRepository.AddAndReturn(item);

                await bcaRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                var entityMap = _mapper.Map<BcmBcaImprovementActionPlanDetailDto>(newEntity);


                return await Result<BcmBcaImprovementActionPlanDetailDto>.SuccessAsync(entityMap, localization.GetResource1("AddSuccess"));
            }
            catch (Exception exc)
            {

                return await Result<BcmBcaImprovementActionPlanDetailDto>.FailAsync($"EXP in {this.GetType()}, Meesage: {exc.Message}");
            }
        }

        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            try
            {
                var item = await bcaRepositoryManager.BcmBcaImprovementActionPlanDetailRepository.GetById(Id);
                if (item == null) return Result<BcmBcaImprovementActionPlanDetailDto>.Fail($"--- there is no Data with this id: {Id}---");
                item.IsDeleted = true;
                item.ModifiedOn = DateTime.Now;
                item.ModifiedBy = session.UserId;
                bcaRepositoryManager.BcmBcaImprovementActionPlanDetailRepository.Update(item);
                await bcaRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmBcaImprovementActionPlanDetailDto>.SuccessAsync(_mapper.Map<BcmBcaImprovementActionPlanDetailDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmBcaImprovementActionPlanDetailDto>.FailAsync($"EXP in Remove at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            try
            {
                var item = await bcaRepositoryManager.BcmBcaImprovementActionPlanDetailRepository.GetById(Id);
                if (item == null) return Result<BcmBcaImprovementActionPlanDetailDto>.Fail($"--- there is no Data with this id: {Id}---");
                item.IsDeleted = true;
                item.ModifiedOn = DateTime.Now;
                item.ModifiedBy = session.UserId;
                bcaRepositoryManager.BcmBcaImprovementActionPlanDetailRepository.Update(item);
                await bcaRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmBcaImprovementActionPlanDetailDto>.SuccessAsync(_mapper.Map<BcmBcaImprovementActionPlanDetailDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmBcaImprovementActionPlanDetailDto>.FailAsync($"EXP in Remove at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult<BcmBcaImprovementActionPlanDetailEditDto>> Update(BcmBcaImprovementActionPlanDetailEditDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmBcaImprovementActionPlanDetailEditDto>.FailAsync($"Error in {this.GetType()} : the passed entity IS NULL.");



            try
            {
                var item = await bcaRepositoryManager.BcmBcaImprovementActionPlanDetailRepository.GetById(entity.Id);

                if (item == null) return await Result<BcmBcaImprovementActionPlanDetailEditDto>.FailAsync($"--- there is no Data with this id: {entity.Id}---");
                item.ModifiedOn = DateTime.Now;
                item.ModifiedBy = session.UserId;

                _mapper.Map(entity, item);

                bcaRepositoryManager.BcmBcaImprovementActionPlanDetailRepository.Update(item);
                await bcaRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmBcaImprovementActionPlanDetailEditDto>.SuccessAsync(_mapper.Map<BcmBcaImprovementActionPlanDetailEditDto>(item), "Item updated successfully");
            }
            catch (Exception exp)
            {
                Console.WriteLine($"EXP in Update at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
                return await Result<BcmBcaImprovementActionPlanDetailEditDto>.FailAsync($"EXP in Update at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }
    }
}
