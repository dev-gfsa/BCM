using Logix.Application.DTOs.BCM.Crises;
using Logix.Domain.BCM.Crises;


namespace Logix.Application.Interfaces.IServices.BCM.Crises
{
    public interface IBcmCmpImpcatedApplicationService : IGenericQueryService<BcmCmpImpcatedApplicationDto, BcmCmpImpcatedApplicationsVw>, IGenericWriteService<BcmCmpImpcatedApplicationAddDto, BcmCmpImpcatedApplicationEditDto>
    {
    }
}
