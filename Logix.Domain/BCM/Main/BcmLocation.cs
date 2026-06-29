using System.ComponentModel.DataAnnotations.Schema;
using Logix.Domain.Base;

namespace Logix.Domain.BCM.Main
{
    [Table("BCM_Locations")]
    public partial class BcmLocation : BaseTraceEntity //BcmLocation 
    {
        public string? Name { get; set; }
        public string? Description { get; set; }
        public string? LocationAddress { get; set; }
        public string? BusinessImpact { get; set; }
        public string? DrivingDirectionMap { get; set; }
        public string? LocationCoordinate { get; set; }

        public long? CountryId { get; set; }
        public long? LocationTypeId { get; set; }
        public virtual BcmLookupData? Country { get; set; }
        public virtual BcmLookupData? LocationType { get; set; }

    }
}
