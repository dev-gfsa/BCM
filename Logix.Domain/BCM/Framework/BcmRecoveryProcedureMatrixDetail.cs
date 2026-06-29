using System.ComponentModel.DataAnnotations.Schema;
using Logix.Domain.Base;

namespace Logix.Domain.BCM.Framework
{
    [Table("BCM_RecoveryProcedureMatrixDetails")]
    public partial class BcmRecoveryProcedureMatrixDetail : BaseTraceEntity //BcmRecoveryProcedureMatrixDetail 
    {
        public string? Name { get; set; }
        public string? Responsibility { get; set; }
        public long? BcmRecoveryProcedureMatrixId { get; set; }//BcmRecoveryProcedureMatrix
        public long? BcmDocumentId { get; set; }//BcmDocument

        public long? BcmDepartmentId { get; set; }//BcmDepartment
        public long? BcmTeamId { get; set; }//BcmTeam
        public long? BcmEmployeeId { get; set; }//BcmEmployee

        public virtual BcmRecoveryProcedureMatrix? BcmRecoveryProcedureMatrix { get; set; }
        public virtual BcmDocument? BcmDocument { get; set; }
        public virtual BcmDepartment? BcmDepartment { get; set; }
        public virtual BcmTeam? BcmTeam { get; set; }
        public virtual BcmEmployee? BcmEmployee { get; set; }

    }
}
