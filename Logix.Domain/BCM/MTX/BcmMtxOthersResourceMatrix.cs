using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Domain.BCM.MTX
{
    [Table("BCM_MTX_OthersResourceMatrix")]
    public partial class BcmMtxOthersResourceMatrix
    {
        [Key]
        public long Id { get; set; }

        public string? OtherResources { get; set; }

        public long? ResourceMatrixItemId { get; set; }

        public long? MatrixServiceId { get; set; }

        public long? CreateBy { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? CreateOn { get; set; }

        public long? ModifiedBy { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? ModifiedOn { get; set; }

        public bool? IsDeleted { get; set; }
    }

}
