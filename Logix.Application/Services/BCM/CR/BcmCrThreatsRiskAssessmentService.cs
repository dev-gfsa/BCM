using AutoMapper;
using Logix.Application.Common;
using Logix.Application.DTOs.BCM.CR;
using Logix.Application.Interfaces.IRepositories;
using Logix.Application.Interfaces.IRepositories.BCM;
using Logix.Application.Interfaces.IServices.BCM.CR;
using Logix.Application.Wrapper;
using Logix.Domain.BCM.BCM_CR;

namespace Logix.Application.Services.BCM.CR
{



    public class BcmCrThreatsRiskAssessmentService : GenericQueryService<BcmCrThreatsRiskAssessment, BcmCrThreatsRiskAssessmentDto, BcmCrThreatsRiskAssessmentVw>, IBcmCrThreatsRiskAssessmentService //BcmCrThreatsRiskAssessment 
    {
        private readonly IBCMCRRepositoryManager _bCMCrThRiskAssRepositoryManager;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;
        public BcmCrThreatsRiskAssessmentService(IQueryRepository<BcmCrThreatsRiskAssessment> queryRepository, IBCMCRRepositoryManager crThRiskAssRepositoryManager, IMapper mapper, ISessionHelper session) : base(queryRepository, mapper)
        {
            _bCMCrThRiskAssRepositoryManager = crThRiskAssRepositoryManager;
            _mapper = mapper;
            this.session = session;
        }
        public async Task<IResult<BcmCrThreatsRiskAssessmentAddDto>> Add(BcmCrThreatsRiskAssessmentAddDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmCrThreatsRiskAssessmentAddDto>.FailAsync($"Error in Add of: {GetType()}, the passed entity is NULL !!!.");

            try
            {
                var item = _mapper.Map<BcmCrThreatsRiskAssessment>(entity);

                item.CreatedBy = session.UserId;
                item.CreatedOn = DateTime.UtcNow;

                var newEntity = await _bCMCrThRiskAssRepositoryManager.BcmCrThreatsRiskAssessmentRepository.AddAndReturn(item);

                await _bCMCrThRiskAssRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                var entityMap = _mapper.Map<BcmCrThreatsRiskAssessmentAddDto>(newEntity);


                return await Result<BcmCrThreatsRiskAssessmentAddDto>.SuccessAsync(entityMap, "item added successfully");
            }
            catch (Exception exc)
            {

                return await Result<BcmCrThreatsRiskAssessmentAddDto>.FailAsync($"EXP in {GetType()}, Meesage: {exc.Message}");
            }

        }

        public async Task<IResult<BcmCrThreatsRiskAssessmentEditDto>> Update(BcmCrThreatsRiskAssessmentEditDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmCrThreatsRiskAssessmentEditDto>.FailAsync($"Error in {GetType()} : the passed entity IS NULL.");

            var item = await _bCMCrThRiskAssRepositoryManager.BcmCrThreatsRiskAssessmentRepository.GetById(entity.Id);

            if (item == null) return await Result<BcmCrThreatsRiskAssessmentEditDto>.FailAsync($"--- there is no Data with this id: {entity.Id}---");

            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _mapper.Map(entity, item);

            _bCMCrThRiskAssRepositoryManager.BcmCrThreatsRiskAssessmentRepository.Update(item);

            try
            {
                await _bCMCrThRiskAssRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmCrThreatsRiskAssessmentEditDto>.SuccessAsync(_mapper.Map<BcmCrThreatsRiskAssessmentEditDto>(item), "Item updated successfully");
            }
            catch (Exception exp)
            {
                Console.WriteLine($"EXP in Update at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
                return await Result<BcmCrThreatsRiskAssessmentEditDto>.FailAsync($"EXP in Update at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            var item = await _bCMCrThRiskAssRepositoryManager.BcmCrThreatsRiskAssessmentRepository.GetById(Id);
            if (item == null) return Result<BcmCrThreatsRiskAssessmentDto>.Fail($"--- there is no Data with this id: {Id}---");
            item.IsDeleted = true;
            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _bCMCrThRiskAssRepositoryManager.BcmCrThreatsRiskAssessmentRepository.Update(item);
            try
            {
                await _bCMCrThRiskAssRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmCrThreatsRiskAssessmentDto>.SuccessAsync(_mapper.Map<BcmCrThreatsRiskAssessmentDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmCrThreatsRiskAssessmentDto>.FailAsync($"EXP in Remove at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }


        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            var item = await _bCMCrThRiskAssRepositoryManager.BcmCrThreatsRiskAssessmentRepository.GetById(Id);
            if (item == null) return Result<BcmCrThreatsRiskAssessmentDto>.Fail($"--- there is no Data with this id: {Id}---");

            item.IsDeleted = true;
            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _bCMCrThRiskAssRepositoryManager.BcmCrThreatsRiskAssessmentRepository.Update(item);
            try
            {
                await _bCMCrThRiskAssRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmCrThreatsRiskAssessmentDto>.SuccessAsync(_mapper.Map<BcmCrThreatsRiskAssessmentDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmCrThreatsRiskAssessmentDto>.FailAsync($"EXP in Remove at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }
    }
}
