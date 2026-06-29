using Logix.Application.DTOs.BCM.Main;
using Logix.Domain.BCM.Main;

namespace Logix.Application.Interfaces.IServices.BCM.Main
{
    public interface IBcmVendorService : IGenericQueryService<BcmVendorDto, BcmVendor>, IGenericWriteService<BcmVendorAddDto, BcmVendorEditDto> //Vendor 
    {
    }

}
