using System.ComponentModel.DataAnnotations;

namespace Logix.Application.DTOs.BCM.Crises
{
    public class BcmCmpWarningandCommunicatioPlanDto
    {
        public long Id { get; set; }
        public long? WcpanId { get; set; }

        public long? BcmCmplanId { get; set; }

        public bool? IsDeleted { get; set; }
    }

    public class BcmCmpWarningandCommunicatioPlanAddDto
    {
        [Required, Range(1, Int64.MaxValue)]
        public long? WcpanId { get; set; }
        [Required, Range(1, Int64.MaxValue)]
        public long? BcmCmplanId { get; set; }


    }
    public class BcmCmpWarningandCommunicatioPlanEditDto
    {
        [Required, Range(1, Int64.MaxValue)]
        public long Id { get; set; }
        [Required, Range(1, Int64.MaxValue)]
        public long? WcpanId { get; set; }
        [Required, Range(1, Int64.MaxValue)]
        public long? BcmCmplanId { get; set; }
    }
    public class BcmCmpWarningandCommunicatioPlanFilterDto
    {

        public long? WcpanId { get; set; } = 0;
        public long? BcmCmplanId { get; set; } = 0;

    }
}
