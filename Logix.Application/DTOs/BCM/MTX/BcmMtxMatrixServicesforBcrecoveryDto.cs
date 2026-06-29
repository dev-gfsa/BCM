using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Application.DTOs.BCM.MTX
{
    [Table("BCM_MTX_MatrixServicesforBCRecovery")]
    public partial class BcmMtxMatrixServicesforBcrecoveryDto
    {
        public long Id { get; set; }

        public long? NameofFunction { get; set; }

        public long? NameofService { get; set; }
        public bool? IsDeleted { get; set; }
    }

    public partial class BcmMtxMatrixServicesforBcrecoveryEditDto
    {
        public long Id { get; set; }

        public long? NameofFunction { get; set; }

        public long? NameofService { get; set; }
    }

    public partial class BcmMtxMatrixServicesforBcrecoveryFilterDto
    {
        public long Id { get; set; }

        public long? NameofFunction { get; set; }

        public long? NameofService { get; set; }
        public bool? IsDeleted { get; set; }
    }

}
