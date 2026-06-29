using Microsoft.EntityFrameworkCore;

namespace Logix.Domain.BCM.ATP
{
    [Keyless]
    public partial class BcmAtpTrainingVw
    {
        public long Id { get; set; }

        public long? TypeoftrainingId { get; set; }

        public string? TypeName { get; set; }

        public string? Frequency { get; set; }

        public long? SuggestedParticipants { get; set; }

        public string? EmpName { get; set; }

        public string? EmpEmail { get; set; }

        public string? EmpMobile { get; set; }

        public string? EmpAddress { get; set; }

        public bool? IsDeleted { get; set; }
    }

}
