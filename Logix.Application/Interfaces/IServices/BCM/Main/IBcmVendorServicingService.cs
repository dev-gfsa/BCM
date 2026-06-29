using Logix.Application.DTOs.BCM.Main;
using Logix.Domain.BCM.Main;

namespace Logix.Application.Interfaces.IServices.BCM.Main
{
    public interface IBcmVendorServicingService : IGenericQueryService<BcmVendorServicingDto, BcmVendorServicing>, IGenericWriteService<BcmVendorServicingAddDto, BcmVendorServicingEditDto> //BcmVendorServicing 
    {
    }

}
