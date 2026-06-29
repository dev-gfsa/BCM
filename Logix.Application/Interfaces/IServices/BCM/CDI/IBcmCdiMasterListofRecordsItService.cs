using Logix.Application.DTOs.BCM.CDI;
using Logix.Domain.BCM.CDI;

namespace Logix.Application.Interfaces.IServices.BCM.CDI
{
    public interface IBcmCdiMasterListofRecordsItService : IGenericQueryService<BcmCdiMasterListofRecordsItDto, BcmCdiMasterListofRecordsItVw>, IGenericWriteService<BcmCdiMasterListofRecordsItAddDto, BcmCdiMasterListofRecordsItEditDto> //BcmCdiMasterListofRecordsIt 
    {

    }
}
