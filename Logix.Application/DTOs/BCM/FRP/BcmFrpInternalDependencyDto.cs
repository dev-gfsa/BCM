using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Application.DTOs.BCM.FRP

{
    [Table("BCM_FRP_InternalDependency")]
    public partial class BcmFrpInternalDependencyDto
    {
        [Key]
        public long Id { get; set; }

        public string? Description { get; set; }

        public long? OwnerId { get; set; }

        [Column("FunctionRPId")]
        public long? FunctionRpid { get; set; }
        public bool? IsDeleted { get; set; }
    }

    public partial class BcmFrpInternalDependencyEditDto
    {
        [Key]
        public long Id { get; set; }

        public string? Description { get; set; }

        public long? OwnerId { get; set; }

        [Column("FunctionRPId")]
        public long? FunctionRpid { get; set; }
    }
    public partial class BcmFrpInternalDependencyFilterDto
    {
        [Key]
        public long? Id { get; set; }

        public string? Description { get; set; }

        public long? OwnerId { get; set; }

        [Column("FunctionRPId")]
        public long? FunctionRpid { get; set; }
        public bool? IsDeleted { get; set; }
    }
}
