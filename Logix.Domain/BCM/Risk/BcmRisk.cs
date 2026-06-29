using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Domain.BCM.Risk
{
    [Table("BCM_Risks")]
    public partial class BcmRisk
    {
        [Key]
        public long Id { get; set; }

        public string? RiskName { get; set; }

        public string? ContextualIssues { get; set; }

        public long? ContextCategoryid { get; set; }

        public long? EnvironmentType { get; set; }

        public long? RiskPriority { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? DateIdentified { get; set; }

        public long? CreateBy { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? CreateOn { get; set; }

        public long? ModifiedBy { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? ModifiedOn { get; set; }

        public bool? IsDeleted { get; set; }
    }

}
