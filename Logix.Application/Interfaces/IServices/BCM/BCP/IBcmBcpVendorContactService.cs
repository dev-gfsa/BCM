using Logix.Application.DTOs.BCM.BCP;
using Logix.Domain.BCM.BCP;

namespace Logix.Application.Interfaces.IServices.BCM.BCP
{
    public interface IBcmBcpVendorContactService : IGenericQueryService<BcmBcpVendorContactDto, BcmBcpVendorContactVw>, IGenericWriteService<BcmBcpVendorContactDto, BcmBcpVendorContactEditDto> //BcmBcpVendorContact 
    {
    }

}
