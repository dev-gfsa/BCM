using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Logix.Domain.WF
{
    [Keyless]
    public partial class WfStepsTransactionsVw
    {
        [Column("App_Type_Name")]
        [StringLength(250)]
        public string? AppTypeName { get; set; }
        [Column("ID")]
        public long Id { get; set; }
        [StringLength(50)]
        public string? Name { get; set; }
        [Column("App_Type_ID")]
        public int? AppTypeId { get; set; }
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
        public long? ModifiedBy { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? CreatedOn { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? ModifiedOn { get; set; }
        public bool? IsDeleted { get; set; }
        [Column("From_Step_Name")]
        [StringLength(50)]
        public string? FromStepName { get; set; }
        [Column("From_Step_Name2")]
        [StringLength(50)]
        public string? FromStepName2 { get; set; }
        [Column("To_Step_Name")]
        [StringLength(50)]
        public string? ToStepName { get; set; }
        [Column("To_Step_Name2")]
        [StringLength(50)]
        public string? ToStepName2 { get; set; }
        [Column("App_Type_Name2")]
        [StringLength(250)]
        public string? AppTypeName2 { get; set; }
    }
}
