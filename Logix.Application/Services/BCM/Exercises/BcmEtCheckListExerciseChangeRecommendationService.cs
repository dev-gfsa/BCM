using AutoMapper;
using Logix.Application.Common;
using Logix.Application.DTOs.BCM.Exercises;
using Logix.Application.Interfaces.IRepositories;
using Logix.Application.Interfaces.IRepositories.BCM;
using Logix.Application.Interfaces.IServices.BCM.Exercises;
using Logix.Application.Wrapper;
using Logix.Domain.BCM.Exercises;

namespace Logix.Application.Services.BCM.Exercises
{
    public class BcmEtCheckListExerciseChangeRecommendationService : GenericQueryService<BcmEtCheckListExerciseChangeRecommendation, BcmEtCheckListExerciseChangeRecommendationDto, BcmEtCheckListExerciseChangeRecommendation>, IBcmEtCheckListExerciseChangeRecommendationService
    {
        private readonly IBCMExercisesManagerRepository _repositoryManager;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;

        public BcmEtCheckListExerciseChangeRecommendationService(IQueryRepository<BcmEtCheckListExerciseChangeRecommendation> queryRepository, IBCMExercisesManagerRepository bCMExcersiseManagerRepository, IMapper mapper, ISessionHelper session) : base(queryRepository, mapper)
        {
            this._repositoryManager = bCMExcersiseManagerRepository;
            this._mapper = mapper;
            this.session = session;
        }


        public async Task<IResult<BcmEtCheckListExerciseChangeRecommendationAddDto>> Add(BcmEtCheckListExerciseChangeRecommendationAddDto entity, CancellationToken cancellationToken = default)
        {
            try
            {

                var map = _mapper.Map<BcmEtCheckListExerciseChangeRecommendation>(entity);
                map.IsDeleted = false;
                map.CreatedBy = session.UserId;
                map.CreatedOn = DateTime.UtcNow;

                var item = await _repositoryManager.BcmEtCheckListExerciseChangeRecommendationRepository.AddAndReturn(map);
                await _repositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmEtCheckListExerciseChangeRecommendationAddDto>.SuccessAsync(_mapper.Map<BcmEtCheckListExerciseChangeRecommendationAddDto>(item), "succeeded Add");


            }
            catch (Exception ex)
            {
                return await Result<BcmEtCheckListExerciseChangeRecommendationAddDto>.FailAsync($"{ex.Message}");
            }
        }

        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            var result = await _repositoryManager.BcmEtCheckListExerciseChangeRecommendationRepository.GetById(Id);
            if (result == null) return await Result<BcmEtCheckListExerciseChangeRecommendationDto>.FailAsync($"There is no data that has this identifier : {Id}");


            try
            {
                result.ModifiedBy = session.UserId;
                result.ModifiedOn = DateTime.UtcNow;
                result.IsDeleted = true;
                _repositoryManager.BcmEtCheckListExerciseChangeRecommendationRepository.Update(result);
                await _repositoryManager.UnitOfWork.CompleteAsync(cancellationToken);
                return await Result<BcmEtCheckListExerciseChangeRecommendationDto>.SuccessAsync(_mapper.Map<BcmEtCheckListExerciseChangeRecommendationDto>(result), "succeeded Deleted");


            }
            catch (Exception exp)
            {
                return await Result<BcmEtCheckListExerciseChangeRecommendationDto>.FailAsync($"EXP in Remove at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public async Task<IResult<BcmEtCheckListExerciseChangeRecommendationEditDto>> Update(BcmEtCheckListExerciseChangeRecommendationEditDto entity, CancellationToken cancellationToken = default)
        {
            var item = await _repositoryManager.BcmEtCheckListExerciseChangeRecommendationRepository.GetById(entity.Id);
            if (item == null) return await Result<BcmEtCheckListExerciseChangeRecommendationEditDto>.FailAsync($"There is no data that has this identifier : {entity.Id}");
            try
            {

                _mapper.Map(entity, item);
                item.ModifiedBy = session.UserId;
                item.ModifiedOn = DateTime.UtcNow;
                _repositoryManager.BcmEtCheckListExerciseChangeRecommendationRepository.Update(item);
                await _repositoryManager.UnitOfWork.CompleteAsync(cancellationToken);
                return await Result<BcmEtCheckListExerciseChangeRecommendationEditDto>.SuccessAsync(entity, $"succeeded Edit");

            }
            catch (Exception exp)
            {
                return await Result<BcmEtCheckListExerciseChangeRecommendationEditDto>.FailAsync($"EXP in Edit at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }
    }
}
