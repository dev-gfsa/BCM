using System.ComponentModel.DataAnnotations;

namespace Logix.Application.DTOs.Main
{
    public class SysVersionDto
    {

        public long Id { get; set; }
        [StringLength(250)]
        public string? Name { get; set; }

        [StringLength(50)]
        public string? VersionNo { get; set; }

        public DateTime? CreatedOn { get; set; }
    }

    public class SysVersionEditDto : SysVersionDto
    {

    }
}
