using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Logix.Domain.BCM.CM;

[Keyless]
public partial class BcmCmActionPlanDetailsVw
{
    public long Id { get; set; }

    public string? Task { get; set; }

    [StringLength(50)]
    public string? StartDate { get; set; }

    [Column("BCM_CM_Request_Id")]
    public long? BcmCmRequestId { get; set; }

    public string? TargetDate { get; set; }

    public string? CompletionDate { get; set; }

    public string? Description { get; set; }

    [Column("Status_LookUp_Id")]
    public long? StatusLookUpId { get; set; }

    [Column("BCM_Employees_Id")]
    public long? BcmEmployeesId { get; set; }

    public string? Responsibility { get; set; }

    public bool IsDeleted { get; set; }

    [Column("BCM_CM_ActionPlanId")]
    public long? BcmCmActionPlanId { get; set; }
}
