using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace Logix.Domain.BCM.BCA
{
    [Keyless]
    public partial class BcmBcaCorrectiveActionFormVw
    {
        public long Id { get; set; }

        public long? ImprovementActionPlanId { get; set; }

        public string? ImprovementPlanName { get; set; }

        public string? FormSubject { get; set; }

        public string? FormDate { get; set; }

        [StringLength(20)]
        public string? FormTime { get; set; }

        public long? FormLocation { get; set; }

        public string? LocationName { get; set; }

        public string? LocationDescription { get; set; }

        public string? LocationAddress { get; set; }

        public long? MeetingCalledBy { get; set; }

        public string? EmployeeName { get; set; }

        public string? EmployeeDescription { get; set; }

        public string? EmployeeEmail { get; set; }

        public string? EmployeeMobile { get; set; }

        public string? EmployeeAddress { get; set; }

        public string? AgendaTopic { get; set; }

        public string? MinutesofMeeting { get; set; }

        public string? MeetingConclusion { get; set; }

        public string? ResourcesRequired { get; set; }

        public bool? IsDeleted { get; set; }
    }

}
