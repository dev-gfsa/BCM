using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Logix.Domain.BCM.Crises
{
    [Keyless]
    public partial class BcmCmpImpcatedLocationsByEventVw
    {
        [Column("id")]
        public long Id { get; set; }
        public long? Locationid { get; set; }
        public string? Description { get; set; }
        public string? Name { get; set; }
        public string? LocationAddress { get; set; }
        public string? BusinessImpact { get; set; }
        public long? CountryId { get; set; }
        public string? Country { get; set; }
        public long? LocationTypeId { get; set; }
        public string? LocationType { get; set; }
        public long? CrisesEventId { get; set; }
        public string? CrisesEvent { get; set; }
        public bool? IsDeleted { get; set; }
    }
}
