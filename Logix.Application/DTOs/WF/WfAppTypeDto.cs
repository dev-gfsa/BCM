using System.ComponentModel.DataAnnotations;

namespace Logix.Application.DTOs.WF
{
    public class WfAppTypeDto
    {
        public int? Id { get; set; }

        [StringLength(250)]
        public string? Name { get; set; }

        public string? Url { get; set; }

        public long? CreatedBy { get; set; }

        public DateTime? CreatedOn { get; set; }

        public long? ModifiedBy { get; set; }

        public DateTime? ModifiedOn { get; set; }

        public bool? IsDeleted { get; set; }

        public long? GroupId { get; set; }

        public string? SysGroupId { get; set; }

        [StringLength(250)]
        public string? Name2 { get; set; }

        public bool? NotAllowRepeatRequest { get; set; }

        public string? SysGroupQuery { get; set; }
    }

    public class WfAppTypeEditDto
    {
        public int Id { get; set; }

        [StringLength(250)]
        public string? Name { get; set; }

        public string? Url { get; set; }

        public long? ModifiedBy { get; set; }

        public DateTime? ModifiedOn { get; set; }

        public long? GroupId { get; set; }

        public string? SysGroupId { get; set; }

        [StringLength(250)]
        public string? Name2 { get; set; }

        public bool? NotAllowRepeatRequest { get; set; }

        public string? SysGroupQuery { get; set; }
    }
}
