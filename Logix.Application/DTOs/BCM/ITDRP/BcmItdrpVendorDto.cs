namespace Logix.Application.DTOs.BCM.ITDRP
{
    public partial class BcmItdrpVendorDto
    {
        public long Id { get; set; }
        public long? ItdrplanId { get; set; }
        public long? VendorId { get; set; }
        public long? ExternalCommunicationChannelsId { get; set; }
        public bool? IsDeleted { get; set; }
    }
    public partial class BcmItdrpVendorEditDto
    {
        public long Id { get; set; }
        public long? ItdrplanId { get; set; }
        public long? VendorId { get; set; }
        public long? ExternalCommunicationChannelsId { get; set; }
    }
    public partial class BcmItdrpVendorFilterDto
    {
        public long Id { get; set; }
        public long? ItdrplanId { get; set; }
        public long? VendorId { get; set; }
        public long? ExternalCommunicationChannelsId { get; set; }
        public bool? IsDeleted { get; set; }
    }


}
