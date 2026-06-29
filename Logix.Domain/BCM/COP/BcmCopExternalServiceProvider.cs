using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Domain.BCM.OCP
{
    [Table("BCM_COP_ExternalServiceProviders")]
    public partial class BcmCopExternalServiceProvider
    {
        [Key]
        public long Id { get; set; }

        public long? DepartmenId { get; set; }

        [Column("SNo")]
        public long? Sno { get; set; }

        public long? VendorName { get; set; }

        public long? WrittenAgreement { get; set; }

        [Column("SLA")]
        public string? Sla { get; set; }

        public string? MonitoringFrequency { get; set; }

        public long? MonitoringResponsibilityid { get; set; }

        public long? CreateBy { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? CreateOn { get; set; }

        public long? ModifiedBy { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? ModifiedOn { get; set; }

        public bool? IsDeleted { get; set; }
    }

}
