using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Domain.RPT
{
    [Table("RPT_Reports")]
    public partial class RptReport
    {
        [Key]
        [Column("ID")]
        public long Id { get; set; }
        [Column("Report_Name")]
        public string? ReportName { get; set; }
        [Column("Report_Name2")]
        public string? ReportName2 { get; set; }
        [Column("System_ID")]
        public int? SystemId { get; set; }
        [Column("Report_Table")]
        public int? ReportTable { get; set; }
        [Column("Report_Search_fields")]
        public string? ReportSearchFields { get; set; }
        public long? CreatedBy { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? CreatedOn { get; set; }
        public long? ModifiedBy { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? ModifiedOn { get; set; }
        public bool? IsDeleted { get; set; }
        [Column("Sys_Group_ID")]
        public string? SysGroupId { get; set; }
        [Column("Other_conditions")]
        public string? OtherConditions { get; set; }
        [Column("Type_ID")]
        public int? TypeId { get; set; }
        [Column("Screen_Url")]
        public string? ScreenUrl { get; set; }
    }
}
