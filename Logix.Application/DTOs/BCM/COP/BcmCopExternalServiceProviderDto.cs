using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Application.DTOs.BCM.COP
{
    [Table("BCM_COP_ExternalServiceProviders")]
    public partial class BcmCopExternalServiceProviderDto
    {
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
        public bool? IsDeleted { get; set; }
    }

    public partial class BcmCopExternalServiceProviderEditDto
    {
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
    }
    public partial class BcmCopExternalServiceProviderFilterDto
    {
        public long? Id { get; set; }
        public long? DepartmenId { get; set; }
        [Column("SNo")]
        public long? Sno { get; set; }
        public long? VendorName { get; set; }
        public long? WrittenAgreement { get; set; }
        [Column("SLA")]
        public string? Sla { get; set; }
        public string? MonitoringFrequency { get; set; }
        public long? MonitoringResponsibilityid { get; set; }
    }

}
