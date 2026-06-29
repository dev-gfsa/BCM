namespace Logix.Application.DTOs.BCM.ITDRP
{
    public partial class BcmItdrpServicesAttributeDto
    {
        public long Id { get; set; }
        public long? ItserviceId { get; set; }
        public string? Mtpd { get; set; } = null!;
        public string? Rto { get; set; } = null!;
        public string? Rpo { get; set; }
        public long? StartTime { get; set; }
        public long? Duration { get; set; }
        public long? Priority { get; set; }
        public bool? IsDeleted { get; set; }
    }
    public partial class BcmItdrpServicesAttributeEditDto
    {
        public long Id { get; set; }
        public long? ItserviceId { get; set; }
        public string? Mtpd { get; set; } = null!;
        public string? Rto { get; set; } = null!;
        public string? Rpo { get; set; }
        public long? StartTime { get; set; }
        public long? Duration { get; set; }
        public long? Priority { get; set; }
    }
    public partial class BcmItdrpServicesAttributeFilterDto
    {
        public long Id { get; set; }
        public long? ItserviceId { get; set; }
        public string? Mtpd { get; set; } = null!;
        public string? Rto { get; set; } = null!;
        public string? Rpo { get; set; }
        public long? StartTime { get; set; }
        public long? Duration { get; set; }
        public long? Priority { get; set; }
        public bool? IsDeleted { get; set; }
    }


}
