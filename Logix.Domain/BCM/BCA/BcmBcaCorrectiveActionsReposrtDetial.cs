using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Domain.BCM.BCA
{
    [Table("BCM_BCA_CorrectiveActionsReposrtDetials")]
    public partial class BcmBcaCorrectiveActionsReposrtDetial
    {
        [Key]
        public long Id { get; set; }

        [Column("CAPRId")]
        public long? Caprid { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? ReviewActionTakenDate { get; set; }

        public string? ImmediateCorrectionApplied { get; set; }

        public string? RootCause { get; set; }

        public string? CorrectiveAction { get; set; } = null!;

        [Column(TypeName = "datetime")]
        public DateTime? CorrectiveActionDate { get; set; }

        public long? ActionIsEffective { get; set; }

        public string? Remarks { get; set; }

        public long? CreateBy { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? CreateOn { get; set; }

        public long? ModifiedBy { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? ModifiedOn { get; set; }

        public bool? IsDeleted { get; set; }
    }

}
