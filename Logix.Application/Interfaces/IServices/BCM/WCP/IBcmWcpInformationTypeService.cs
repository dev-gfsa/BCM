using Logix.Application.DTOs.BCM.WCP;
using Logix.Domain.BCM.WCP;

namespace Logix.Application.Interfaces.IServices.BCM.WCP


{
    public interface IBcmWcpInformationTypeService : IGenericQueryService<BcmWcpInformationTypeDto, BcmWcpInformationType>, IGenericWriteService<BcmWcpInformationTypeAddDto, BcmWcpInformationTypeEditDto> //BcmWcpInformationType 
    {


    }

}
