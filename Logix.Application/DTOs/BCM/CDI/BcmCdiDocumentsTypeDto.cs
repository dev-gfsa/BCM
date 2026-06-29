namespace Logix.Application.DTOs.BCM.CDI
{
    public class BcmCdiDocumentsTypeDto
    {
        public long Id { get; set; }
        public string Name { get; set; } = null!;
        public string? Description { get; set; }
        public bool? IsDeleted { get; set; }
    }

    public class BcmCdiDocumentsTypeAddDto
    {


        public string? Name { get; set; }
        public string? Description { get; set; }
        public bool? IsDeleted { get; set; }

    }


    public class BcmCdiDocumentsTypeEditDto
    {
        public long Id { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }


    }

    public class BcmCdiDocumentsTypeFilterDto
    {

        public string? Name { get; set; }
        public string? Description { get; set; }

    }


}
