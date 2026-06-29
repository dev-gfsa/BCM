using Logix.Application.DTOs.BCM.FRP;
using Logix.Domain.BCM.FRP;

namespace Logix.Application.Interfaces.IServices.BCM.FRP

{
    public interface IBcmFrpRecordsFileService : IGenericQueryService<BcmFrpRecordsFileDto, BcmFrpRecordsFilesVw>, IGenericWriteService<BcmFrpRecordsFileDto, BcmFrpRecordsFileEditDto> //BcmFrpRecordsFile 
    {
        //  Task<IResult> UpdateParentId(long Id, CancellationToken cancellationToken = default);
    }
}
