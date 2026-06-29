using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Domain.BCM.Exercises
{

    [Table("BCM_ET_RolePlayOutTeams")]
    public partial class BcmEtRolePlayOutTeam
    {
        [Key]
        public long? Id { get; set; }
        public long? MemberId { get; set; }
        public long? Designationid { get; set; }
        public long? SimTestMethodId { get; set; }
        public long? CreatedBy { get; set; }
        public DateTime? CreatedOn { get; set; }
        public long ModifiedBy { get; set; }
        public DateTime? ModifiedOn { get; set; }
        public bool IsDeleted { get; set; }
    }
}
