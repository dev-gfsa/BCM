namespace Logix.Application.DTOs.BCM.ITDRP
{
    public partial class BcmItdrpServicesandAppDto
    {
        public long Id { get; set; }
        public string? ItServiceName { get; set; }
        public string? ItserviceDescription { get; set; }
        public long? ItdrplanId { get; set; }
        public bool? IsDeleted { get; set; }
    }
    public partial class BcmItdrpServicesandAppEditDto
    {
        public long Id { get; set; }

        public string? ItServiceName { get; set; }

        public string? ItserviceDescription { get; set; }

        public long? ItdrplanId { get; set; }

    }
    public partial class BcmItdrpServicesandAppFilterDto
    {
        public long? Id { get; set; }

        public string? ItServiceName { get; set; }

        public string? ItserviceDescription { get; set; }
        public long? ItdrplanId { get; set; }
        public bool? IsDeleted { get; set; }

    }

}
