using Logix.Application.DTOs.BCM.Framework;
using Logix.Domain.BCM.Framework;

namespace Logix.Application.Interfaces.IServices.BCM.Framework
{
    public interface IBcmObjectiveMeasureDepartmentService : IGenericQueryService<BcmObjectiveMeasureDepartmentDto, BcmObjectiveMeasureDepartment>, IGenericWriteService<BcmObjectiveMeasureDepartmentAddDto, BcmObjectiveMeasureDepartmentEditDto> //ObjectiveMeasureDepartment 
    {
    }

}
