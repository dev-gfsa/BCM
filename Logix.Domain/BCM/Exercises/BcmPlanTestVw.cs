using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace Logix.Domain.BCM.Exercises
{
    [Keyless]
    public partial class BcmPlanTestVw
    {
        public long Id { get; set; }
        public string? Name { get; set; }
        [StringLength(32)]
        public string? Type { get; set; }
    }
}
