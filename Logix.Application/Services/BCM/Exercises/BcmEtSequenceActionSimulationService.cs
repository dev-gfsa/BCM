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
    public class BcmEtSequenceActionSimulationService : GenericQueryService<BcmEtSequenceActionSimulation, BcmEtSequenceActionSimulationDto, BcmEtSequenceActionSimulation>, IBcmEtSequenceActionSimulationService
    {
        private readonly IBCMExercisesManagerRepository _repositoryManager;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;
        public BcmEtSequenceActionSimulationService(IQueryRepository<BcmEtSequenceActionSimulation> queryRepository, IBCMExercisesManagerRepository bCMExcersiseManagerRepository, IMapper mapper, ISessionHelper session) : base(queryRepository, mapper)
        {
            this._repositoryManager = bCMExcersiseManagerRepository;
            this._mapper = mapper;
            this.session = session;
        }

        public async Task<IResult<BcmEtSequenceActionSimulationAddDto>> Add(BcmEtSequenceActionSimulationAddDto entity, CancellationToken cancellationToken = default)
        {
            try
            {

                var tem = new BcmEtSequenceActionSimulation()
                {

                    Activity = entity.Activity,
                    StartTime = TimeSpan.Parse(entity.StartTime),
                    EndTime = TimeSpan.Parse(entity.EndTime),
                    SimTestMethodId = entity.SimTestMethodId,
                    IsDeleted = false,
                    CreatedBy = session.UserId,
                    CreatedOn = DateTime.UtcNow,
                };


                //var map = _mapper.Map<BcmEtSequenceActionSimulation>(entity);
                //map.IsDeleted = false;
                //map.CreatedBy = session.UserId;
                //map.CreatedOn = DateTime.UtcNow;

                var item = await _repositoryManager.BcmEtSequenceActionSimulationRepository.AddAndReturn(tem);
                await _repositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmEtSequenceActionSimulationAddDto>.SuccessAsync(_mapper.Map<BcmEtSequenceActionSimulationAddDto>(item), "succeeded Add");


            }
            catch (Exception ex)
            {
                return await Result<BcmEtSequenceActionSimulationAddDto>.FailAsync($"{ex.Message}");
            }
        }

        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            var result = await _repositoryManager.BcmEtSequenceActionSimulationRepository.GetById(Id);
            if (result == null) return await Result<BcmEtSequenceActionSimulationDto>.FailAsync($"There is no data that has this identifier : {Id}");


            try
            {
                var tem = new BcmEtSequenceActionSimulation()
                {

                    Activity = result.Activity,
                    StartTime = result.StartTime,
                    EndTime = result.EndTime,
                    SimTestMethodId = result.SimTestMethodId,
                    IsDeleted = true,
                    ModifiedBy = session.UserId,
                    ModifiedOn = DateTime.UtcNow,
                };

                result.ModifiedBy = session.UserId;
                result.ModifiedOn = DateTime.UtcNow;
                result.IsDeleted = true;
                _repositoryManager.BcmEtSequenceActionSimulationRepository.Update(tem);
                await _repositoryManager.UnitOfWork.CompleteAsync(cancellationToken);
                return await Result<BcmEtSequenceActionSimulationDto>.SuccessAsync(_mapper.Map<BcmEtSequenceActionSimulationDto>(result), "succeeded Deleted");


            }
            catch (Exception exp)
            {
                return await Result<BcmEtSequenceActionSimulationDto>.FailAsync($"EXP in Remove at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public async Task<IResult<BcmEtSequenceActionSimulationEditDto>> Update(BcmEtSequenceActionSimulationEditDto entity, CancellationToken cancellationToken = default)
        {
            var item = await _repositoryManager.BcmEtSequenceActionSimulationRepository.GetById(entity.Id);
            if (item == null) return await Result<BcmEtSequenceActionSimulationEditDto>.FailAsync($"There is no data that has this identifier : {entity.Id}");
            try
            {

                item.Activity = entity.Activity;
                item.StartTime = TimeSpan.Parse(entity.StartTime);
                item.EndTime = TimeSpan.Parse(entity.EndTime);
                item.SimTestMethodId = entity.SimTestMethodId;
                item.IsDeleted = false;
                item.ModifiedBy = session.UserId;
                item.ModifiedOn = DateTime.UtcNow;

                //_mapper.Map(entity, item);
                //item.ModifiedBy = session.UserId;
                //item.ModifiedOn = DateTime.UtcNow;
                _repositoryManager.BcmEtSequenceActionSimulationRepository.Update(item);
                await _repositoryManager.UnitOfWork.CompleteAsync(cancellationToken);
                return await Result<BcmEtSequenceActionSimulationEditDto>.SuccessAsync(entity, $"succeeded Edit");

            }
            catch (Exception exp)
            {
                return await Result<BcmEtSequenceActionSimulationEditDto>.FailAsync($"EXP in Edit at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }
    }
}
