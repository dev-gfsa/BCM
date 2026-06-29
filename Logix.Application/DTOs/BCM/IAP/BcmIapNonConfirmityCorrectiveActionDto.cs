using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Application.DTOs.BCM.IAP
{
    [Table("BCM_IAP_Non_confirmity_CorrectiveActions")]
    public partial class BcmIapNonConfirmityCorrectiveActionDto
    {
        public long Id { get; set; }

        [Column("NCRId")]
        public long? Ncrid { get; set; }

        public string? ActionTitle { get; set; }

        public string? ActionDescription { get; set; }

        public long? ActonResponsibility { get; set; }

        public string? TargetDate { get; set; }

        public long? Status { get; set; }

        public string? CompletedOn { get; set; }
        public bool? IsDeleted { get; set; }
    }

    public partial class BcmIapNonConfirmityCorrectiveActionEditDto
    {
        public long Id { get; set; }

        [Column("NCRId")]
        public long? Ncrid { get; set; }

        public string? ActionTitle { get; set; }

        public string? ActionDescription { get; set; }

        public long? ActonResponsibility { get; set; }

        public string? TargetDate { get; set; }

        public long? Status { get; set; }

        public string? CompletedOn { get; set; }

    }
    public partial class BcmIapNonConfirmityCorrectiveActionFilterDto
    {
        public long Id { get; set; }

        [Column("NCRId")]
        public long? Ncrid { get; set; }

        public string? ActionTitle { get; set; }

        public string? ActionDescription { get; set; }

        public long? ActonResponsibility { get; set; }

        public string? TargetDate { get; set; }

        public long? Status { get; set; }

        public string? CompletedOn { get; set; }

        public bool? IsDeleted { get; set; }
    }

}
