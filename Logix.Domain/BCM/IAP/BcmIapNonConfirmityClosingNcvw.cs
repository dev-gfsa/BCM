using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Logix.Domain.BCM.IAP
{
    [Keyless]
    public partial class BcmIapNonConfirmityClosingNcvw
    {
        public long Id { get; set; }

        [Column("NCRId")]
        public long? Ncrid { get; set; }

        public string? Description { get; set; }

        [Column("BCMManger")]
        public long? Bcmmanger { get; set; }

        public bool? IsDeleted { get; set; }

        public string? EmployeeName { get; set; }

        public string? EmployeeDescription { get; set; }

        public string? EmployeeEmail { get; set; }

        public string? EmployeeMobile { get; set; }

        public string? EmployeeAddress { get; set; }
    }

}
