using System.ComponentModel.DataAnnotations;

namespace Logix.Application.DTOs.Main
{
    public class SysCustomerCoTypeDto
    {
        public int Id { get; set; }
        [StringLength(50)]
        public string? Name { get; set; }
    }
}
