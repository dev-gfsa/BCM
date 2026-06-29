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
    public class BcmEtSimTestChangeRecommendationService : GenericQueryService<BcmEtSimTestChangeRecommendation, BcmEtSimTestChangeRecommendationDto, BcmEtSimTestChangeRecommendation>, IBcmEtSimTestChangeRecommendationService
    {
        private readonly IBCMExercisesManagerRepository _repositoryManager;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;
        public BcmEtSimTestChangeRecommendationService(IQueryRepository<BcmEtSimTestChangeRecommendation> queryRepository, IBCMExercisesManagerRepository bCMExcersiseManagerRepository, IMapper mapper, ISessionHelper session) : base(queryRepository, mapper)
        {
            this._repositoryManager = bCMExcersiseManagerRepository;
            this._mapper = mapper;
            this.session = session;
        }

        public async Task<IResult<BcmEtSimTestChangeRecommendationAddDto>> Add(BcmEtSimTestChangeRecommendationAddDto entity, CancellationToken cancellationToken = default)
        {

            try
            {

                var map = _mapper.Map<BcmEtSimTestChangeRecommendation>(entity);
                map.IsDeleted = false;
                map.CreatedBy = session.UserId;
                map.CreatedOn = DateTime.UtcNow;

                var item = await _repositoryManager.BcmEtSimTestChangeRecommendationRepository.AddAndReturn(map);
                await _repositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmEtSimTestChangeRecommendationAddDto>.SuccessAsync(_mapper.Map<BcmEtSimTestChangeRecommendationAddDto>(item), "succeeded Add");


            }
            catch (Exception ex)
            {
                return await Result<BcmEtSimTestChangeRecommendationAddDto>.FailAsync($"{ex.Message}");
            }
        }

        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            var result = await _repositoryManager.BcmEtSimTestChangeRecommendationRepository.GetById(Id);
            if (result == null) return await Result<BcmEtSimTestChangeRecommendationDto>.FailAsync($"There is no data that has this identifier : {Id}");


            try
            {
                result.ModifiedBy = session.UserId;
                result.ModifiedOn = DateTime.UtcNow;
                result.IsDeleted = true;
                _repositoryManager.BcmEtSimTestChangeRecommendationRepository.Update(result);
                await _repositoryManager.UnitOfWork.CompleteAsync(cancellationToken);
                return await Result<BcmEtSimTestChangeRecommendationDto>.SuccessAsync(_mapper.Map<BcmEtSimTestChangeRecommendationDto>(result), "succeeded Deleted");


            }
            catch (Exception exp)
            {
                return await Result<BcmEtSimTestChangeRecommendationDto>.FailAsync($"EXP in Remove at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public async Task<IResult<BcmEtSimTestChangeRecommendationEditDto>> Update(BcmEtSimTestChangeRecommendationEditDto entity, CancellationToken cancellationToken = default)
        {
            var item = await _repositoryManager.BcmEtSimTestChangeRecommendationRepository.GetById(entity.Id);
            if (item == null) return await Result<BcmEtSimTestChangeRecommendationEditDto>.FailAsync($"There is no data that has this identifier : {entity.Id}");
            try
            {

                _mapper.Map(entity, item);
                item.ModifiedBy = session.UserId;
                item.ModifiedOn = DateTime.UtcNow;
                _repositoryManager.BcmEtSimTestChangeRecommendationRepository.Update(item);
                await _repositoryManager.UnitOfWork.CompleteAsync(cancellationToken);
                return await Result<BcmEtSimTestChangeRecommendationEditDto>.SuccessAsync(entity, $"succeeded Edit");

            }
            catch (Exception exp)
            {
                return await Result<BcmEtSimTestChangeRecommendationEditDto>.FailAsync($"EXP in Edit at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }
    }
}
