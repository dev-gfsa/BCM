using Logix.Application.DTOs.BCM.Framework;
using Logix.Domain.BCM.Framework;

namespace Logix.Application.Interfaces.IServices.BCM.Framework
{
    public interface IBcmRecoveryProcedureMatrixDetailService : IGenericQueryService<BcmRecoveryProcedureMatrixDetailDto, BcmRecoveryProcedureMatrixDetail>, IGenericWriteService<BcmRecoveryProcedureMatrixDetailAddDto, BcmRecoveryProcedureMatrixDetailEditDto> //RecoveryProcedureMatrixDetail 
    {
    }

}
