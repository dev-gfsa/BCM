using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Domain.BCM.MTX
{
    [Table("BCM_MTX_MatrixServicesforBCRecovery")]
    public partial class BcmMtxMatrixServicesforBcrecovery
    {
        [Key]
        public long Id { get; set; }

        public long? NameofFunction { get; set; }

        public long? NameofService { get; set; }

        public long? CreateBy { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? CreateOn { get; set; }

        public long? ModifiedBy { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? ModifiedOn { get; set; }

        public bool? IsDeleted { get; set; }
    }

}
