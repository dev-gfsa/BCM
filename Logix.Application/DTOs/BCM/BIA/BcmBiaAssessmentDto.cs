using System.ComponentModel.DataAnnotations;
using Logix.Application.DTOs.BCM.Framework;
using Logix.Application.DTOs.BCM.Main;
using Logix.Application.DTOs.BCM.Pro;
using Logix.Application.Validators;

namespace Logix.Application.DTOs.BCM.BIA
{
    public class BcmBiaAssessmentDto //BiaAssessment
    {
        public long? Id { get; set; }

        [CustomRequired("This is Required")]
        public string? Name { get; set; }
        public string? Description { get; set; }
        public string? AssessmentDate { get; set; }

        public string? LastReviewDate { get; set; }
        public string? NextReview { get; set; }

        public long? ProcessClassificationId { get; set; }
        public long? BIAStateId { get; set; }
        public long? BIAClassId { get; set; }
        public long? BIACategoryId { get; set; }

        public long? BcmEmployeeId { get; set; } //Employee
        public long? BcmDepartmentId { get; set; } //Department
        public long? BcmProActivityId { get; set; } //Activity

        public bool? IsDeleted { get; set; }
        public BcmLookupDataDto? ProcessClassification { get; set; }
        public BcmLookupDataDto? BIAState { get; set; }
        public BcmLookupDataDto? BIAClass { get; set; }
        public BcmLookupDataDto? BIACategory { get; set; }
        public BcmEmployeeDto? BcmEmployee { get; set; }
        public BcmDepartmentDto? BcmDepartment { get; set; }
        public BcmProActivityDto? BcmProActivity { get; set; }
    }
    public class BIAStateGraphs
    {
        public long Id { get; set; }

        [CustomRequired("This is Required")]
        public string? Name { get; set; }


        public string? Color { get; set; }

        public int? Count { get; set; }
    }







    public class BIADepartmentGraphs
    {
        public long Id { get; set; }
        public string? Name { get; set; }
        public int? Count { get; set; }
    }


    public class BIACategoryGraphs
    {
        public long Id { get; set; }

        [CustomRequired("This is Required")]
        public string? Name { get; set; }


        public string? Color { get; set; }

        public int? Count { get; set; }
    }

    public class BIAClassGraphs
    {
        public long Id { get; set; }

        [CustomRequired("This is Required")]
        public string? Name { get; set; }

        public string? Color { get; set; }

        public int? Count { get; set; }
    }

    public class BcmBiaAssessmentAddDto
    {
        public long? Id { get; private set; }

        [CustomRequired("This is Required")]
        public string? Name { get; set; }
        public string? Description { get; set; }

        //[CustomRequired("This is Required")]
        public string? AssessmentDate { get; set; }

        //[CustomRequired("This is Required")]
        //[Range(1, Int64.MaxValue)]
        public long? BcmProActivityId { get; set; }
        public string? LastReviewDate { get; set; }
        public string? NextReview { get; set; }

        public long? ProcessClassificationId { get; set; }
        public long? BIAStateId { get; set; }
        public long? BIAClassId { get; set; }
        public long? BIACategoryId { get; set; }

        public long? BcmEmployeeId { get; set; } //Employee
        public long? BcmDepartmentId { get; set; } //Department
    }
    public class BcmBiaAssessmentEditDto
    {
        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long Id { get; set; }

        [CustomRequired("This is Required")]
        public string? Name { get; set; }
        public string? Description { get; set; }
        [CustomRequired("This is Required")]
        public string? AssessmentDate { get; set; }

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long? BcmProActivityId { get; set; }
        public string? LastReviewDate { get; set; }
        public string? NextReview { get; set; }

        public long? ProcessClassificationId { get; set; }
        public long? BIAStateId { get; set; }
        public long? BIAClassId { get; set; }
        public long? BIACategoryId { get; set; }

        public long? BcmEmployeeId { get; set; } //Employee
        public long? BcmDepartmentId { get; set; } //Department
    }
    public class BcmBiaAssessmentFilterDto
    {
        public string? Name { get; set; } = string.Empty;
        public string? Description { get; set; } = string.Empty;
        public string? AssessmentDate { get; set; } = string.Empty;
        public string? LastReviewDate { get; set; } = string.Empty;
        public string? NextReview { get; set; } = string.Empty;
        public long? ProcessClassificationId { get; set; } = null;
        public long? BIAStateId { get; set; } = null;
        public long? BIAClassId { get; set; } = null;
        public long? BIACategoryId { get; set; } = null;
        public long? BcmEmployeeId { get; set; } = null;
        public long? BcmDepartmentId { get; set; } = null;
        public long? BcmProActivityId { get; set; } = null;
    }
}
