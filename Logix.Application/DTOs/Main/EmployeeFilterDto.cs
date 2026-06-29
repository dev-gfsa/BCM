using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Logix.Application.Validators;

namespace Logix.Application.DTOs.Main
{
    public class EmployeeFilterDto
    {
        [StringLength(50)]
        public string? EmpId { get; set; }

        [CustomDisplay("EmpArName", "Hr")]
        [StringLength(250)]
        public string? EmpName { get; set; }

        [StringLength(250)]
        public string? EmpName2 { get; set; }

        [CustomDisplay("branch", "Common")]
        public int? BranchId { get; set; }

        public int? JobType { get; set; }

        public int? JobCatagoriesId { get; set; }
        [Column("Dept_ID")]
        public int? DeptId { get; set; }

        [StringLength(50)]
        public string? AccountNo { get; set; }

        [Column("IBAN")]
        [StringLength(50)]
        public string? Iban { get; set; }

        [StringLength(50)]
        public string? IdNo { get; set; }


        [StringLength(20)]
        public string? Mobile { get; set; }

        [StringLength(50)]
        public string? Email { get; set; }

    }
}
