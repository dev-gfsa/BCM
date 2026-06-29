namespace Logix.Application.DTOs.Main
{
    public class SysScreenInstalledDto
    {
        public long Id { get; set; }
        public long? ScreenId { get; set; }
        public long? CreatedBy { get; set; }
        public DateTime? CreatedOn { get; set; }
        public long? ModifiedBy { get; set; }
        public DateTime? ModifiedOn { get; set; }
        public bool? IsDeleted { get; set; }
    }
}
