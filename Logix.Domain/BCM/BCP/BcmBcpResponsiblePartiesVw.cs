using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Logix.Domain.BCM.BCP
{
    [Keyless]
    public partial class BcmBcpResponsiblePartiesVw
    {
        public long Id { get; set; }

        [Column("ResponsiblePartyTYpeId")]
        public long? ResponsiblePartyTypeId { get; set; }

        public string? PartyTypeName { get; set; }

        public long? ResponsiblePartyid { get; set; }

        public string? EmployeeName { get; set; }

        public string? EmployeeEmail { get; set; }

        public string? EmployeeMobile { get; set; }

        public string? EmployeeAddress { get; set; }

        public long EmpId { get; set; }

        public string? DepartmentName { get; set; }

        public string? Remarks { get; set; }

        public long? StepId { get; set; }

        public bool? IsDeleted { get; set; }
    }

}
