using System.ComponentModel.DataAnnotations;
using Logix.Application.Validators;

namespace Logix.Application.DTOs.BCM.Framework
{
    public class BcmRecoveryProcedureMatrixDetailDto //RecoveryProcedureMatrixDetail
    {
        public long? Id { get; set; }

        [CustomRequired("This is Required")]
        public string? Name { get; set; }
        public string? Responsibility { get; set; }
        public long? BcmDocumentId { get; set; }
        public long? BcmRecoveryProcedureMatrixId { get; set; }
        public long? BcmDepartmentId { get; set; }
        public long? BcmTeamId { get; set; }
        public long? BcmEmployeeId { get; set; }

        public bool? IsDeleted { get; set; } = false;
        public BcmRecoveryProcedureMatrixDto? BcmRecoveryProcedureMatrix { get; set; } = null;
        public BcmDocumentDto? BcmDocument { get; set; } = null;
        public BcmTeamDto? BcmTeam { get; set; } = null;
        public BcmDepartmentDto? BcmDepartment { get; set; } = null;
        public BcmEmployeeDto? BcmEmployee { get; set; } = null;

    }

    public class BcmRecoveryProcedureMatrixDetailAddDto
    {
        public long? Id { get; private set; }
        [CustomRequired("This is Required")]
        public string? Name { get; set; }
        public string? Responsibility { get; set; }

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long? BcmRecoveryProcedureMatrixId { get; set; }

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long? BcmDocumentId { get; set; }

        public long? BcmDepartmentId { get; set; }
        public long? BcmTeamId { get; set; }
        public long? BcmEmployeeId { get; set; }
    }

    public class BcmRecoveryProcedureMatrixDetailEditDto
    {
        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long Id { get; set; }

        [CustomRequired("This is Required")]
        public string? Name { get; set; }
        public string? Responsibility { get; set; }

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long? BcmRecoveryProcedureMatrixId { get; set; }

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long? BcmDocumentId { get; set; }

        public long? BcmDepartmentId { get; set; }
        public long? BcmTeamId { get; set; }
        public long? BcmEmployeeId { get; set; }
    }

    public class BcmRecoveryProcedureMatrixDetailFilterDto
    {
        public string? Name { get; set; } = string.Empty;
        public string? Responsibility { get; set; } = string.Empty;
        public long? BcmRecoveryProcedureMatrixId { get; set; } = null;
        public long? BcmDocumentId { get; set; } = null;
        public long? BcmDepartmentId { get; set; } = null;
        public long? BcmTeamId { get; set; } = null;
        public long? BcmEmployeeId { get; set; } = null;

    }
}
