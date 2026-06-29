using Logix.Application.DTOs.BCM.Exercises;
using Logix.Domain.BCM.Exercises;

namespace Logix.Application.Interfaces.IServices.BCM.Exercises
{
    public interface IBcmEtExternalDependencyService : IGenericQueryService<BcmEtExternalDependencyDto, BcmEtExternalDependenciesVw>, IGenericWriteService<BcmEtExternalDependencyAddDto, BcmEtExternalDependencyEditDto>
    {

    }
}
