using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Logix.Domain.BCM.Crises
{
    [Keyless]
    public partial class BcmCmpSetupCommandCenterVw
    {
        public long Id { get; set; }
        public string? Requirment { get; set; }
        public long? ResponsibleTeam { get; set; }
        public string? TeamRespons { get; set; }
        public long? PrimaryContact { get; set; }
        public string? Name { get; set; }
        public string? Email { get; set; }
        public string? Mobile { get; set; }
        public string? Address { get; set; }
        public string? Name2 { get; set; }
        public string? Email2 { get; set; }
        public string? Mobile2 { get; set; }
        public string? Address2 { get; set; }
        public long? SecondaryContact { get; set; }
        public long? CommandCenterId { get; set; }
        [Column("CommandCenter_Name")]
        public string? CommandCenterName { get; set; }
        public bool? IsDeleted { get; set; }
    }
}
