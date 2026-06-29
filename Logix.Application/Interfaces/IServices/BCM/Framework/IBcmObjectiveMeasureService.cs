using Logix.Application.DTOs.BCM.Framework;
using Logix.Domain.BCM.Framework;

namespace Logix.Application.Interfaces.IServices.BCM.Framework
{
    public interface IBcmObjectiveMeasureService : IGenericQueryService<BcmObjectiveMeasureDto, BcmObjectiveMeasure>, IGenericWriteService<BcmObjectiveMeasureAddDto, BcmObjectiveMeasureEditDto> //ObjectiveMeasure 
    {
    }

}
