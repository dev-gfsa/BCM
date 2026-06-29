using Logix.Application.DTOs.BCM.Exercises;
using Logix.Domain.BCM.Exercises;

namespace Logix.Application.Interfaces.IServices.BCM.Excersise
{
    public interface IBcmEtCallTreeExerciseMethodService : IGenericQueryService<BcmEtCallTreeExerciseMethodDto, BcmEtCallTreeExerciseMethodVw>, IGenericWriteService<BcmEtCallTreeExerciseMethodAddDto, BcmEtCallTreeExerciseMethodEditDto>
    {

    }

}
