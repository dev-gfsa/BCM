using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Domain.BCM.IAP
{
    [Table("BCM_IAP_Non_confirmity_ClosingNC")]
    public partial class BcmIapNonConfirmityClosingNc
    {
        [Key]
        public long Id { get; set; }

        [Column("NCRId")]
        public long? Ncrid { get; set; }

        public string? Description { get; set; }

        [Column("BCMManger")]
        public long? Bcmmanger { get; set; }

        public long? CreateBy { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? CreateOn { get; set; }

        public long? ModifiedBy { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? ModifiedOn { get; set; }

        public bool? IsDeleted { get; set; }
    }

}
