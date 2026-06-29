using System.ComponentModel.DataAnnotations;
using Logix.Application.DTOs.BCM.Main;
using Logix.Application.Validators;
using Microsoft.AspNetCore.Http;

namespace Logix.Application.DTOs.BCM.Framework
{
    public class BcmDocumentDto //Document
    {
        public long? Id { get; set; }

        [CustomRequired("This is Required")]
        public string? Name { get; set; }
        public string? Description { get; set; }
        public string? ExpiryDate { get; set; }
        public string? AccessPermission { get; set; }
        public string? URL { get; set; }
        public long? Status { get; set; }
        public string? Version { get; set; }
        public string? DateReviewed { get; set; }
        public string? DateApproved { get; set; }

        public long? DocumentTypeId { get; set; }
        public long? BcmDepartmentId { get; set; }
        public long? BcmLocationId { get; set; }
        public bool? IsDeleted { get; set; } = false;
        public BcmLookupDataDto? DocumentType { get; set; } = null;
        public BcmDepartmentDto? BcmDepartment { get; set; } = null;
        public BcmLocationDto? BcmLocation { get; set; } = null;
    }

    public class BcmDocumentAddDto
    {
        public long? Id { get; set; }

        [CustomRequired("This is Required")]
        public string? Name { get; set; }
        public string? Description { get; set; }
        public string? ExpiryDate { get; set; }
        public string? AccessPermission { get; set; }

        public long? Status { get; set; }
        public string? Version { get; set; }
        public string? DateReviewed { get; set; }
        public string? DateApproved { get; set; }

        //public string? URL { get; set; }

        [CustomRequired("This is Required")]
        public IFormFile File { get; set; }


        public long? DocumentTypeId { get; set; }

        public long? BcmDepartmentId { get; set; }

        public long? BcmLocationId { get; set; }
    }

    public class BcmDocumentEditDto
    {
        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long Id { get; set; }

        [CustomRequired("This is Required")]
        public string? Name { get; set; }
        public string? Description { get; set; }
        public string? ExpiryDate { get; set; }
        public string? AccessPermission { get; set; }

        public long? Status { get; set; }
        public string? Version { get; set; }
        public string? DateReviewed { get; set; }
        public string? DateApproved { get; set; }

        public string? URL { get; set; }
        public IFormFile? File { get; set; }



        public long? DocumentTypeId { get; set; }

        public long? BcmDepartmentId { get; set; }


        public long? BcmLocationId { get; set; }
    }

    public class BcmDocumentFilterDto
    {
        public long? Id { get; set; }
        public string? Name { get; set; } = string.Empty;
        public string? Description { get; set; } = string.Empty;
        public string? ExpiryDate { get; set; } = string.Empty;
        public string? AccessPermission { get; set; } = string.Empty;
        public string? URL { get; set; } = string.Empty;
        public string? Version { get; set; } = string.Empty;
        public string? DateReviewed { get; set; } = string.Empty;
        public string? DateApproved { get; set; } = string.Empty;

        public long? Status { get; set; } = null;
        public long? DocumentTypeId { get; set; } = null;
        public long? BcmDepartmentId { get; set; } = null;
        public long? BcmLocationId { get; set; } = null;
    }
}
