using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Domain.WF
{
    [Table("WF_Applications_Status")]
    public partial class WfApplicationsStatus
    {
        [Key]
        [Column("ID")]
        public long Id { get; set; }
        [Column("Applications_ID")]
        public long? ApplicationsId { get; set; }
        [Column("Applicants_ID")]
        public long? ApplicantsId { get; set; }
        [Column("Status_ID")]
        public int? StatusId { get; set; }
        [Column("New_Status_ID")]
        public int? NewStatusId { get; set; }
        [Column("Step_ID")]
        public int? StepId { get; set; }
        [Column("Old_Step_ID")]
        public int? OldStepId { get; set; }
        [StringLength(50)]
        public string? DesNo { get; set; }
        [Column("Council_No")]
        [StringLength(50)]
        public string? CouncilNo { get; set; }
        [Column("Council_Date")]
        [StringLength(10)]
        public string? CouncilDate { get; set; }
        public string? Note { get; set; }
        public long? CreatedBy { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? CreatedOn { get; set; }
        [Column("Due_Date", TypeName = "datetime")]
        public DateTime? DueDate { get; set; }
    }
}
