using System.ComponentModel.DataAnnotations;

namespace Logix.Application.DTOs.Main
{
    public class LoginDto
    {
        [Required]
        public string UserName { get; set; } = null!;
        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; } = null!;
        public long FacilityId { get; set; }
        public int Language { get; set; } = 1;
        public bool RememberMe { get; set; } = false;
    }
}
