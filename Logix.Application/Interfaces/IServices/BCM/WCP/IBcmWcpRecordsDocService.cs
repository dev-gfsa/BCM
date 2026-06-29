using Logix.Application.DTOs.BCM.WCP;
using Logix.Domain.BCM.WCP;

namespace Logix.Application.Interfaces.IServices.BCM.WCP


{
    public interface IBcmWcpRecordsDocService : IGenericQueryService<BcmWcpRecordsDocDto, BcmWcpRecordsDocsVw>, IGenericWriteService<BcmWcpRecordsDocDto, BcmWcpRecordsDocEditDto> //BcmWcpRecordsDoc 
    {

    }

}
