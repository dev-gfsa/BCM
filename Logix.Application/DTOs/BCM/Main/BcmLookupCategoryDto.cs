namespace Logix.Application.DTOs.BCM.Main
{
    public class BcmLookupCategoryDto //LookupCategory
    {
        public long? Id { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public long? System { get; set; }
        public bool? IsDeleted { get; set; }
    }
    public class BcmLookupCategoryAddDto { }
    public class BcmLookupCategoryEditDto { }
    public class BcmLookupCategoryFilterDto
    {
        public string? Name { get; set; } = string.Empty;
        public string? Description { get; set; } = string.Empty;
        public long? System { get; set; } = null;
    }
}
