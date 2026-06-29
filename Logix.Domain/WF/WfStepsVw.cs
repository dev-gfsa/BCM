using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Logix.Domain.WF
{
    [Keyless]
    public partial class WfStepsVw
    {
        [Column("ID")]
        public int Id { get; set; }
        [Column("Step_Name")]
        [StringLength(50)]
        public string? StepName { get; set; }
        [Column("Step_Name2")]
        [StringLength(50)]
        public string? StepName2 { get; set; }
        [Column("App_Type_Name")]
        [StringLength(250)]
        public string? AppTypeName { get; set; }
        [Column("Steps_Type_Name")]
        [StringLength(50)]
        public string? StepsTypeName { get; set; }
        [Column("App_Type_ID")]
        public int? AppTypeId { get; set; }
        [Column("Step_Type_ID")]
        public int? StepTypeId { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? CreatedOn { get; set; }
        public long? CreatedBy { get; set; }
        public long? ModifiedBy { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? ModifiedOn { get; set; }
        public bool? IsDeleted { get; set; }
        [Column("Allow_Attach")]
        public bool? AllowAttach { get; set; }
        public bool? SendOnly { get; set; }
        [Column("ISDecision")]
        public bool? Isdecision { get; set; }
        [Column("Chk_Dep_ID")]
        public bool? ChkDepId { get; set; }
        [Column("Chk_Location_ID")]
        public bool? ChkLocationId { get; set; }
        [Column("Chk_Alternative_Emp_ID")]
        public bool? ChkAlternativeEmpId { get; set; }
        [Column("Chk_Manager_ID")]
        public bool? ChkManagerId { get; set; }
        [Column("Chk_Emp_ID")]
        public bool? ChkEmpId { get; set; }
        public int? DurationDays { get; set; }
        [StringLength(5)]
        public string? DurationTime { get; set; }
        [Column("Chk_Dep_Manager_ID")]
        public bool? ChkDepManagerId { get; set; }
        [Column("Chk_Location_Manager_ID")]
        public bool? ChkLocationManagerId { get; set; }
        [Column("Chk_Manager1_ID")]
        public bool? ChkManager1Id { get; set; }
        [Column("Chk_Manager2_ID")]
        public bool? ChkManager2Id { get; set; }
        [Column("Chk_Project_Manager_ID")]
        public bool? ChkProjectManagerId { get; set; }
        [Column("Chk_Customer_ID")]
        public bool? ChkCustomerId { get; set; }
        [Column("Steps_Type_Name2")]
        [StringLength(50)]
        public string? StepsTypeName2 { get; set; }
        [Column("App_Type_Name2")]
        [StringLength(250)]
        public string? AppTypeName2 { get; set; }
    }
}
