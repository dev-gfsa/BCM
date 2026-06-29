using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Logix.Application.Validators;

namespace Logix.Application.DTOs.Main
{
    public class SysFileDto
    {
        public long Id { get; set; }
        public int IncreasId { get; set; }
        public int? TableId { get; set; }

        public long? PrimaryKey { get; set; }

        [StringLength(50)]
        public string? FileName { get; set; }

        [StringLength(4000)]
        public string? FileDescription { get; set; }

        [StringLength(10)]
        public string? FileDate { get; set; }

        public int? FileType { get; set; }

        [StringLength(500)]
        public string? SourceFile { get; set; }
        [StringLength(500)]
        public string? FileUrl { get; set; }

        [StringLength(50)]
        public string? FileExt { get; set; }
        public long? CreatedBy { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? CreatedOn { get; set; }
        public long? ModifiedBy { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? ModifiedOn { get; set; }
        public bool? IsDeleted { get; set; }
        public int IsFormScreen { get; set; } = 0;

    }


    public class SaveFileDto
    {
        [CustomRequired]
        public string? FileURL { get; set; }
        [CustomRequired]
        public string? FileName { get; set; }

    }

    public class SaveFileEditDto
    {
        [CustomRequired]
        public int? tableId { get; set; }
        [CustomRequired]
        public long? primaryKey { get; set; }
        [CustomRequired]
        public string? FileURL { get; set; }
        [CustomRequired]
        public string? FileName { get; set; }

    }
}
