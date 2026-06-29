using Logix.Application.DTOs.BCM.Main;
using Logix.Domain.BCM.Main;

namespace Logix.Application.Interfaces.IServices.BCM.Main
{
    public interface IBcmVendorVendorServicingService : IGenericQueryService<BcmVendorVendorServicingDto, BcmVendorVendorServicing>, IGenericWriteService<BcmVendorVendorServicingAddDto, BcmVendorVendorServicingEditDto> //VendorVendorServicing 
    {
    }

}
