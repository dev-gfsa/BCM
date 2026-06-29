using Logix.Application.DTOs.BCM.Exercises;
using Logix.Domain.BCM.Exercises;

namespace Logix.Application.Interfaces.IServices.BCM.Excersise
{
    public interface IBcmEtExercisesReportService : IGenericQueryService<BcmEtExercisesReportDto, BcmEtExercisesReportVw>, IGenericWriteService<BcmEtExercisesReportAddDto, BcmEtExercisesReportEditDto>
    {

    }
}
