using Logix.Application.DTOs.BCM.Crises;
using Logix.Domain.BCM.Crises;

namespace Logix.Application.Interfaces.IServices.BCM.Crises
{
    public interface IBcmCmpImpcatedEmpByEventService : IGenericQueryService<BcmCmpImpcatedEmpByEventDto, BcmCmpImpcatedEmpByEventVw>, IGenericWriteService<BcmCmpImpcatedEmpByEventAddDto, BcmCmpImpcatedEmpByEventEditDto>
    {
    }
}
