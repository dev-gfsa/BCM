using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Domain.BCM.FRP
{
    [Table("BCM_FRP_RegulatoryReports")]
    public partial class BcmFrpRegulatoryReport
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

        public long? CreatedBy { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? CreatedOn { get; set; }

        public long? ModifiedBy { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? ModifiedOn { get; set; }

        public bool? IsDeleted { get; set; }
    }


}
