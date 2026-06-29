namespace Logix.Application.DTOs.BCM.WCP
{
    public class BcmMediaAgencyDto
    {
        public long Id { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }

        public bool? IsDeleted { get; set; }
    }

    public class BcmMediaAgencyAddDto

    {
        public long Id { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public bool? IsDeleted { get; set; }



    }


    public class BcmMediaAgencyEditDto

    {
        public long Id { get; set; }

        public string? Name { get; set; }
        public string? Description { get; set; }



    }

    public class BcmMediaAgencyFilterDto
    {
        public long? Id { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }


    }

}


