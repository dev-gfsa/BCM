using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Domain.BCM.IAP
{
    [Table("BCM_IAP_Non_confirmity_CorrectiveActions")]
    public partial class BcmIapNonConfirmityCorrectiveAction
    {
        [Key]
        public long Id { get; set; }

        [Column("NCRId")]
        public long? Ncrid { get; set; }

        public string? ActionTitle { get; set; }

        public string? ActionDescription { get; set; }

        public long? ActonResponsibility { get; set; }

        public string? TargetDate { get; set; }

        public long? Status { get; set; }

        public string? CompletedOn { get; set; }

        public long? CreateBy { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? CreateOn { get; set; }

        public long? ModifiedBy { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? ModifiedOn { get; set; }

        public bool? IsDeleted { get; set; }
    }

}
