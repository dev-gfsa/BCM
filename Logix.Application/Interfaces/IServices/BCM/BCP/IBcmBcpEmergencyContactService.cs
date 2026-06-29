using Logix.Application.DTOs.BCM.BCP;
using Logix.Domain.BCM.BCP;

namespace Logix.Application.Interfaces.IServices.BCM.BCP
{
    public interface IBcmBcpEmergencyContactService : IGenericQueryService<BcmBcpEmergencyContactDto, BcmBcpEmergencyContact>, IGenericWriteService<BcmBcpEmergencyContactDto, BcmBcpEmergencyContactEditDto> //BcmBcpEmergencyContact 
    {
    }

}
