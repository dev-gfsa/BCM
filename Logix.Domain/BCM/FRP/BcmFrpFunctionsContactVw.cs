using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Logix.Domain.BCM.FRP
{
    [Keyless]
    public partial class BcmFrpFunctionsContactVw
    {
        public long Id { get; set; }

        public long? FunctionName { get; set; }

        [Column("ITServiceName")]
        public string? ItserviceName { get; set; }

        public string? Purpose { get; set; }

        public long? EmpNameid { get; set; }

        public string? EmpName { get; set; }

        public string? EmpEmail { get; set; }

        public string? EmpMobile { get; set; }

        public string? EmpAddress { get; set; }

        [Column("FunctionRPId")]
        public long? FunctionRpid { get; set; }

        public bool? IsDeleted { get; set; }
    }

}
