using Logix.Application.DTOs.BCM.BCP;
using Logix.Domain.BCM.BCP;

namespace Logix.Application.Interfaces.IServices.BCM.BCP
{
    public interface IBcmBcpReturnChecklistDetailService : IGenericQueryService<BcmBcpReturnChecklistDetailDto, BcmBcpReturnChecklistDetail>, IGenericWriteService<BcmBcpReturnChecklistDetailDto, BcmBcpReturnChecklistDetailEditDto> //BcmBcpReturnChecklistDetail 
    {
    }

}
