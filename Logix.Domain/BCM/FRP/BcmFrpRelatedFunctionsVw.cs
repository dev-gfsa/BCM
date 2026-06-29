using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Logix.Domain.BCM.FRP
{
    [Keyless]
    public partial class BcmFrpRelatedFunctionsVw
    {
        public long Id { get; set; }
        public long FunctionId { get; set; }
        [Unicode(false)]
        public string Purpose { get; set; } = null!;
        public long KeyPerson { get; set; }
        public long Designation { get; set; }
        [Column("FunctionRPId")]
        public long FunctionRpid { get; set; }
        public long CreatedBy { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime CreatedOn { get; set; }
        public long ModifiedBy { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime ModifiedOn { get; set; }
        public bool IsDeleted { get; set; }
        [Column("Name_Functions")]
        public string? NameFunctions { get; set; }
        [Column("Name_Employee")]
        public string? NameEmployee { get; set; }
        [Column("Name_Departments")]
        public string? NameDepartments { get; set; }
        [Column("Name_RecoverPlan")]
        [Unicode(false)]
        public string? NameRecoverPlan { get; set; }
    }
}
