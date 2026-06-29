using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Domain.WF
{
    [Table("WF_Steps_Transactions")]
    public partial class WfStepsTransaction
    {
        [Key]
        [Column("ID")]
        public long Id { get; set; }
        [Column("App_Type_ID")]
        public int? AppTypeId { get; set; }
        [StringLength(250)]
        public string? Name { get; set; }
        [Column("From_Step_ID")]
        [StringLength(2500)]
        public string? FromStepId { get; set; }
        [Column("To_Step_ID")]
        [StringLength(2500)]
        public string? ToStepId { get; set; }
        [Column("Sort_No")]
        public int? SortNo { get; set; }
        [Column("Groups_ID")]
        public string? GroupsId { get; set; }
        [Column("Status_ID")]
        [StringLength(250)]
        public string? StatusId { get; set; }
        public long? CreatedBy { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? CreatedOn { get; set; }
        public long? ModifiedBy { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? ModifiedOn { get; set; }
        public bool? IsDeleted { get; set; }
        [StringLength(250)]
        public string? Name2 { get; set; }
    }
}
