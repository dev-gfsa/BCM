using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Logix.Domain.BCM.MTX
{
    [Keyless]
    public partial class BcmMtxMatrixServicesforBcrecoveryVw
    {
        public long Id { get; set; }

        public bool? IsDeleted { get; set; }

        public long? NameofFunction { get; set; }

        public string? FunctionName { get; set; }

        public long? NameofService { get; set; }

        [Column("ITServiceName")]
        public string? ItserviceName { get; set; }
    }
}
