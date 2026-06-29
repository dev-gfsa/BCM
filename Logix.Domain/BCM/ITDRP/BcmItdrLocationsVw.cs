using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Domain.BCM.ITDRP
{
    public class BcmItdrLocationsVw
    {
        public long Id { get; set; }

        public long? LocationId { get; set; }

        [Column("ITDRPlanId")]
        public long? ItdrplanId { get; set; }

        public string? LocationName { get; set; }

        public string? LocationDescription { get; set; }

        public string? LocationAddress { get; set; }

        public string? BusinessImpact { get; set; }

        public long? CountryId { get; set; }

        public long? LocationTypeId { get; set; }

        [Column("facilitiesAtTheSite")]
        public string? FacilitiesAtTheSite { get; set; }

        public string? NamePlan { get; set; }

        public string? DescriptionPlan { get; set; }

        public string? Objective { get; set; }

        public string? Policy { get; set; }

        public long? ApprovalState { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? ApprovalDate { get; set; }
        public bool? IsDeleted { get; set; }
    }

}
