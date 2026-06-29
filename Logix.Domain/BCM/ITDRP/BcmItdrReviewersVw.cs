using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Logix.Domain.BCM.ITDRP
{
    [Keyless]
    public partial class BcmItdrReviewersVw
    {
        public long? Id { get; set; }

        [Column("ITDRPlanId")]
        public long? ItdrplanId { get; set; }

        public string? NamePlan { get; set; }

        public string? DescriptionReviewer { get; set; }

        public bool? IsDeleted { get; set; }

        public string? PositionName { get; set; }

        public string? EmployeeName { get; set; }

        public string? EmployeeDescription { get; set; }

        public string? EmployeeEmail { get; set; }

        public string? EmployeeMobile { get; set; }

        public string? EmployeeAddress { get; set; }

        public long? ReviewerId { get; set; }

        public long? BcmEmployeeId { get; set; }

        public long? BcmPositionId { get; set; }
    }

}
