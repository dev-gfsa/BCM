using Logix.Application.DTOs.BCM.BCP;
using Logix.Domain.BCM.BCP;

namespace Logix.Application.Interfaces.IServices.BCM.BCP
{
    public interface IBcmBcpRelatedExcersiseService : IGenericQueryService<BcmBcpRelatedExcersiseDto, BcmBcpRelatedExcersiseVw>, IGenericWriteService<BcmBcpRelatedExcersiseDto, BcmBcpRelatedExcersiseEditDto> //BcmBcpRelatedExcersise 
    {
    }

}
