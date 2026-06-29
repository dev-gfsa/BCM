using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Logix.Application.Validators;


namespace Logix.Application.DTOs.Main
{
    public class SysDepartmentFilterDto
    {
        public int? TypeId { get; set; }
        public string? Name { get; set; }
        public int? StatusId { get; set; }
    }
    public class SysDepartmentDto
    {
        public long Id { get; set; }
        [StringLength(200)]
        [CustomRequired]
        [CustomDisplay("DeptLocationArName", "Hr")]
        public string? Name { get; set; } = null!;
        public long? Code { get; set; }
        //[RequiredDDL(0)]
        [CustomDisplay("MainDept", "Hr")]
        public long ParentId { get; set; }
        //[CustomRequired]
        [StringLength(20)]
        [CustomDisplay("phone", "Common")]
        public string? Tel { get; set; }
        [StringLength(20)]
        public string? Fax { get; set; }
        [RegularExpression(@"^[a-zA-Z0-9.!#$%&'*+/=?^_`{|}~-]+@[a-zA-Z0-9](?:[a-zA-Z0-9-]{0,61}[a-zA-Z0-9])?(?:\.[a-zA-Z0-9](?:[a-zA-Z0-9-]{0,61}[a-zA-Z0-9])?)*$",
        ErrorMessage = "*")]
        [StringLength(50)]
        [CustomDisplay("email", "Common")]
        public string? Email { get; set; }
        [StringLength(50)]
        [CustomDisplay("mobile", "Common")]
        public string? Mobile { get; set; }
        [StringLength(200)]
        public string? Note { get; set; }

        public int? LevelNo { get; set; }

        [RequiredDDL(0)]
        [CustomDisplay("DeptLocationType", "Hr")]
        public int? TypeId { get; set; }

        //[RequiredDDL(0)]
        [CustomDisplay("city", "Common")]
        public int? CityId { get; set; }
        public int? Isdel { get; set; }

        public int? CatId { get; set; }
        public long? CreatedBy { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? CreatedOn { get; set; }
        public long? ModifiedBy { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? ModifiedOn { get; set; }
        public bool? IsDeleted { get; set; }

        public long? CcId { get; set; }

        public long? ProjectId { get; set; }
        [StringLength(200)]
        [CustomRequired]
        [CustomDisplay("DeptLocationEnName", "Hr")]
        public string? Name2 { get; set; }

        public long? DepMangerId { get; set; }
        [RequiredDDL(0)]
        [CustomDisplay("Status", "Hr")]
        public int? StatusId { get; set; }

        public long? FacilityId { get; set; }
        [CustomDisplay("IsShare", "Common")]
        public bool IsShare { get; set; }
        [CustomDisplay("address", "Common")]
        public string? Address { get; set; }
        [StringLength(250)]
        [CustomDisplay("Latitude", "PM")]
        public string? Latitude { get; set; }
        [StringLength(250)]
        [CustomDisplay("Longitude", "PM")]
        public string? Longitude { get; set; }
        [StringLength(250)]
        [CustomDisplay("Contactperson", "Core")]
        public string? ContactPerson { get; set; }
        [CustomDisplay("Customer", "Sal")]
        public long? CustomerID { get; set; }
        public bool IsResidence { get; set; } = false;
        public string? CustomerCode { get; set; }
        public string? CustomerName { get; set; }

        //addition variables using only for display (for popUps)
        public string? CostCenterCode { get; set; }
        public string? CostCenterName { get; set; }
        public string? EmpCode { get; set; }
        public string? EmpName { get; set; }
        public string? ProjectCode { get; set; }
        public string? ProjectName { get; set; }
        [Range(1, int.MaxValue, ErrorMessage = "*")]
        [CustomDisplay("branch", "Common")]
        public int? BranchId { get; set; }
    }

    public class SysDepartmentEditDto
    {
        public long Id { get; set; }
        [StringLength(200)]
        [CustomRequired]
        [CustomDisplay("DeptLocationArName", "Hr")]
        public string? Name { get; set; } = null!;

        [StringLength(200)]
        [CustomRequired]
        [CustomDisplay("DeptLocationEnName", "Hr")]
        public string? Name2 { get; set; }
        [RequiredDDL(0)]
        [CustomDisplay("MainDept", "Hr")]
        public long ParentId { get; set; }
        //[CustomRequired]
        [StringLength(20)]
        [CustomDisplay("phone", "Common")]
        public string? Tel { get; set; }
        [StringLength(20)]
        public string? Fax { get; set; }
        [RegularExpression(@"^[a-zA-Z0-9.!#$%&'*+/=?^_`{|}~-]+@[a-zA-Z0-9](?:[a-zA-Z0-9-]{0,61}[a-zA-Z0-9])?(?:\.[a-zA-Z0-9](?:[a-zA-Z0-9-]{0,61}[a-zA-Z0-9])?)*$",
        ErrorMessage = "Invalid email address")]
        [StringLength(50)]
        public string? Email { get; set; }
        [StringLength(50)]
        public string? Mobile { get; set; }
        [StringLength(200)]
        public string? Note { get; set; }
        public int? LevelNo { get; set; }
        [RequiredDDL(0)]
        [CustomDisplay("DeptLocationType", "Hr")]
        public int? TypeId { get; set; }
        //[RequiredDDL(0)]
        [CustomDisplay("city", "Common")]
        public int? CityId { get; set; }
        public int? CatId { get; set; }

        public long? ModifiedBy { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? ModifiedOn { get; set; }
        public long? CcId { get; set; }
        public long? ProjectId { get; set; }
        public long? DepMangerId { get; set; }
        public int? StatusId { get; set; }
        public bool IsShare { get; set; }

        public long Code { get; set; }

        [CustomDisplay("address", "Common")]
        public string? Address { get; set; }
        [StringLength(250)]
        [CustomDisplay("Latitude", "PM")]
        public string? Latitude { get; set; }
        [StringLength(250)]
        [CustomDisplay("Longitude", "PM")]
        public string? Longitude { get; set; }
        [StringLength(250)]
        [CustomDisplay("Contactperson", "Core")]
        public string? ContactPerson { get; set; }
        [CustomDisplay("Customer", "Sal")]
        public long? CustomerID { get; set; }
        public bool IsResidence { get; set; }
        public string? CustomerCode { get; set; }
        public string? CustomerName { get; set; }

        //addition variables using only for display (for popUps)
        public string? CostCenterCode { get; set; }
        public string? CostCenterName { get; set; }
        public string? EmpCode { get; set; }
        public string? EmpName { get; set; }
        public string? ProjectCode { get; set; }
        public string? ProjectName { get; set; }
        [Range(1, int.MaxValue, ErrorMessage = "*")]
        [CustomDisplay("branch", "Common")]
        public int? BranchId { get; set; }
    }
}
