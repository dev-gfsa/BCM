using System.ComponentModel.DataAnnotations;

namespace Logix.Application.DTOs.Main
{
    public class SysUserTypeDto
    {
        public int UserTypeId { get; set; }

        [StringLength(50)]
        public string? UserTypeName { get; set; }
    }
}
