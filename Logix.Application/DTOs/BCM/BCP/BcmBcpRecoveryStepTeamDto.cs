using System.ComponentModel.DataAnnotations;
using Logix.Application.DTOs.BCM.Framework;
using Logix.Application.Validators;

namespace Logix.Application.DTOs.BCM.BCP
{
    public class BcmBcpRecoveryStepTeamDto //BcpRecoveryStepTeam
    {
        [CustomRequired("This is Required")]
        public long? Id { get; set; }
        public long? BcmTeamId { get; set; }
        public long? BcmBcpRecoveryActivityStepId { get; set; }

        public bool? IsDeleted { get; set; }
        public BcmTeamDto? BcmTeam { get; set; }
        public BcmBcpRecoveryActivityStepDto? BcmBcpRecoveryActivityStep { get; set; }
    }

    public class BcmBcpRecoveryStepTeamAddDto
    {
        public long? Id { get; private set; }

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long? BcmBcpRecoveryActivityStepId { get; set; }

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long? BcmTeamId { get; set; }
    }

    public class BcmBcpRecoveryStepTeamEditDto
    {
        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long Id { get; set; }

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long? BcmBcpRecoveryActivityStepId { get; set; }

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long? BcmTeamId { get; set; }
    }

    public class BcmBcpRecoveryStepTeamFilterDto
    {
        public long? BcmTeamId { get; set; } = null;
        public long? BcmBcpRecoveryActivityStepId { get; set; } = null;
    }
}
