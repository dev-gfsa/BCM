using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Logix.Domain.BCM.Crises
{
    [Keyless]
    public partial class BcmCmpImpcatedApplicationsVw
    {
        public long? Id { get; set; }
        [Column("Bcm_ApplicationId")]
        public long? BcmApplicationId { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public long? BcmCmpCrisesEventId { get; set; }
        public bool? IsDeleted { get; set; }
    }
}
