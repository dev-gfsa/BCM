using System.ComponentModel.DataAnnotations;
using Logix.Application.Validators;

namespace Logix.Application.DTOs.Main
{
    public class InvestBranchDto
    {
        public int BranchId { get; set; }
        [CustomRequired]
        [CustomDisplay("BranchArName", "Main")]
        public string? BraName { get; set; }

        [StringLength(50)]
        [CustomRequired]
        [CustomDisplay("phone", "Common")]
        public string? Telephone { get; set; }

        [StringLength(50)]
        [CustomRequired]
        [CustomDisplay("mobile", "Common")]
        public string? Mobile { get; set; }

        [StringLength(50)]
        [CustomRequired]
        [CustomDisplay("email", "Common")]
        [RegularExpression(@"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$")]
        public string? Email { get; set; }
        [CustomRequired]
        [CustomDisplay("Address", "Main")]
        public string? Address { get; set; }

        public long? UserId { get; set; }

        public bool Isdel { get; set; } = false;
        public bool Auto { get; set; } = true;

        public int CcId { get; set; } = 0;

        //this two field are for display, not found in InvestBranch tbl
        public string? CostCenterCode { get; set; }
        public string? CostCenterName { get; set; }
        //
        [StringLength(50)]
        public string? BranchCode { get; set; }
        [StringLength(150)]
        public string? MapLat { get; set; }
        [StringLength(150)]
        public string? MapLng { get; set; }
        public bool IsActive { get; set; } = true;
        [RequiredDDL(0)]
        [CustomDisplay("Facility", "Main")]
        public long? FacilityId { get; set; }
        [CustomRequired]
        [CustomDisplay("BranchEnName", "Main")]
        public string? BraName2 { get; set; }

        [StringLength(50)]
        public string? CodeFormat { get; set; }
        [StringLength(250)]
        public string? WebSite { get; set; }
        public long? BranchTypeId { get; set; }
        public long? CategoryId { get; set; }
    }

    public class InvestBranchFilterDto
    {
        public string? BraName { get; set; }
        public long? FacilityId { get; set; }
    }
}
