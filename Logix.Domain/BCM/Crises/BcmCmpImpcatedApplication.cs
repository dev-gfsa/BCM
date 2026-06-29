using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Domain.BCM.Crises
{
    [Table("BCM_CMP_ImpcatedApplications")]
    public partial class BcmCmpImpcatedApplication
    {
        [Key]
        public long Id { get; set; }
        [Column("Bcm_ApplicationId")]
        public long? BcmApplicationId { get; set; }
        public string? Description { get; set; }
        public long? BcmCmpCrisesEventId { get; set; }
        public long? CreatedBy { get; set; }
        public DateTime? CreatedOn { get; set; }
        public long? ModifiedBy { get; set; }
        public DateTime? ModifiedOn { get; set; }
        public bool? IsDeleted { get; set; }
    }
}
