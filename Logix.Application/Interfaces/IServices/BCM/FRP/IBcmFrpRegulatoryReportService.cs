using Logix.Application.DTOs.BCM.FRP;
using Logix.Domain.BCM.FRP;

namespace Logix.Application.Interfaces.IServices.BCM.FRP

{
    public interface IBcmFrpRegulatoryReportService : IGenericQueryService<BcmFrpRegulatoryReportDto, BcmFrpRegulatoryReport>, IGenericWriteService<BcmFrpRegulatoryReportDto, BcmFrpRegulatoryReportEditDto> //BcmFrpRegulatoryReport 
    {
        //  Task<IResult> UpdateParentId(long Id, CancellationToken cancellationToken = default);
    }
}
