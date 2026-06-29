using Logix.Application.DTOs.BCM.BCP;
using Logix.Domain.BCM.BCP;

namespace Logix.Application.Interfaces.IServices.BCM.BCP
{
    public interface IBcmBcpInitialResponseService : IGenericQueryService<BcmBcpInitialResponseDto, BcmBcpInitialResponse>, IGenericWriteService<BcmBcpInitialResponseDto, BcmBcpInitialResponseEditDto> //BcmBcpInitialResponse 
    {
    }

}
