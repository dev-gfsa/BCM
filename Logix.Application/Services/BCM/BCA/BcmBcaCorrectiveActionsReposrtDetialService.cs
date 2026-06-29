using System.Globalization;
using AutoMapper;
using Logix.Application.Common;
using Logix.Application.DTOs.BCM.BCA;
using Logix.Application.Interfaces.IRepositories;
using Logix.Application.Interfaces.IServices.BCA;
using Logix.Application.Wrapper;
using Logix.Domain.BCM.BCA;

namespace Logix.Application.Services.BCA
{
    public class BcmBcaCorrectiveActionsReposrtDetialService : GenericQueryService<BcmBcaCorrectiveActionsReposrtDetial, BcmBcaCorrectiveActionsReposrtDetialDto, BcmBcaCorrectiveActionsReposrtDetial>, IBcmBcaCorrectiveActionsReposrtDetialService
    {


        private readonly IBcaRepositoryManager bcaRepositoryManager;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;
        private readonly ILocalizationService localization;


        public BcmBcaCorrectiveActionsReposrtDetialService(IQueryRepository<BcmBcaCorrectiveActionsReposrtDetial> queryRepository, IBcaRepositoryManager bcaRepositoryManager, IMapper mapper, ISessionHelper session, ILocalizationService localization) : base(queryRepository, mapper)
        {


            this.bcaRepositoryManager = bcaRepositoryManager;
            this._mapper = mapper;

            this.session = session;
            this.localization = localization;

        }

        public async Task<IResult<BcmBcaCorrectiveActionsReposrtDetialDto>> Add(BcmBcaCorrectiveActionsReposrtDetialDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmBcaCorrectiveActionsReposrtDetialDto>.FailAsync($"Error in Add of: {this.GetType()}, the passed entity is NULL !!!.");

            try
            {

                var item = _mapper.Map<BcmBcaCorrectiveActionsReposrtDetial>(entity);
                item.CreateBy = session.UserId;
                item.CreateOn = DateTime.Now;
                if (!string.IsNullOrEmpty(entity.StringReviewActionTakenDate))
                {
                    DateTime date = DateTime.ParseExact(entity.StringReviewActionTakenDate, "yyyy/MM/dd", CultureInfo.InvariantCulture);
                    item.ReviewActionTakenDate = date;
                }
                if (!string.IsNullOrEmpty(entity.StringCorrectiveActionDate))
                {
                    DateTime date = DateTime.ParseExact(entity.StringCorrectiveActionDate, "yyyy/MM/dd", CultureInfo.InvariantCulture);
                    item.CorrectiveActionDate = date;
                }

                var newEntity = await bcaRepositoryManager.BcmBcaCorrectiveActionsReposrtDetialRepository.AddAndReturn(item);

                await bcaRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                var entityMap = _mapper.Map<BcmBcaCorrectiveActionsReposrtDetialDto>(newEntity);


                return await Result<BcmBcaCorrectiveActionsReposrtDetialDto>.SuccessAsync(entityMap, localization.GetResource1("AddSuccess"));
            }
            catch (Exception exc)
            {

                return await Result<BcmBcaCorrectiveActionsReposrtDetialDto>.FailAsync($"EXP in {this.GetType()}, Meesage: {exc.Message}");
            }
        }

        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            try
            {
                var item = await bcaRepositoryManager.BcmBcaCorrectiveActionsReposrtDetialRepository.GetById(Id);
                if (item == null) return Result<BcmBcaCorrectiveActionsReposrtDetialDto>.Fail($"--- there is no Data with this id: {Id}---");
                item.IsDeleted = true;
                item.ModifiedOn = DateTime.Now;
                item.ModifiedBy = session.UserId;
                bcaRepositoryManager.BcmBcaCorrectiveActionsReposrtDetialRepository.Update(item);
                await bcaRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmBcaCorrectiveActionsReposrtDetialDto>.SuccessAsync(_mapper.Map<BcmBcaCorrectiveActionsReposrtDetialDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmBcaCorrectiveActionsReposrtDetialDto>.FailAsync($"EXP in Remove at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            try
            {
                var item = await bcaRepositoryManager.BcmBcaImprovementActionPlanDetailRepository.GetById(Id);
                if (item == null) return Result<BcmBcaCorrectiveActionsReposrtDetialDto>.Fail($"--- there is no Data with this id: {Id}---");
                item.IsDeleted = true;
                item.ModifiedOn = DateTime.Now;
                item.ModifiedBy = session.UserId;
                bcaRepositoryManager.BcmBcaImprovementActionPlanDetailRepository.Update(item);
                await bcaRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmBcaCorrectiveActionsReposrtDetialDto>.SuccessAsync(_mapper.Map<BcmBcaCorrectiveActionsReposrtDetialDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmBcaCorrectiveActionsReposrtDetialDto>.FailAsync($"EXP in Remove at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult<BcmBcaCorrectiveActionsReposrtDetialEditDto>> Update(BcmBcaCorrectiveActionsReposrtDetialEditDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmBcaCorrectiveActionsReposrtDetialEditDto>.FailAsync($"Error in {this.GetType()} : the passed entity IS NULL.");



            try
            {
                var item = await bcaRepositoryManager.BcmBcaCorrectiveActionsReposrtDetialRepository.GetById(entity.Id);

                if (item == null) return await Result<BcmBcaCorrectiveActionsReposrtDetialEditDto>.FailAsync($"--- there is no Data with this id: {entity.Id}---");
                item.ModifiedOn = DateTime.Now;
                item.ModifiedBy = session.UserId;

                _mapper.Map(entity, item);

                bcaRepositoryManager.BcmBcaCorrectiveActionsReposrtDetialRepository.Update(item);
                await bcaRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmBcaCorrectiveActionsReposrtDetialEditDto>.SuccessAsync(_mapper.Map<BcmBcaCorrectiveActionsReposrtDetialEditDto>(item), "Item updated successfully");
            }
            catch (Exception exp)
            {
                Console.WriteLine($"EXP in Update at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
                return await Result<BcmBcaCorrectiveActionsReposrtDetialEditDto>.FailAsync($"EXP in Update at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }
    }
}