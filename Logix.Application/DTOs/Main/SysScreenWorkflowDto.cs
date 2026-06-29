namespace Logix.Application.DTOs.Main
{
    public class SysScreenWorkflowDto
    {


        public long Id { get; set; }
        public string? Description { get; set; }

        public long? WorkflowId { get; set; }

        public long? ScreenId { get; set; }
        public long? CreatedBy { get; set; }

        public DateTime? CreatedOn { get; set; }
        public long? ModifiedBy { get; set; }

        public DateTime? ModifiedOn { get; set; }
        public bool? IsDeleted { get; set; }
    }
}
