using System.ComponentModel.DataAnnotations;
using Logix.Application.Validators;

namespace Logix.Application.DTOs.BCM.Framework
{
    public class BcmObjectiveMeasureDto //ObjectiveMeasure
    {
        public long? Id { get; set; }

        //[CustomRequired("This is Required")]
        //public string? Name { get; set; }
        public string? MetricOfObjective { get; set; }
        public string? TargetScore { get; set; }
        public string? ActualScore { get; set; }
        public string? PlannedInitiatives { get; set; }
        public string? ReviewPlannedDate { get; set; }
        public string? TargetCompletionDate { get; set; }
        public string? ActualCompletionDate { get; set; }

        public long? BcmPolicyObjectiveId { get; set; }
        public string? ObjectivesKpi { get; set; }
        public long? TargetScoreCurrenyYear { get; set; }
        public long? TargetScorepreviousYear { get; set; }
        public bool? IsDeleted { get; set; } = false;
        public BcmPolicyObjectiveDto? BcmPolicyObjective { get; set; } = null;
    }

    public class BcmObjectiveMeasureAddDto
    {
        public long? Id { get; private set; }

        //[CustomRequired("This is Required")]
        // public string? Name { get; set; }

        public string? MetricOfObjective { get; set; }


        public string? TargetScore { get; set; }


        public string? ActualScore { get; set; }
        public string? PlannedInitiatives { get; set; }
        public string? ReviewPlannedDate { get; set; }


        public string? TargetCompletionDate { get; set; }

        public string? ActualCompletionDate { get; set; }



        public long? BcmPolicyObjectiveId { get; set; }
        [CustomRequired("This is Required")]
        public string? ObjectivesKpi { get; set; }
        public long? TargetScoreCurrenyYear { get; set; }
        public long? TargetScorepreviousYear { get; set; }
    }

    public class BcmObjectiveMeasureEditDto
    {
        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long Id { get; set; }


        public string? MetricOfObjective { get; set; }


        public string? TargetScore { get; set; }


        public string? ActualScore { get; set; }
        public string? PlannedInitiatives { get; set; }
        public string? ReviewPlannedDate { get; set; }


        public string TargetCompletionDate { get; set; }

        public string? ActualCompletionDate { get; set; }

        //[CustomRequired("This is Required")]

        public long? BcmPolicyObjectiveId { get; set; }
        [CustomRequired("This is Required")]
        public string? ObjectivesKpi { get; set; }
        public long? TargetScoreCurrenyYear { get; set; }
        public long? TargetScorepreviousYear { get; set; }
    }

    public class BcmObjectiveMeasureFilterDto
    {
        //public string? Name { get; set; } = string.Empty;
        public string? MetricOfObjective { get; set; } = string.Empty;
        public string? TargetScore { get; set; } = string.Empty;
        public string? ActualScore { get; set; } = string.Empty;
        public string? PlannedInitiatives { get; set; } = string.Empty;
        public string? ReviewPlannedDate { get; set; } = string.Empty;
        public string? TargetCompletionDate { get; set; } = string.Empty;
        public string? ActualCompletionDate { get; set; } = string.Empty;

        public long? BcmPolicyObjectiveId { get; set; } = null;
        public string? ObjectivesKpi { get; set; } = string.Empty;
        public long? TargetScoreCurrenyYear { get; set; } = null;
        public long? TargetScorepreviousYear { get; set; } = null;
    }
}
