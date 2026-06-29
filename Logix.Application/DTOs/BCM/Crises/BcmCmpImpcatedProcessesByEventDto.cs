using System.ComponentModel.DataAnnotations;
using Logix.Application.Validators;

namespace Logix.Application.DTOs.BCM.Crises
{
    public class BcmCmpImpcatedProcessesByEventDto
    {

        public long Id { get; set; }
        public long? Processid { get; set; }
        public string? Description { get; set; }
        public long? CrisesEventId { get; set; }



        public bool? IsDeleted { get; set; }
    }
    public class BcmCmpImpcatedProcessesByEventAddDto
    {
        [CustomRequired]
        [Range(1, Int64.MaxValue)]
        public long? Processid { get; set; }
        public string? Description { get; set; }
        [CustomRequired]
        [Range(1, Int64.MaxValue)]
        public long? CrisesEventId { get; set; }

    }

    public class BcmCmpImpcatedProcessesByEventEditDto
    {
        [CustomRequired]
        [Range(1, Int64.MaxValue)]
        public long Id { get; set; }
        [CustomRequired]
        [Range(1, Int64.MaxValue)]
        public long? Processid { get; set; }
        public string? Description { get; set; }
        [CustomRequired]
        [Range(1, Int64.MaxValue)]
        public long? CrisesEventId { get; set; }
    }
    public class BcmCmpImpcatedProcessesByEventFilterDto
    {

        public long? Processid { get; set; } = 0;
        public string? Description { get; set; } = "";

        public long? CrisesEventId { get; set; } = 0;

    }
}
