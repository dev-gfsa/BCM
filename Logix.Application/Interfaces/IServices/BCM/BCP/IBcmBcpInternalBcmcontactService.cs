using Logix.Application.DTOs.BCM.BCP;
using Logix.Domain.BCM.BCP;

namespace Logix.Application.Interfaces.IServices.BCM.BCP
{
    public interface IBcmBcpInternalBcmcontactService : IGenericQueryService<BcmBcpInternalBcmcontactDto, BcmBcpInternalBcmcontactVw>, IGenericWriteService<BcmBcpInternalBcmcontactDto, BcmBcpInternalBcmcontactEditDto> //BcmBcpInternalBcmcontact 
    {
    }

}
