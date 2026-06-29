using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Logix.Domain.BCM.Exercises
{
    [Keyless]
    public partial class BcmEtSimtestReviewCommentVw
    {
        public long Id { get; set; }
        public long? Empid { get; set; }
        public string? Name { get; set; }
        public long? Designation { get; set; }
        public string? Designations { get; set; }
        public string? Comment { get; set; }
        public string? Signatures { get; set; }
        public long? SimTestMethodId { get; set; }
        [Column("Scenario_Description")]
        public string? ScenarioDescription { get; set; }
        public bool? IsDeleted { get; set; }
    }
}
