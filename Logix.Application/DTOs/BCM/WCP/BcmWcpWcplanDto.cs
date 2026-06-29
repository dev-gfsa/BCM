namespace Logix.Application.DTOs.BCM.WCP

{
    public class BcmWcpWcplanDto
    {

        public long Id { get; set; }
        public string Name { get; set; } = null!;
        public string? Description { get; set; }
        public string? Objectives { get; set; }
        public string? Strategy { get; set; }
        public bool IsDeleted { get; set; }
    }

    public class BcmWcpWcplanAddDto
    {
        public long? Id { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public string? Objectives { get; set; }
        public string? Strategy { get; set; }
        public bool? IsDeleted { get; set; }
    }


    public class BcmWcpWcplanEditDto

    {


        public long Id { get; set; }
        public string? Name { get; set; }

        public string? Description { get; set; }

        public string? Objectives { get; set; }

        public string? Strategy { get; set; }


    }

    public class BcmWcpWcplanFilterDto
    {
        public long? Id { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public string? Objectives { get; set; }
        public string? Strategy { get; set; }



    }


}
