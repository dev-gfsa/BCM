using System.ComponentModel.DataAnnotations;

namespace Logix.Application.DTOs.WF
{
    public class WfLookUpCatagoryDto
    {
        public int CatagoriesId { get; set; }

        [StringLength(250)]
        public string? CatagoriesName { get; set; }

        [StringLength(250)]
        public string? CatagoriesName2 { get; set; }

        public bool? Isdel { get; set; }

        public long? UserId { get; set; }
    }
}
