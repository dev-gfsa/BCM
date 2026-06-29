using System.ComponentModel.DataAnnotations;
using Logix.Application.Validators;
using Microsoft.AspNetCore.Http;

namespace Logix.Application.DTOs.BCM.Main
{
    public class BcmAssetFileDto //AssetFile
    {
        public long? Id { get; set; }

        public string? FileName { get; set; }
        public string? FilePath { get; set; }
        public long? BcmAssetId { get; set; }
        public bool? IsDeleted { get; set; } = false;

        public BcmAssetDto? BcmAsset { get; set; } = null;
    }

    public class BcmAssetFileAddDto
    {
        public long? Id { get; private set; }
        [CustomRequired("This is Required")]
        public List<IFormFile> Files { get; set; }
        public string? FileName { get; set; }
        public string? FilePath { get; set; }

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long? BcmAssetId { get; set; }
    }

    public class BcmAssetFileEditDto
    {
        public long Id { get; set; }
    }

    public class BcmAssetFileFilterDto
    {
        [CustomRequired("This is Required")]
        public long? BcmAssetId { get; set; } = null;
        public long? BcmFileId { get; set; } = null;
    }
}
