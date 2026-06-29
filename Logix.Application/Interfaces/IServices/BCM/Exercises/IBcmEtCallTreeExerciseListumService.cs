using Logix.Application.DTOs.BCM.Exercises;
using Logix.Domain.BCM.Exercises;

namespace Logix.Application.Interfaces.IServices.BCM.Exercises
{
    public interface IBcmEtCallTreeExerciseListumService : IGenericQueryService<BcmEtCallTreeExerciseListumDto, BcmEtCallTreeExerciseListAVw>, IGenericWriteService<BcmEtCallTreeExerciseListumAddDto, BcmEtCallTreeExerciseListumEditDto>
    {

    }
}
