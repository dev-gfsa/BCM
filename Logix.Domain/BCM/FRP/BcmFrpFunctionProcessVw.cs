using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Logix.Domain.BCM.FRP
{
    [Keyless]
    public partial class BcmFrpFunctionProcessVw
    {
        public long Id { get; set; }
        [Unicode(false)]
        public string Name { get; set; } = null!;
        [Unicode(false)]
        public string Details { get; set; } = null!;
        public string Frequency { get; set; } = null!;
        public long PrimaryPerson { get; set; }
        public long AlternativePersom { get; set; }
        [Column("FunctionRPId")]
        public long FunctionRPId { get; set; }
        public long CreatedBy { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime CreatedOn { get; set; }
        public long ModifiedBy { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime ModifiedOn { get; set; }
        public bool IsDeleted { get; set; }
        [Column("Name_Functions")]
        public string? NameFunctions { get; set; }
        [Column("Name_Emp")]
        public string? NameEmp { get; set; }
    }
}
