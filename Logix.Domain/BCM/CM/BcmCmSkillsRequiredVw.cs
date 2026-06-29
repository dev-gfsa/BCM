using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Logix.Domain.BCM.CM;

[Keyless]
public partial class BcmCmSkillsRequiredVw
{
    public long Id { get; set; }

    public string? Name { get; set; }

    public string? Description { get; set; }

    [Column("BCM_CM_Requests_Id")]
    public long? BcmCmRequestsId { get; set; }

    public long? SkillCategoryId { get; set; }

    public bool IsDeleted { get; set; }

    public string? SkillCategory { get; set; }
}
