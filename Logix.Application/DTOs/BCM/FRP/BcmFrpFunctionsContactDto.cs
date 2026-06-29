using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Application.DTOs.BCM.FRP
{
    [Table("BCM_FRP_FunctionsContact")]
    public partial class BcmFrpFunctionsContactDto
    {
        public long Id { get; set; }

        public long? FunctionName { get; set; }

        public string? Purpose { get; set; }

        public long? EmpNameid { get; set; }

        [Column("FunctionRPId")]
        public long? FunctionRpid { get; set; }
        public bool? IsDeleted { get; set; }
    }
    public partial class BcmFrpFunctionsContactEditDto
    {
        public long Id { get; set; }

        public long? FunctionName { get; set; }

        public string? Purpose { get; set; }

        public long? EmpNameid { get; set; }

        [Column("FunctionRPId")]
        public long? FunctionRpid { get; set; }
    }
    public partial class BcmFrpFunctionsContactFilterDto
    {
        public long Id { get; set; }

        public long? FunctionName { get; set; }

        public string? Purpose { get; set; }

        public long? EmpNameid { get; set; }

        [Column("FunctionRPId")]
        public long? FunctionRpid { get; set; }
        public bool? IsDeleted { get; set; }
    }
}
