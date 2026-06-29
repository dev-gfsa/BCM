using Logix.Application.DTOs.BCM.BCP;
using Logix.Domain.BCM.BCP;

namespace Logix.Application.Interfaces.IServices.BCM.BCP
{
    public interface IBcmBcpScopeVendorService : IGenericQueryService<BcmBcpScopeVendorDto, BcmBcpScopeVendorVw>, IGenericWriteService<BcmBcpScopeVendorDto, BcmBcpScopeVendorEditDto> //BcmBcpScopeVendor 
    {
    }

}
