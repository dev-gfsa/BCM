using System.ComponentModel.DataAnnotations;

namespace Logix.Application.DTOs.Main
{
    public class SysDynamicAttributeDataTypeDto
    {
        public int Id { get; set; }

        [StringLength(50)]
        public string? DataTypeCaption { get; set; }

        [StringLength(50)]
        public string? DataTypeName { get; set; }
    }
}
