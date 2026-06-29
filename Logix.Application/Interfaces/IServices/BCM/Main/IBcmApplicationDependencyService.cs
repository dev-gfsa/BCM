using Logix.Application.DTOs.BCM.Main;
using Logix.Domain.BCM.Main;

namespace Logix.Application.Interfaces.IServices.BCM.Main
{
    public interface IBcmApplicationDependencyService : IGenericQueryService<BcmApplicationDependencyDto, BcmApplicationDependency>, IGenericWriteService<BcmApplicationDependencyAddDto, BcmApplicationDependencyEditDto> //Application 
    {
    }

}
