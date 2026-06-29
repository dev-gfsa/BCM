using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Application.DTOs.BCM.ATP
{
    [Table("BCM_ATP_Training")]
    public partial class BcmAtpTrainingDto
    {
        public long Id { get; set; }

        public long? TypeoftrainingId { get; set; }

        public string? Frequency { get; set; }

        public long? SuggestedParticipants { get; set; }
        public bool? IsDeleted { get; set; }
    }

    public partial class BcmAtpTrainingEditDto
    {
        public long Id { get; set; }

        public long? TypeoftrainingId { get; set; }

        public string? Frequency { get; set; }

        public long? SuggestedParticipants { get; set; }
    }
    public partial class BcmAtpTrainingFilterDto
    {
        public long Id { get; set; }

        public long? TypeoftrainingId { get; set; }

        public string? Frequency { get; set; }

        public long? SuggestedParticipants { get; set; }
        public bool? IsDeleted { get; set; }
    }

}
