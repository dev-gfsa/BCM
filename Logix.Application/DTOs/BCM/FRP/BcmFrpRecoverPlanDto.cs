namespace Logix.Application.DTOs.BCM.FRP
{
    public class BcmFrpRecoverPlanDto
    {

        public long Id { get; set; }
        public string? Name { get; set; }
        public string? Purpose { get; set; }
        public string? Description { get; set; }
        public long? NormalConditionApplied { get; set; }
        public long? DisruptiveConditionsApplied { get; set; }
        public long? DesignationPersonId { get; set; }
        public long? ProcessActivityid { get; set; }
        public bool? IsDeleted { get; set; }
    }

    public class BcmFrpRecoverPlanAddDto
    {
        public long Id { get; set; }
        public string? Name { get; set; }
        public string? Purpose { get; set; }
        public string? Description { get; set; }
        public long? NormalConditionApplied { get; set; }
        public long? DisruptiveConditionsApplied { get; set; }
        public long? DesignationPersonId { get; set; }
        public long? ProcessActivityid { get; set; }
        public bool? IsDeleted { get; set; }

    }


    public class BcmFrpRecoverPlanEditDto

    {
        public long Id { get; set; }
        public string? Name { get; set; }
        public string? Purpose { get; set; }
        public string? Description { get; set; }
        public long? NormalConditionApplied { get; set; }
        public long? DisruptiveConditionsApplied { get; set; }
        public long? DesignationPersonId { get; set; }
        public long? ProcessActivityid { get; set; }
    }

    public class BcmFrpRecoverPlanFilterDto
    {
        public string? Name { get; set; }
        public string? Purpose { get; set; }
        public string? Description { get; set; }
        public long? NormalConditionApplied { get; set; }
        public long? DisruptiveConditionsApplied { get; set; }
        public long? DesignationPersonId { get; set; }
        public long? ProcessActivityid { get; set; }
    }
}
