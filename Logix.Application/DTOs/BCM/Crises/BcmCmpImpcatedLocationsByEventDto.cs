using System.ComponentModel.DataAnnotations;
using Logix.Application.Validators;

namespace Logix.Application.DTOs.BCM.Crises
{
    public class BcmCmpImpcatedLocationsByEventDto
    {

        public long Id { get; set; }
        public long? Locationid { get; set; }
        public string? Description { get; set; }
        public long? CrisesEventId { get; set; }
        public long? CreatedBy { get; set; }

        public DateTime? CreatedOn { get; set; }
        public long? ModifiedBy { get; set; }

        public DateTime? ModifiedOn { get; set; }
        public bool? IsDeleted { get; set; }
    }

    public class BcmCmpImpcatedLocationsByEventAddDto
    {

        [CustomRequired]
        [Range(1, Int64.MaxValue)]
        public long? Locationid { get; set; }
        public string? Description { get; set; }
        [CustomRequired]
        [Range(1, Int64.MaxValue)]
        public long? CrisesEventId { get; set; }

    }

    public class BcmCmpImpcatedLocationsByEventEditDto
    {
        [CustomRequired]
        [Range(1, Int64.MaxValue)]
        public long Id { get; set; }
        [CustomRequired]
        [Range(1, Int64.MaxValue)]
        public long? Locationid { get; set; }

        public string? Description { get; set; }
        [CustomRequired]
        [Range(1, Int64.MaxValue)]
        public long? CrisesEventId { get; set; }

    }

    public class BcmCmpImpcatedLocationsByEventFliterDto
    {

        public long? Locationid { get; set; } = 0;

        public string? Description { get; set; } = "";

        public long? CrisesEventId { get; set; } = 0;


    }
}
