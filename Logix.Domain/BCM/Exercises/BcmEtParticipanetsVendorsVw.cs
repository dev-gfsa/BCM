using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Logix.Domain.BCM.Exercises
{
    [Keyless]
    public partial class BcmEtParticipanetsVendorsVw
    {
        public long Id { get; set; }
        public long? ExerciseId { get; set; }
        [Column("Exerciseld_name")]
        public string? ExerciseldName { get; set; }
        public long? BcmVendorId { get; set; }
        [Column("Vendor_name")]
        public string? VendorName { get; set; }
        public string? Address { get; set; }
        public string? BusinessImpact { get; set; }
        public string? Mobile { get; set; }
        public string? Email { get; set; }
        public bool? IsDeleted { get; set; }
    }
}
