
using Logix.Application.DTOs.BCM.WCP;
using Logix.Domain.BCM.WCP;

namespace Logix.Application.Interfaces.IServices.BCM.WCP

{
    public interface IBcmTargetAudianceTypeService : IGenericQueryService<BcmTargetAudianceTypeDto, BcmTargetAudianceType>, IGenericWriteService<BcmTargetAudianceTypeAddDto, BcmTargetAudianceTypeEditDto> //BcmTargetAudianceType 
    {


    }

}
