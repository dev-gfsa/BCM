using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Logix.Application.DTOs.BCM.FRP
{
    [Table("BCM_FRP_ResourcesRequired")]
    public partial class BcmFrpResourcesRequiredDto
    {
        [Key]
        public long Id { get; set; }

        [Unicode(false)]
        public string? ResourcesAtRestarting { get; set; }

        [Unicode(false)]
        public string? ResourcesAtNormal { get; set; }

        public long? ResourceName { get; set; }

        [Column("FunctionRPId")]
        public long? FunctionRpid { get; set; }
        public bool? IsDeleted { get; set; }
    }

    public partial class BcmFrpResourcesRequiredEditDto
    {
        [Key]
        public long Id { get; set; }

        [Unicode(false)]
        public string? ResourcesAtRestarting { get; set; }

        [Unicode(false)]
        public string? ResourcesAtNormal { get; set; }

        public long? ResourceName { get; set; }

        [Column("FunctionRPId")]
        public long? FunctionRpid { get; set; }
    }
    public partial class BcmFrpResourcesRequiredFilterDto
    {
        [Key]
        public long Id { get; set; }

        [Unicode(false)]
        public string? ResourcesAtRestarting { get; set; }

        [Unicode(false)]
        public string? ResourcesAtNormal { get; set; }

        public long? ResourceName { get; set; }

        [Column("FunctionRPId")]
        public long? FunctionRpid { get; set; }
        public bool? IsDeleted { get; set; }
    }
}
