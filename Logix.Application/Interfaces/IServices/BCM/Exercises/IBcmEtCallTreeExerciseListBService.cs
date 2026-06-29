using Logix.Application.DTOs.BCM.Exercises;
using Logix.Domain.BCM.Exercises;

namespace Logix.Application.Interfaces.IServices.BCM.Exercises
{
    public interface IBcmEtCallTreeExerciseListBService : IGenericQueryService<BcmEtCallTreeExerciseListBDto, BcmEtCallTreeExerciseListBVw>, IGenericWriteService<BcmEtCallTreeExerciseListBAddDto, BcmEtCallTreeExerciseListBEditDto>
    {

    }
}
