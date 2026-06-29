using Logix.Application.DTOs.BCM.BCP;
using Logix.Domain.BCM.BCP;

namespace Logix.Application.Interfaces.IServices.BCM.BCP
{
    public interface IBcmBcpBcpotherContactService : IGenericQueryService<BcmBcpBcpotherContactDto, BcmBcpBcpotherContact>, IGenericWriteService<BcmBcpBcpotherContactDto, BcmBcpBcpotherContactEditDto> //BcmBcpBcpotherContact 
    {
    }

}
