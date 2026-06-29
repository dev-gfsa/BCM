using System.ComponentModel.DataAnnotations;

namespace Logix.Application.DTOs.Main
{
    public class SysDepartmentCatagoryDto
    {
        public int Id { get; set; }
        [StringLength(2500)]
        public string? CatName { get; set; }
    }
}
