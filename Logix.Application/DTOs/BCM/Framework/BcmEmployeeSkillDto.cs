using System.ComponentModel.DataAnnotations;
using Logix.Application.DTOs.BCM.Main;
using Logix.Application.Validators;

namespace Logix.Application.DTOs.BCM.Framework
{
    public class BcmEmployeeSkillDto //EmployeeSkill
    {
        public long? Id { get; set; }

        [CustomRequired("This is Required")]
        public long? BcmSkillId { get; set; }
        public long? BcmEmployeeId { get; set; }

        public bool? IsDeleted { get; set; } = false;
        public BcmSkillDto? BcmSkill { get; set; } = null;
        public BcmEmployeeDto? BcmEmployee { get; set; } = null;

    }

    public class BcmEmployeeSkillAddDto
    {
        public long? Id { get; private set; }
        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long? BcmSkillId { get; set; }
        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long? BcmEmployeeId { get; set; }
    }

    public class BcmEmployeeSkillEditDto
    {
        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long Id { get; set; }

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long? BcmSkillId { get; set; }
        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long? BcmEmployeeId { get; set; }
    }

    public class BcmEmployeeSkillFilterDto
    {
        public long? BcmSkillId { get; set; } = null;
        public long? BcmEmployeeId { get; set; } = null;

    }
}
