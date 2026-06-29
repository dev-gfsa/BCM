namespace Logix.Application.DTOs.WF
{
    public class WfStepDto
    {
        public int Id { get; set; }
        public string? StepName { get; set; }
        public int? AppTypeId { get; set; }
        public int? StepTypeId { get; set; }
        public bool? IsCouncil { get; set; }
        public long? CreatedBy { get; set; }
        public DateTime? CreatedOn { get; set; }
        public bool? IsDeleted { get; set; }
        public bool? AllowAttach { get; set; }
        public bool? SendOnly { get; set; }
        public bool? Isdecision { get; set; }
        public bool? ChkDepId { get; set; }
        public bool? ChkLocationId { get; set; }
        public bool? ChkManagerId { get; set; }
        public bool? ChkEmpId { get; set; }
        public int? LevelNo { get; set; }
        public string? StepName2 { get; set; }
        public bool? ChkAlternativeEmpId { get; set; }
        public int? DurationDays { get; set; }
        public string? DurationTime { get; set; }
        public bool? ChkDepManagerId { get; set; }
        public bool? ChkLocationManagerId { get; set; }
        public bool? ChkManager1Id { get; set; }
        public bool? ChkManager2Id { get; set; }
        public bool? ChkProjectManagerId { get; set; }
        public bool? ChkCustomerId { get; set; }
        public long? DecisionsType { get; set; }
        public bool? ChkSignDecision { get; set; }
        public bool? ChkFacility { get; set; }
        public bool? ChkBranch { get; set; }
        public bool? ChkBranchs { get; set; }
    }
    public class WfStepEditDto
    {
        public int Id { get; set; }
        public string? StepName { get; set; }
        public int? AppTypeId { get; set; }
        public int? StepTypeId { get; set; }
        public bool? IsCouncil { get; set; }
        public long? ModifiedBy { get; set; }
        public DateTime? ModifiedOn { get; set; }
        public bool? AllowAttach { get; set; }
        public bool? SendOnly { get; set; }
        public bool? Isdecision { get; set; }
        public bool? ChkDepId { get; set; }
        public bool? ChkLocationId { get; set; }
        public bool? ChkManagerId { get; set; }
        public bool? ChkEmpId { get; set; }
        public int? LevelNo { get; set; }
        public string? StepName2 { get; set; }
        public bool? ChkAlternativeEmpId { get; set; }
        public int? DurationDays { get; set; }
        public string? DurationTime { get; set; }
        public bool? ChkDepManagerId { get; set; }
        public bool? ChkLocationManagerId { get; set; }
        public bool? ChkManager1Id { get; set; }
        public bool? ChkManager2Id { get; set; }
        public bool? ChkProjectManagerId { get; set; }
        public bool? ChkCustomerId { get; set; }
        public long? DecisionsType { get; set; }
        public bool? ChkSignDecision { get; set; }
        public bool? ChkFacility { get; set; }
        public bool? ChkBranch { get; set; }
        public bool? ChkBranchs { get; set; }
    }
}