using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace Logix.Domain.BCM.MTX
{
    [Keyless]
    public partial class BcmMtxMasterDetailsVw
    {
        public long Id { get; set; }

        public long? CalltreeId { get; set; }

        [Unicode(false)]
        public string? CalltreeName { get; set; }

        public long? Department { get; set; }

        public string? DepartmentName { get; set; }

        public string? DepartmentDescription { get; set; }

        public long? Name { get; set; }

        public string? EmployeeName { get; set; }

        public string? EmployeeDescription { get; set; }

        public long? Designation { get; set; }

        public string? PositionName { get; set; }

        public string? PositionDescription { get; set; }

        [Unicode(false)]
        public string? Email { get; set; }

        [StringLength(20)]
        [Unicode(false)]
        public string? MobileNumber { get; set; }

        public long? PrimaryLocation { get; set; }

        public string? LocationName { get; set; }

        public string? LocationDescription { get; set; }

        [StringLength(20)]
        [Unicode(false)]
        public string? AlternateNumber { get; set; }

        public string? EmployeeEmail { get; set; }

        public string? EmployeeMobile { get; set; }

        public string? EmployeeAddress { get; set; }

        public bool? IsDeleted { get; set; }
    }

}
