using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Logix.Domain.BCM.Crises;

[Keyless]
public partial class BcmCmpRelatedCrisesResponsePlanVw
{
    public long Id { get; set; }

    public long CriseEventId { get; set; }

    public string? CriseEvent { get; set; }

    public long CrisesResponsePlanId { get; set; }

    [Column("Crisis_Response_Plan")]
    [Unicode(false)]
    public string CrisisResponsePlan { get; set; } = null!;

    public bool? IsDeleted { get; set; }

    public string? Description { get; set; }
}
