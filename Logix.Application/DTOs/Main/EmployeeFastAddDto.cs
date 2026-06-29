using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Logix.Application.Validators;

namespace Logix.Application.DTOs.Main
{
    public class EmployeeFastAddDto
    {
        public EmployeeFastAddDto()
        {
            AutoNumbering = true;
        }
        [StringLength(50)]
        public string? EmpId { get; set; } = null!;

        [CustomRequired]
        [CustomDisplay("EmpArName", "Hr")]
        [StringLength(250)]
        public string? EmpName { get; set; }

        [StringLength(250)]
        public string? EmpName2 { get; set; }

        [RequiredDDL(0)]
        [CustomDisplay("branch", "Common")]
        public int? BranchId { get; set; }

        public int? JobType { get; set; }

        [Column("Job_Catagories_ID")]
        public int? JobCatagoriesId { get; set; }

        public bool AutoNumbering { get; set; }
    }
}
