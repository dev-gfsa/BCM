using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Logix.Domain.Base;

namespace Logix.Domain.RPT
{
    [Table("RPT_Custom_Reports")]
    public partial class RptCustomReport : TraceEntity
    {
        [Key]
        [Column("ID")]
        public long Id { get; set; }
        [StringLength(250)]
        public string? Name { get; set; }
        [StringLength(250)]
        public string? Name2 { get; set; }
        [Column("Screen_ID")]
        public long? ScreenId { get; set; }
        [Column("Report_Link")]
        public string? ReportLink { get; set; }

        [Column("active")]
        public bool? Active { get; set; }
    }
}
