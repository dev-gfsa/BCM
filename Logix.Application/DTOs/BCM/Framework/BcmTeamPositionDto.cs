using System.ComponentModel.DataAnnotations;
using Logix.Application.DTOs.BCM.Main;
using Logix.Application.Validators;

namespace Logix.Application.DTOs.BCM.Framework
{
    public class BcmTeamPositionDto //TeamPosition
    {
        public long? Id { get; set; }

        [CustomRequired("This is Required")]
        public long? BcmPositionId { get; set; }
        public long? BcmTeamId { get; set; }

        public bool? IsDeleted { get; set; } = false;
        public BcmPositionDto? BcmPosition { get; set; } = null;
        public BcmTeamDto? BcmTeam { get; set; } = null;

    }

    public class BcmTeamPositionAddDto
    {
        public long? Id { get; private set; }
        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long? BcmPositionId { get; set; }
        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long? BcmTeamId { get; set; }
    }

    public class BcmTeamPositionEditDto
    {
        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long Id { get; set; }

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long? BcmPositionId { get; set; }
        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long? BcmTeamId { get; set; }
    }

    public class BcmTeamPositionFilterDto
    {
        public long? BcmPositionId { get; set; } = null;
        public long? BcmTeamId { get; set; } = null;

    }
}
