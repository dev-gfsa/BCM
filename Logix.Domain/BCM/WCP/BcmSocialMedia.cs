using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Logix.Domain.BCM.WCP
{
    [Table("BCM_SocialMedia")]
    public partial class BcmSocialMedia
    {
        [Key]
        public long Id { get; set; }

        [StringLength(255)]
        [Unicode(false)]
        public string Name { get; set; } = null!;

        [Unicode(false)]
        public string? Description { get; set; }

        public long? CreatedBy { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? CreatedOn { get; set; }

        public long? ModifiedBy { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? ModifiedOn { get; set; }

        public bool? IsDeleted { get; set; }
    }

}
