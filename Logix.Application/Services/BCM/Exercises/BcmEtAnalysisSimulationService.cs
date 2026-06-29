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
    public class BcmEtAnalysisSimulationService : GenericQueryService<BcmEtAnalysisSimulation, BcmEtAnalysisSimulationDto, BcmEtAnalysisSimulation>, IBcmEtAnalysisSimulationService
    {
        private readonly IBCMExercisesManagerRepository _repositoryManager;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;
        public BcmEtAnalysisSimulationService(IQueryRepository<BcmEtAnalysisSimulation> queryRepository, IBCMExercisesManagerRepository bCMExcersiseManagerRepository, IMapper mapper, ISessionHelper session) : base(queryRepository, mapper)
        {
            this._repositoryManager = bCMExcersiseManagerRepository;
            this._mapper = mapper;
            this.session = session;
        }

        public async Task<IResult<BcmEtAnalysisSimulationAddDto>> Add(BcmEtAnalysisSimulationAddDto entity, CancellationToken cancellationToken = default)
        {
            try
            {

                var map = _mapper.Map<BcmEtAnalysisSimulation>(entity);
                map.IsDeleted = false;
                map.CreatedBy = session.UserId;
                map.CreatedOn = DateTime.UtcNow;

                var item = await _repositoryManager.BcmEtAnalysisSimulationRepository.AddAndReturn(map);
                await _repositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmEtAnalysisSimulationAddDto>.SuccessAsync(_mapper.Map<BcmEtAnalysisSimulationAddDto>(item), "succeeded Add");


            }
            catch (Exception ex)
            {
                return await Result<BcmEtAnalysisSimulationAddDto>.FailAsync($"{ex.Message}");
            }
        }

        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            var result = await _repositoryManager.BcmEtAnalysisSimulationRepository.GetById(Id);
            if (result == null) return await Result<BcmEtControlActionTeamDto>.FailAsync($"There is no data that has this identifier : {Id}");


            try
            {
                result.ModifiedBy = session.UserId;
                result.ModifiedOn = DateTime.UtcNow;
                result.IsDeleted = true;
                _repositoryManager.BcmEtAnalysisSimulationRepository.Update(result);
                await _repositoryManager.UnitOfWork.CompleteAsync(cancellationToken);
                return await Result<BcmEtAnalysisSimulationDto>.SuccessAsync(_mapper.Map<BcmEtAnalysisSimulationDto>(result), "succeeded Deleted");


            }
            catch (Exception exp)
            {
                return await Result<BcmEtAnalysisSimulationDto>.FailAsync($"EXP in Remove at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public async Task<IResult<BcmEtAnalysisSimulationEditDto>> Update(BcmEtAnalysisSimulationEditDto entity, CancellationToken cancellationToken = default)
        {
            var item = await _repositoryManager.BcmEtAnalysisSimulationRepository.GetById(entity.Id);
            if (item == null) return await Result<BcmEtAnalysisSimulationEditDto>.FailAsync($"There is no data that has this identifier : {entity.Id}");
            try
            {

                _mapper.Map(entity, item);
                item.ModifiedBy = session.UserId;
                item.ModifiedOn = DateTime.UtcNow;
                _repositoryManager.BcmEtAnalysisSimulationRepository.Update(item);
                await _repositoryManager.UnitOfWork.CompleteAsync(cancellationToken);
                return await Result<BcmEtAnalysisSimulationEditDto>.SuccessAsync(entity, $"succeeded Edit");

            }
            catch (Exception exp)
            {
                return await Result<BcmEtAnalysisSimulationEditDto>.FailAsync($"EXP in Edit at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }
    }
}
