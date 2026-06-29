using AutoMapper;
using Logix.Application.Common;
using Logix.Application.DTOs.BCM.Exercises;
using Logix.Application.Interfaces.IRepositories;
using Logix.Application.Interfaces.IRepositories.BCM;
using Logix.Application.Interfaces.IServices.BCM.Exercises;
using Logix.Application.Wrapper;
using Logix.Domain.BCM.Exercises;

namespace Logix.Application.Services.BCM.Excersise
{
    public class BcmEtExerciseService : GenericQueryService<BcmEtExercise, BcmEtExerciseDto, BcmEtExercisesVw>, IBcmEtExerciseService
    {
        private readonly IBCMExercisesManagerRepository _repositoryManager;
        private readonly IBCMMainRepositoryManager _maintainRepositoryManager;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;
        public BcmEtExerciseService(IQueryRepository<BcmEtExercise> queryRepository
            , IBCMExercisesManagerRepository bCMExcersiseManagerRepository, IMapper mapper, ISessionHelper session, IBCMMainRepositoryManager maintainRepositoryManager) : base(queryRepository, mapper)
        {
            this._repositoryManager = bCMExcersiseManagerRepository;
            this._mapper = mapper;
            this.session = session;
            this._maintainRepositoryManager = maintainRepositoryManager;
        }

        public async Task<IResult<BcmEtExerciseAddDto>> Add(BcmEtExerciseAddDto entity, CancellationToken cancellationToken = default)
        {
            try
            {
                var item = _mapper.Map<BcmEtExercise>(entity);
                item.CreatedBy = session.UserId;
                item.CreatedOn = DateTime.UtcNow;
                item.IsDeleted = false;
                var result = await _repositoryManager.BcmEtExerciseRepository.AddAndReturn(item);
                await _repositoryManager.UnitOfWork.CompleteAsync(cancellationToken);
                if (result == null) { return await Result<BcmEtExerciseAddDto>.FailAsync($"Add failed {entity}"); }
                return await Result<BcmEtExerciseAddDto>.SuccessAsync(_mapper.Map<BcmEtExerciseAddDto>(result), "succeeded Add");
            }
            catch (Exception ex)
            {
                return await Result<BcmEtExerciseAddDto>.FailAsync($"{ex.Message}");
            }
        }

        public async Task<IResult<IEnumerable<ExercisesStateCharts>>> ExercisesStateCharts(CancellationToken cancellationToken = default)
        {
            try
            {
                var ExercisesState = await _maintainRepositoryManager.BcmLookupDataRepository
                    .GetAll(u => u.IsDeleted == false && u.BcmLookupCategoryId == 62);


                var Exercises = await _repositoryManager.BcmEtExerciseRepository
                    .GetAll(x => x.IsDeleted == false);

                if (!ExercisesState.Any() || !Exercises.Any())
                    return await Result<IEnumerable<ExercisesStateCharts>>.SuccessAsync(new List<ExercisesStateCharts>(), "No records found");

                var result = ExercisesState
                    .GroupJoin(
                        Exercises,
                        s => s.Id,
                        a => a.ExercisesStateId,
                        (s, a) => new { s, numberrequest = a }
                    )
                    .Select(t => new ExercisesStateCharts
                    {
                        Id = t.s.Id,
                        Name = t.s.Name,
                        Color = t.s.Color,
                        Count = t.numberrequest.Count()
                    })
                    .OrderByDescending(r => r.Count)
                    .ToList();


                return await Result<IEnumerable<ExercisesStateCharts>>.SuccessAsync(result, "Records retrieved");
            }
            catch (Exception exp)
            {
                return await Result<IEnumerable<ExercisesStateCharts>>.FailAsync(
                    $"EXP in Remove at ({GetType()}), Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}"
                );
            }
        }

        public async Task<IResult<IEnumerable<ExercisesTypeCharts>>> ExercisesTypeCharts(CancellationToken cancellationToken = default)
        {
            try
            {
                var ExercisesType = await _repositoryManager.BcmEtTestsTypeRepository
                    .GetAll(u => u.IsDeleted == false);


                var Exercises = await _repositoryManager.BcmEtExerciseRepository
                    .GetAll(x => x.IsDeleted == false);

                if (!ExercisesType.Any() || !Exercises.Any())
                    return await Result<IEnumerable<ExercisesTypeCharts>>.SuccessAsync(new List<ExercisesTypeCharts>(), "No records found");

                var result = ExercisesType
                    .GroupJoin(
                        Exercises,
                        s => s.Id,
                        a => a.TestTypeId,
                        (s, a) => new { s, numberrequest = a }
                    )
                    .Select(t => new ExercisesTypeCharts
                    {
                        Id = t.s.Id,
                        Name = t.s.Name,

                        Count = t.numberrequest.Count()
                    })
                    .OrderByDescending(r => r.Count)
                    .ToList();


                return await Result<IEnumerable<ExercisesTypeCharts>>.SuccessAsync(result, "Records retrieved");
            }
            catch (Exception exp)
            {
                return await Result<IEnumerable<ExercisesTypeCharts>>.FailAsync(
                    $"EXP in Remove at ({GetType()}), Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}"
                );
            }

        }

        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            try
            {


                var item = await _repositoryManager.BcmEtExerciseRepository.GetById(Id);
                if (item == null) return await Result<BcmEtExerciseDto>.FailAsync($"There is no data that has this identifier : {Id}");
                item.IsDeleted = true;
                item.ModifiedOn = DateTime.UtcNow;
                item.ModifiedBy = session.UserId;
                _repositoryManager.BcmEtExerciseRepository.Update(item);
                await _repositoryManager.UnitOfWork.CompleteAsync(cancellationToken);
                return await Result<BcmEtExerciseDto>.SuccessAsync(_mapper.Map<BcmEtExerciseDto>(item), "succeeded Deleted");
            }
            catch (Exception exp)
            {
                return await Result<BcmEtExerciseDto>.FailAsync($"EXP in Remove at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public async Task<IResult<BcmEtExerciseEditDto>> Update(BcmEtExerciseEditDto entity, CancellationToken cancellationToken = default)
        {
            try
            {


                var item = await _repositoryManager.BcmEtExerciseRepository.GetById(entity.Id);
                if (item == null) return await Result<BcmEtExerciseEditDto>.FailAsync($"There is no data that has this identifier : {entity.Id}");

                _mapper.Map(entity, item);
                item.ModifiedBy = session.UserId;
                item.ModifiedOn = DateTime.UtcNow;
                _repositoryManager.BcmEtExerciseRepository.Update(item);
                await _repositoryManager.UnitOfWork.CompleteAsync(cancellationToken);
                return await Result<BcmEtExerciseEditDto>.SuccessAsync(entity, "succeeded Edit");
            }
            catch (Exception exp)
            {
                return await Result<BcmEtExerciseEditDto>.FailAsync($"EXP in Edit at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }

        }
    }
}
