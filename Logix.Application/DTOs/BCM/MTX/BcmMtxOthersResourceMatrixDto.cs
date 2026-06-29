using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Application.DTOs.BCM.MTX
{
    [Table("BCM_MTX_OthersResourceMatrix")]
    public partial class BcmMtxOthersResourceMatrixDto
    {
        public long Id { get; set; }

        public string? OtherResources { get; set; }

        public long? ResourceMatrixItemId { get; set; }

        public long? MatrixServiceId { get; set; }
        public bool? IsDeleted { get; set; }
    }
    public partial class BcmMtxOthersResourceMatrixEditDto
    {
        public long Id { get; set; }

        public string? OtherResources { get; set; }

        public long? ResourceMatrixItemId { get; set; }

        public long? MatrixServiceId { get; set; }
    }
    public partial class BcmMtxOthersResourceMatrixFilterDto
    {
        public long Id { get; set; }

        public string? OtherResources { get; set; }

        public long? ResourceMatrixItemId { get; set; }

        public long? MatrixServiceId { get; set; }
        public bool? IsDeleted { get; set; }
    }

}
