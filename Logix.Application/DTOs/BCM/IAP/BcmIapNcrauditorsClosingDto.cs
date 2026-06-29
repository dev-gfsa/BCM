using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Application.DTOs.BCM.IAP
{
    [Table("BCM_IAP_NCRAuditorsClosing")]
    public partial class BcmIapNcrauditorsClosingDto
    {
        public long Id { get; set; }

        public long? CorrectiveActionId { get; set; }

        public long? AuditorId { get; set; }

        public bool? IsDeleted { get; set; }
    }
    public partial class BcmIapNcrauditorsClosingEditDto
    {
        public long Id { get; set; }

        public long? CorrectiveActionId { get; set; }

        public long? AuditorId { get; set; }

    }
    public partial class BcmIapNcrauditorsClosingFilterDto
    {
        public long Id { get; set; }

        public long? CorrectiveActionId { get; set; }

        public long? AuditorId { get; set; }

        public bool? IsDeleted { get; set; }
    }

}
