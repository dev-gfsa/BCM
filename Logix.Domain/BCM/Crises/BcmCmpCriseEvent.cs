using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Domain.BCM.Crises
{
    [Table("BCM_CMP_CriseEvent")]
    public partial class BcmCmpCriseEvent
    {
        [Key]
        public long Id { get; set; }
        public string? Name { get; set; }
        public long? Type { get; set; }
        public string? Description { get; set; }
        public long? CriseEventRootCasueId { get; set; }
        public string? StartDate { get; set; }
        public long? CrisesStateLookup { get; set; }
        public string? EndDate { get; set; }
        public string? ExpectedCrisesDuration { get; set; }
        public long? BossInVicinity { get; set; }
        public long? CrisesLocationId { get; set; }
        public long? Impact { get; set; }
        public long? Probability { get; set; }
        public long? ReportEmployeId { get; set; }
        public long CreatedBy { get; set; }
        public DateTime? CreatedOn { get; set; }
        public long? ModifiedBy { get; set; }
        public DateTime? ModifiedOn { get; set; }
        public bool? IsDeleted { get; set; }
    }

}
