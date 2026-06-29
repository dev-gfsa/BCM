using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Application.DTOs.BCM.FRP
{
    [Table("BCM_FRP_InternalContactList")]
    public partial class BcmFrpInternalContactListDto
    {
        public long Id { get; set; }

        [Column("empid")]
        public long? Empid { get; set; }

        public long? Role { get; set; }

        [Column("FunctionRPId")]
        public long? FunctionRpid { get; set; }
        public bool? IsDeleted { get; set; }
    }
    public partial class BcmFrpInternalContactListEditDto
    {
        public long Id { get; set; }

        [Column("empid")]
        public long? Empid { get; set; }

        public long? Role { get; set; }

        [Column("FunctionRPId")]
        public long? FunctionRpid { get; set; }
    }
    public partial class BcmFrpInternalContactListFilterDto
    {
        public long Id { get; set; }

        [Column("empid")]
        public long? Empid { get; set; }

        public long? Role { get; set; }

        [Column("FunctionRPId")]
        public long? FunctionRpid { get; set; }
        public bool? IsDeleted { get; set; }
    }

}
