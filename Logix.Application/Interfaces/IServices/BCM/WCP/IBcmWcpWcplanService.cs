using Logix.Application.DTOs.BCM.WCP;
using Logix.Domain.BCM.WCP;

namespace Logix.Application.Interfaces.IServices.BCM.WCP


{
    public interface IBcmWcpWcplanService : IGenericQueryService<BcmWcpWcplanDto, BcmWcpWcplan>, IGenericWriteService<BcmWcpWcplanAddDto, BcmWcpWcplanEditDto> //BcmWcpWcplan 
    {


    }

}
