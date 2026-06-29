using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Domain.BCM.BCA
{
    [Table("BCM_BCA_CorrectiveActionForm")]
    public partial class BcmBcaCorrectiveActionForm
    {
        [Key]
        public long Id { get; set; }

        public long ImprovementActionPlanId { get; set; }

        public string? FormSubject { get; set; }
        public long? FormLocation { get; set; }

        public long? MeetingCalledBy { get; set; }

        public string? AgendaTopic { get; set; }

        public string? MinutesofMeeting { get; set; }

        public string? MeetingConclusion { get; set; }

        public string? ResourcesRequired { get; set; }
        public string? FormTime { get; set; }
        public string? FormDate { get; set; }

        public long? CreateBy { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? CreateOn { get; set; }

        public long? ModifiedBy { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? ModifiedOn { get; set; }

        public bool? IsDeleted { get; set; }

    }

}
