using System.ComponentModel.DataAnnotations.Schema;
using Logix.Domain.Base;
using Logix.Domain.BCM.Main;

namespace Logix.Domain.BCM.Framework
{
    [Table("BCM_EmployeeSkills")]
    public partial class BcmEmployeeSkill : BaseTraceEntity //BcmEmployeeSkill 
    {
        public long? BcmSkillId { get; set; }//BcmSkill
        public long? BcmEmployeeId { get; set; }//BcmEmployee

        public virtual BcmSkill? BcmSkill { get; set; }
        public virtual BcmEmployee? BcmEmployee { get; set; }

    }
}
