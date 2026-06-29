using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Logix.Domain.BCM.CM;

[Keyless]
public partial class BcmCmApprovalVw
{
    public long Id { get; set; }

    [Column("request_Id")]
    public long RequestId { get; set; }

    public long EmployeeId { get; set; }

    public string? Employee { get; set; }

    [Column("Event_Date")]
    public string EventDate { get; set; } = null!;

    public string? Approval { get; set; }

    public string? Color { get; set; }

    public bool IsDeleted { get; set; }

    public string? Nots { get; set; }

    [Column("requestStatusId")]
    public long? RequestStatusId { get; set; }
}
