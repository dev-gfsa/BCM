using System.ComponentModel.DataAnnotations.Schema;
using Logix.Domain.Base;

namespace Logix.Domain.BCM.Framework
{
    [Table("BCM_RecoveryProcedureMatrixs")]
    public partial class BcmRecoveryProcedureMatrix : BaseTraceEntity //BcmRecoveryProcedureMatrix 
    {
        public string? Name { get; set; }
        public string? Description { get; set; }
    }
}
