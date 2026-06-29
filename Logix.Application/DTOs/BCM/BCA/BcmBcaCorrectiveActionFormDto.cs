namespace Logix.Application.DTOs.BCM.BCA
{
    public partial class BcmBcaCorrectiveActionFormDto
    {
        public long Id { get; set; }

        public long ImprovementActionPlanId { get; set; }

        public string? FormSubject { get; set; }


        public long? FormLocation { get; set; }

        public long? MeetingCalledBy { get; set; }

        public string? AgendaTopic { get; set; }

        public string? MinutesofMeeting { get; set; }

        public string? MeetingConclusion { get; set; }

        public string? ResourcesRequired { get; set; }
        public string? FormTime { get; set; }
        public string? FormDate { get; set; }
        public bool? IsDeleted { get; set; }
    }
    public partial class BcmBcaCorrectiveActionFormEditDto
    {
        public long Id { get; set; }

        public long? ImprovementActionPlanId { get; set; }

        public string? FormSubject { get; set; }


        public long? FormLocation { get; set; }

        public long? MeetingCalledBy { get; set; }

        public string? AgendaTopic { get; set; }

        public string? MinutesofMeeting { get; set; }

        public string? MeetingConclusion { get; set; }

        public string? ResourcesRequired { get; set; }
        public string? FormTime { get; set; }
        public string? FormDate { get; set; }
    }
    public partial class BcmBcaCorrectiveActionFormFilterDto
    {
        public long Id { get; set; }

        public long? ImprovementActionPlanId { get; set; }

        public string? FormSubject { get; set; }

        public long? FormLocation { get; set; }

        public long? MeetingCalledBy { get; set; }

        public string? AgendaTopic { get; set; }

        public string? MinutesofMeeting { get; set; }

        public string? MeetingConclusion { get; set; }

        public string? ResourcesRequired { get; set; }
        public string? FormTime { get; set; }
        public string? FormDate { get; set; }
        public bool? IsDeleted { get; set; }
    }
}
