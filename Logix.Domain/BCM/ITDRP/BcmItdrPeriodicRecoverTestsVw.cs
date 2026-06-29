using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Logix.Domain.BCM.ITDRP
{
    [Keyless]
    public partial class BcmItdrPeriodicRecoverTestsVw
    {
        public long Id { get; set; }

        public long? RecoveryTestTypeId { get; set; }

        public string? Objective { get; set; }

        public string? ServicesCovered { get; set; }

        public long? Location { get; set; }

        public string? Frequency { get; set; }

        public string? Process { get; set; }

        public bool? IsDeleted { get; set; }

        public string? RecoveryTestTypeName { get; set; }

        public string? RecoveryTestTypeDescription { get; set; }

        public string? Name { get; set; }

        public string? Description { get; set; }

        public string? LocationAddress { get; set; }

        public string? BusinessImpact { get; set; }

        public long? CountryId { get; set; }

        public long? LocationTypeId { get; set; }

        [Column("ITDRPlanId")]
        public long? ItdrplanId { get; set; }
    }
}
