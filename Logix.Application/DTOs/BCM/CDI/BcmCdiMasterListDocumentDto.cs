using System.ComponentModel.DataAnnotations;
using Logix.Application.Validators;
using Microsoft.AspNetCore.Http;

namespace Logix.Application.DTOs.BCM.CDI
{
    public class BcmCdiMasterListDocumentDto
    {
        public long Id { get; set; }
        public string? DocumentNo { get; set; }
        public long? DocumentTypesId { get; set; }
        public string? DocumentTitle { get; set; }
        public long? DepartmenId { get; set; }
        public long? ReviewingAuthorityId { get; set; }
        public long? ApprovingAuthorityId { get; set; }
        public string? RevisionNo { get; set; }

        public DateTime? EffectiveFrom { get; set; }
        public bool IsDeleted { get; set; }
        public string? URL { get; set; }
    }

    public class BcmCdiMasterListDocumentAddDto
    {

        public long Id { get; set; }
        public string? DocumentNo { get; set; }
        public long? DocumentTypesId { get; set; }
        public string? DocumentTitle { get; set; }
        public long? DepartmenId { get; set; }
        public string? RevisionNo { get; set; }
        public DateTime? EffectiveFrom { get; set; }
        public bool IsDeleted { get; set; }
        public string? URL { get; set; }
        public IFormFile? File { get; set; }

    }


    public class BcmCdiMasterListDocumentEditDto
    {
        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long Id { get; set; }
        public string? DocumentNo { get; set; }
        public long? DocumentTypesId { get; set; }
        public string? DocumentTitle { get; set; }
        public long? DepartmenId { get; set; }
        public string? RevisionNo { get; set; }

        public DateTime? EffectiveFrom { get; set; } 
        public string? URL { get; set; }
        public IFormFile? File { get; set; }

    }

    public class BcmCdiMasterListDocumentFilterDto
    {

        public string? DocumentNo { get; set; }
        public long? DocumentTypesId { get; set; }
        public string? DocumentTitle { get; set; }
        public long? DepartmenId { get; set; }
        public long? ReviewingAuthorityId { get; set; }
        public long? ApprovingAuthorityId { get; set; }
        public string? RevisionNo { get; set; }

        public DateTime? EffectiveFrom { get; set; }
        public string? URL { get; set; } = string.Empty;

    }


}
