namespace Logix.Application.DTOs.BCM.ITDRP
{
    public partial class BcmItdrpItlocationDto
    {
        public long Id { get; set; }
        public long? ItdrplanId { get; set; }
        public long? LocationId { get; set; }
        public long? LocationType { get; set; }
        public string? FacilitiesAtTheSite { get; set; }
        public bool? IsDeleted { get; set; }
    }
    public partial class BcmItdrpItlocationEditDto
    {
        public long Id { get; set; }
        public long? ItdrplanId { get; set; }
        public long? LocationId { get; set; }
        public long? LocationType { get; set; }
        public string? FacilitiesAtTheSite { get; set; }
    }
    public partial class BcmItdrpItlocationFilterDto
    {
        public long Id { get; set; }
        public long? ItdrplanId { get; set; }
        public long? LocationId { get; set; }
        public long? LocationType { get; set; }
        public string? FacilitiesAtTheSite { get; set; }
        public bool? IsDeleted { get; set; }
    }


}
