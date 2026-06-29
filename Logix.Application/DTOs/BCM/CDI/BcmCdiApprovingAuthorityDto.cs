namespace Logix.Application.DTOs.BCM.CDI
{
    public class BcmCdiApprovingAuthorityDto
    {
        public long Id { get; set; }
        public long? EmpId { get; set; }
        public long? MasterDocId { get; set; }
        public bool? IsDeleted { get; set; }
    }

    public class BcmCdiApprovingAuthorityAddDto
    {
        public long? EmpId { get; set; }
        public long? MasterDocId { get; set; }
        public bool? IsDeleted { get; set; }

    }


    public class BcmCdiApprovingAuthorityEditDto
    {
        public long Id { get; set; }
        public long? EmpId { get; set; }
        public long? MasterDocId { get; set; }

    }

    public class BcmCdiApprovingAuthorityFilterDto
    {

        public long? EmpId { get; set; }
        public long? MasterDocId { get; set; }
        public bool? IsDeleted { get; set; }

    }

}
