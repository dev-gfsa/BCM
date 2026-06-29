using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Logix.Domain.BCM.Risk
{
    [Keyless]
    public partial class BcmRisksVw
    {
        public long Id { get; set; }

        public string? RiskName { get; set; }

        public string? ContextualIssues { get; set; }

        public long? ContextCategoryid { get; set; }

        public string? ContextName { get; set; }

        public long? EnvironmentType { get; set; }

        public string? TypeName { get; set; }

        public long? RiskPriority { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? DateIdentified { get; set; }

        public bool? IsDeleted { get; set; }
    }

}
