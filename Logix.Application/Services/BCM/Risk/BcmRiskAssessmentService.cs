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
    public class BcmRiskAssessmentService : GenericQueryService<BcmRiskAssessment, BcmRiskAssessmentDto, BcmRiskAssessment>, IBcmRiskAssessmentService
    {


        private readonly IBcmRiskRepositoryManager bcmRiskRepositoryManager;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;
        private readonly ILocalizationService localization;


        public BcmRiskAssessmentService(IQueryRepository<BcmRiskAssessment> queryRepository, IBcmRiskRepositoryManager bcmRiskRepositoryManager, IMapper mapper, ISessionHelper session, ILocalizationService localization) : base(queryRepository, mapper)
        {


            this.bcmRiskRepositoryManager = bcmRiskRepositoryManager;
            this._mapper = mapper;

            this.session = session;
            this.localization = localization;

        }

        public async Task<IResult<BcmRiskAssessmentDto>> Add(BcmRiskAssessmentDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmRiskAssessmentDto>.FailAsync($"Error in Add of: {this.GetType()}, the passed entity is NULL !!!.");

            try
            {

                var item = _mapper.Map<BcmRiskAssessment>(entity);
                item.CreateBy = session.UserId;
                item.CreateOn = DateTime.Now;

                var newEntity = await bcmRiskRepositoryManager.BcmRiskAssessmentRepository.AddAndReturn(item);

                await bcmRiskRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                var entityMap = _mapper.Map<BcmRiskAssessmentDto>(newEntity);


                return await Result<BcmRiskAssessmentDto>.SuccessAsync(entityMap, localization.GetResource1("AddSuccess"));
            }
            catch (Exception exc)
            {

                return await Result<BcmRiskAssessmentDto>.FailAsync($"EXP in {this.GetType()}, Meesage: {exc.Message}");
            }
        }

        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            try
            {
                var item = await bcmRiskRepositoryManager.BcmRiskAssessmentRepository.GetById(Id);
                if (item == null) return Result<BcmRiskAssessmentDto>.Fail($"--- there is no Data with this id: {Id}---");
                item.IsDeleted = true;
                item.ModifiedOn = DateTime.Now;
                item.ModifiedBy = session.UserId;
                bcmRiskRepositoryManager.BcmRiskAssessmentRepository.Update(item);
                await bcmRiskRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmRiskAssessmentDto>.SuccessAsync(_mapper.Map<BcmRiskAssessmentDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmRiskAssessmentDto>.FailAsync($"EXP in Remove at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            try
            {
                var item = await bcmRiskRepositoryManager.BcmRiskAssessmentRepository.GetById(Id);
                if (item == null) return Result<BcmRiskAssessmentDto>.Fail($"--- there is no Data with this id: {Id}---");
                item.IsDeleted = true;
                item.ModifiedOn = DateTime.Now;
                item.ModifiedBy = session.UserId;
                bcmRiskRepositoryManager.BcmRiskAssessmentRepository.Update(item);
                await bcmRiskRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmRiskAssessmentDto>.SuccessAsync(_mapper.Map<BcmRiskAssessmentDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmRiskAssessmentDto>.FailAsync($"EXP in Remove at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult<BcmRiskAssessmentEditDto>> Update(BcmRiskAssessmentEditDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmRiskAssessmentEditDto>.FailAsync($"Error in {this.GetType()} : the passed entity IS NULL.");
            try
            {
                var item = await bcmRiskRepositoryManager.BcmRiskAssessmentRepository.GetById(entity.Id);

                if (item == null) return await Result<BcmRiskAssessmentEditDto>.FailAsync($"--- there is no Data with this id: {entity.Id}---");
                item.ModifiedOn = DateTime.Now;
                item.ModifiedBy = session.UserId;

                _mapper.Map(entity, item);

                bcmRiskRepositoryManager.BcmRiskAssessmentRepository.Update(item);
                await bcmRiskRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmRiskAssessmentEditDto>.SuccessAsync(_mapper.Map<BcmRiskAssessmentEditDto>(item), "Item updated successfully");
            }
            catch (Exception exp)
            {
                Console.WriteLine($"EXP in Update at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
                return await Result<BcmRiskAssessmentEditDto>.FailAsync($"EXP in Update at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult> UpdateStatus(long Id, string status, CancellationToken cancellationToken = default)
        {
            var item = await bcmRiskRepositoryManager.BcmRiskAssessmentRepository.GetOne(f => f.Id == Id);
            if (item == null) return Result<BcmRiskAssessmentStatusEditDto>.Fail(localization.GetMessagesResource("NoIdInUpdate"));
            try
            {
                item.status = status;
                item.ModifiedBy = session.UserId;
                item.ModifiedOn = DateTime.Now;

                bcmRiskRepositoryManager.BcmRiskAssessmentRepository.Update(item);
                await bcmRiskRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);
                return await Result.SuccessAsync("record Update");
            }
            catch (Exception exp)
            {
                return await Result.FailAsync($"EXP in Remove at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }


    }
}
