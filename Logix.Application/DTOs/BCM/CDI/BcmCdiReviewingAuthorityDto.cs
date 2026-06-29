using System.ComponentModel.DataAnnotations;
using Logix.Application.Validators;

namespace Logix.Application.DTOs.BCM.CDI

{
    public class BcmCdiReviewingAuthorityDto
    {
        public long Id { get; set; }
        public long? EmpId { get; set; }
        public long? MasterDocId { get; set; }
        public bool IsDeleted { get; set; }
    }

    public class BcmCdiReviewingAuthorityAddDto
    {

        public long? EmpId { get; set; }
        public long? MasterDocId { get; set; }


    }


    public class BcmCdiReviewingAuthorityEditDto
    {
        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long Id { get; set; }
        public long? EmpId { get; set; }
        public long? MasterDocId { get; set; }

    }

    public class BcmCdiReviewingAuthorityFilterDto
    {

        public long? EmpId { get; set; }
        public long? MasterDocId { get; set; }

    }


}
