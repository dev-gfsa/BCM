using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Domain.BCM.IAP
{
    [Table("BCM_IAP_Non_confirmity_RootCauses")]
    public partial class BcmIapNonConfirmityRootCause
    {
        [Key]
        public long Id { get; set; }

        [Column("NCRId")]
        public long? Ncrid { get; set; }

        [Column("description")]
        public string? Description { get; set; }

        public long? CreateBy { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? CreateOn { get; set; }

        public long? ModifiedBy { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? ModifiedOn { get; set; }

        public bool? IsDeleted { get; set; }
    }

}
