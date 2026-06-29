using Logix.Application.DTOs.BCM.Framework;
using Logix.Domain.BCM.Framework;

namespace Logix.Application.Interfaces.IServices.BCM.Framework
{
    public interface IBcmRecoveryProcedureMatrixService : IGenericQueryService<BcmRecoveryProcedureMatrixDto, BcmRecoveryProcedureMatrix>, IGenericWriteService<BcmRecoveryProcedureMatrixAddDto, BcmRecoveryProcedureMatrixEditDto> //RecoveryProcedureMatrix 
    {
    }

}
