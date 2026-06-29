using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Logix.Domain.BCM.OCP
{
    [Keyless]
    public partial class BcmCopExternalServiceProvidersVw
    {
        public long? Id { get; set; }

        public long? DepartmenId { get; set; }

        public string? DepName { get; set; }

        [Column("SNo")]
        public long? Sno { get; set; }

        public long? VendorName { get; set; }

        public string? VendName { get; set; }

        public long? WrittenAgreement { get; set; }
        public string? Agreement { get; set; }

        [Column("SLA")]
        public string? Sla { get; set; }

        public string? MonitoringFrequency { get; set; }

        public long? MonitoringResponsibilityid { get; set; }

        public string? EmpName { get; set; }

        public string? Services { get; set; }

        public bool? IsDeleted { get; set; }
    }

}
