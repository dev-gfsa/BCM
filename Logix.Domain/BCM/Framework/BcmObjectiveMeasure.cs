using System.ComponentModel.DataAnnotations.Schema;
using Logix.Domain.Base;

namespace Logix.Domain.BCM.Framework
{
    [Table("BCM_ObjectiveMeasures")]
    public partial class BcmObjectiveMeasure : BaseTraceEntity //BcmObjectiveMeasure 
    {

        public string? MetricOfObjective { get; set; }
        public string? TargetScore { get; set; }
        public string? ActualScore { get; set; }
        public string? PlannedInitiatives { get; set; }
        public string? ReviewPlannedDate { get; set; }
        public string? TargetCompletionDate { get; set; }
        public string? ActualCompletionDate { get; set; }
        public long? BcmPolicyObjectiveId { get; set; }

        [Column("ObjectivesKPI")]
        public string? ObjectivesKpi { get; set; }
        public long? TargetScorepreviousYear { get; set; }
        public long? TargetScoreCurrenyYear { get; set; }

        public virtual BcmPolicyObjective? BcmPolicyObjective { get; set; }
    }
}
