namespace Logix.Application.DTOs.WF
{
    public class WfStepsTransactionDto
    {
        public long Id { get; set; }
        public int? AppTypeId { get; set; }
        public string? Name { get; set; }
        public string? FromStepId { get; set; }
        public string? ToStepId { get; set; }
        public int? SortNo { get; set; }
        public string? GroupsId { get; set; }
        public string? StatusId { get; set; }
        public long? CreatedBy { get; set; }
        public DateTime? CreatedOn { get; set; }
        public string? Name2 { get; set; }
    }

    public class WfStepsTransactionEditDto
    {
        public long Id { get; set; }
        public int? AppTypeId { get; set; }
        public string? Name { get; set; }
        public string? FromStepId { get; set; }
        public string? ToStepId { get; set; }
        public int? SortNo { get; set; }
        public string? GroupsId { get; set; }
        public string? StatusId { get; set; }
        public long? ModifiedBy { get; set; }
        public DateTime? ModifiedOn { get; set; }
        public string? Name2 { get; set; }
    }

    public class SendEmailDto
    {
        public string? Email { get; set; }
        public string? Subject { get; set; }
    }
}
