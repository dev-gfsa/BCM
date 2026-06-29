using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Domain.BCM.CDI
{
    [Table("BCM_CDI_ReviewingAuthority")]
    public partial class BcmCdiReviewingAuthority
    {
        [Key]
        public long Id { get; set; }
        public long? EmpId { get; set; }
        public long? MasterDocId { get; set; }
        public long? CreateBy { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? CreateOn { get; set; }

        public long? ModifiedBy { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? ModifiedOn { get; set; }

        public bool? IsDeleted { get; set; }

    }
}
