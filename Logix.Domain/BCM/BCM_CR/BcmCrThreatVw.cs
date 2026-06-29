using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Logix.Domain.BCM.BCM_CR;

[Keyless]
public partial class BcmCrThreatVw
{
    public long Id { get; set; }

    [StringLength(255)]
    public string? Name { get; set; }

    [Column("Crisis_Scenario")]
    public string? CrisisScenario { get; set; }

    [Column("Impact_Id")]
    public long? ImpactId { get; set; }

    public string Impact { get; set; } = null!;

    [Column("Probability_Id")]
    public long? ProbabilityId { get; set; }

    public string Probability { get; set; } = null!;

    [StringLength(255)]
    public string ImpactColor { get; set; } = null!;

    [StringLength(255)]
    public string Color { get; set; } = null!;

   

    public bool IsDeleted { get; set; }

    [Column("BCMCRClassId")]
    public long? BcmcrclassId { get; set; }

    [Column("BCM_CR_Crisis_Response_Plan_Id")]
    public long? BcmCrCrisisResponsePlanId { get; set; }
    public string?Description { get; set; }
}
