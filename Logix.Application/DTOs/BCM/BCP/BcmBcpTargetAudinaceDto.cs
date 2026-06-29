using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Application.DTOs.BCM.BCP
{
    [Table("BCM_BCP_TargetAudinace")]
    public partial class BcmBcpTargetAudinaceDto
    {
        public long Id { get; set; }

        public long? AudianceId { get; set; }

        public long? CommId { get; set; }

        public bool? IsDeleted { get; set; }
    }
    public partial class BcmBcpTargetAudinaceEditDto
    {
        public long Id { get; set; }

        public long? AudianceId { get; set; }

        public long? CommId { get; set; }

    }
    public partial class BcmBcpTargetAudinaceFilterDto
    {
        public long Id { get; set; }

        public long? AudianceId { get; set; }

        public long? CommId { get; set; }

        public bool? IsDeleted { get; set; }
    }

}
