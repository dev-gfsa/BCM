using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Application.DTOs.BCM.FRP
{
    [Table("BCM_FRP_RegulatoryReports")]
    public partial class BcmFrpRegulatoryReportDto
    {
        [Key]
        public long Id { get; set; }

        public string? Name { get; set; }

        public string? ReportFilledWith { get; set; }

        public string? ReportFrequency { get; set; }

        public string? MethodOfFilling { get; set; }

        public string? ReportUrl { get; set; }

        [Column("FunctionRPId")]
        public long? FunctionRpid { get; set; }
        public bool? IsDeleted { get; set; }
    }


    public partial class BcmFrpRegulatoryReportEditDto
    {
        [Key]
        public long Id { get; set; }

        public string? Name { get; set; }

        public string? ReportFilledWith { get; set; }

        public string? ReportFrequency { get; set; }

        public string? MethodOfFilling { get; set; }

        public string? ReportUrl { get; set; }

        [Column("FunctionRPId")]
        public long? FunctionRpid { get; set; }
    }
    public partial class BcmFrpRegulatoryReportFilterDto
    {
        public string? Name { get; set; }

        public string? ReportFilledWith { get; set; }

        public string? ReportFrequency { get; set; }

        public string? MethodOfFilling { get; set; }

        public string? ReportUrl { get; set; }

        [Column("FunctionRPId")]
        public long? FunctionRpid { get; set; } = 0;
    }
}
