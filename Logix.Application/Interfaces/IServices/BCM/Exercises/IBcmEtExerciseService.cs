using Logix.Application.DTOs.BCM.Exercises;
using Logix.Application.Wrapper;
using Logix.Domain.BCM.Exercises;

namespace Logix.Application.Interfaces.IServices.BCM.Exercises
{
    public interface IBcmEtExerciseService : IGenericQueryService<BcmEtExerciseDto, BcmEtExercisesVw>, IGenericWriteService<BcmEtExerciseAddDto, BcmEtExerciseEditDto>
    {
        Task<IResult<IEnumerable<ExercisesStateCharts>>> ExercisesStateCharts(CancellationToken cancellationToken = default);
        Task<IResult<IEnumerable<ExercisesTypeCharts>>> ExercisesTypeCharts(CancellationToken cancellationToken = default);
    }
}
