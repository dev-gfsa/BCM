using System.ComponentModel.DataAnnotations;
using Logix.Application.Validators;

namespace Logix.Application.DTOs.BCM.Crises
{
    public class BcmCmpImpcatedEmpByEventDto
    {

        public long Id { get; set; }
        public long? EmpId { get; set; }
        public string? Description { get; set; }
        public long? CrisesEventId { get; set; }

        public bool? IsDeleted { get; set; }
    }

    public class BcmCmpImpcatedEmpByEventAddDto
    {


        [CustomRequired]
        [Range(1, Int64.MaxValue)]
        public long? EmpId { get; set; }
        public string? Description { get; set; }
        [CustomRequired]
        [Range(1, Int64.MaxValue)]
        public long? CrisesEventId { get; set; }



    }

    public class BcmCmpImpcatedEmpByEventEditDto
    {

        [CustomRequired]
        [Range(1, Int64.MaxValue)]
        public long Id { get; set; }
        [CustomRequired]
        [Range(1, Int64.MaxValue)]
        public long? EmpId { get; set; }

        public string? Description { get; set; }
        [CustomRequired]
        [Range(1, Int64.MaxValue)]
        public long? CrisesEventId { get; set; }

    }

    public class BcmCmpImpcatedEmpByEventFilterDto
    {


        public long? EmpId { get; set; } = 0;
        public string? Description { get; set; } = "";
        public long? CrisesEventId { get; set; } = 0;


    }
}
