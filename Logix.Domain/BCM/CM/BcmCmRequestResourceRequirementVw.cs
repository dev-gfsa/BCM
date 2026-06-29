using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Logix.Domain.BCM.CM;

[Keyless]
public partial class BcmCmRequestResourceRequirementVw
{
    public long Id { get; set; }

    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    public long? ResourceCategoryId { get; set; }

    [Column("BCM_CM_Requests_Id")]
    public long? BcmCmRequestsId { get; set; }

    public string? ResourceCategoryI { get; set; }

    public bool IsDeleted { get; set; }
}
