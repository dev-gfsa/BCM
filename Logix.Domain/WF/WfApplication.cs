using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace Logix.Domain.WF
{
    [Table("WF_Applications")]
    public partial class WfApplication
    {
        [Key]
        [Column("ID")]
        public long Id { get; set; }
        [Column("Application_Code")]
        public long? ApplicationCode { get; set; }
        [Column("Applicants_ID")]
        public long? ApplicantsId { get; set; }
        [Column("Application_Date")]
        [StringLength(10)]
        public string? ApplicationDate { get; set; }
        [Column("Applications_Type_ID")]
        public int? ApplicationsTypeId { get; set; }
        [Column("Status_ID")]
        public int? StatusId { get; set; }
        [Column("Step_ID")]
        public int? StepId { get; set; }
        public string? Note { get; set; }
        public long? CreatedBy { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? CreatedOn { get; set; }
        public long? ModifiedBy { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? ModifiedOn { get; set; }
        public bool? IsDeleted { get; set; }
        [Column("Des_No")]
        [StringLength(50)]
        public string? DesNo { get; set; }
        [Column("Des_Date")]
        [StringLength(10)]
        public string? DesDate { get; set; }
        [Column("longitude")]
        public string? Longitude { get; set; }
        public string? Latitude { get; set; }
        [Column("Alternative_Emp_ID")]
        public long? AlternativeEmpId { get; set; }
        [Column("Branch_ID")]
        public long? BranchId { get; set; }
        [Column("Due_Date", TypeName = "datetime")]
        public DateTime? DueDate { get; set; }
        [Column("Customer_ID")]
        public long? CustomerId { get; set; }
        [Column("Project_ID")]
        public int? ProjectId { get; set; }
        [Column("Project_Item_ID")]
        public int? ProjectItemId { get; set; }
    }
}
