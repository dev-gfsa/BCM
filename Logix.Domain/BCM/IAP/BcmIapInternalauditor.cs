using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Domain.BCM.IAP
{
    [Table("BCM_IAP_Internalauditors")]
    public partial class BcmIapInternalauditor
    {
        [Key]
        public long Id { get; set; }

        public long? AuditorId { get; set; }

        public long? Dep { get; set; }

        public long? Designation { get; set; }

        public long? CreateBy { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? CreateOn { get; set; }

        public long? ModifiedBy { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? ModifiedOn { get; set; }

        public bool? IsDeleted { get; set; }
    }

}
