using System.ComponentModel.DataAnnotations;

namespace Logix.Application.DTOs.BCM.Crises
{
    public class BcmCmpImpcatedApplicationDto
    {
        public long Id { get; set; }

        public long? BcmApplicationId { get; set; }
        public string? Description { get; set; }
        public long? BcmCmpCrisesEventId { get; set; }

        public bool? IsDeleted { get; set; }
    }

    public class BcmCmpImpcatedApplicationAddDto
    {

        [Required, Range(1, Int64.MaxValue)]
        public long? BcmApplicationId { get; set; }
        public string? Description { get; set; }
        [Required, Range(1, Int64.MaxValue)]
        public long? BcmCmpCrisesEventId { get; set; }


    }

    public class BcmCmpImpcatedApplicationEditDto
    {
        [Required, Range(1, Int64.MaxValue)]
        public long Id { get; set; }

        [Required, Range(1, Int64.MaxValue)]
        public long? BcmApplicationId { get; set; }
        public string? Description { get; set; }
        [Required, Range(1, Int64.MaxValue)]
        public long? BcmCmpCrisesEventId { get; set; }
    }


    public class BcmCmpImpcatedApplicationFilterDto
    {


        public long? BcmApplicationId { get; set; } = 0;
        public string? Description { get; set; } = "";
        public long? BcmCmpCrisesEventId { get; set; } = 0;


    }
}
