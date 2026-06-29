using Logix.Application.DTOs.BCM.Exercises;
using Logix.Domain.BCM.Exercises;

namespace Logix.Application.Interfaces.IServices.BCM.Exercises
{
    public interface IBcmEtSequenceActionSimulationService : IGenericQueryService<BcmEtSequenceActionSimulationDto, BcmEtSequenceActionSimulation>, IGenericWriteService<BcmEtSequenceActionSimulationAddDto, BcmEtSequenceActionSimulationEditDto>
    {

    }

}
