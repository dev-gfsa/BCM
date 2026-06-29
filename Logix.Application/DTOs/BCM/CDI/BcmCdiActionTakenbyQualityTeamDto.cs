namespace Logix.Application.DTOs.BCM.CDI
{
    public class BcmCdiActionTakenbyQualityTeamDto
    {
        public long Id { get; set; }

        public DateTime? DateOfImplementation { get; set; }

        public DateTime? DocumentVerifiedon { get; set; }

        public DateTime? MasterListUpdatedOn { get; set; }

        public DateTime? UploadedOnIntranetOn { get; set; }

        public DateTime? CommunicatedToAllConcernOn { get; set; }
        public long? ApprovedBy { get; set; }
        public long ChangeReqId { get; set; }
        public bool IsDeleted { get; set; }
    }

    public class BcmCdiActionTakenbyQualityTeamAddDto
    {

        public DateTime? DateOfImplementation { get; set; }

        public DateTime? DocumentVerifiedon { get; set; }

        public DateTime? MasterListUpdatedOn { get; set; }

        public DateTime? UploadedOnIntranetOn { get; set; }

        public DateTime? CommunicatedToAllConcernOn { get; set; }
        public long? ApprovedBy { get; set; }
        public long? ChangeReqId { get; set; }
        public bool? IsDeleted { get; set; }

    }


    public class BcmCdiActionTakenbyQualityTeamEditDto
    {
        public long Id { get; set; }
        public DateTime? DateOfImplementation { get; set; }

        public DateTime? DocumentVerifiedon { get; set; }

        public DateTime? MasterListUpdatedOn { get; set; }

        public DateTime? UploadedOnIntranetOn { get; set; }

        public DateTime? CommunicatedToAllConcernOn { get; set; }
        public long? ApprovedBy { get; set; }
        public long? ChangeReqId { get; set; }



    }

    public class BcmCdiActionTakenbyQualityTeamFilterDto
    {

        public DateTime? DateOfImplementation { get; set; }

        public DateTime? DocumentVerifiedon { get; set; }

        public DateTime? MasterListUpdatedOn { get; set; }

        public DateTime? UploadedOnIntranetOn { get; set; }

        public DateTime? CommunicatedToAllConcernOn { get; set; }
        public long? ApprovedBy { get; set; }
        public long? ChangeReqId { get; set; }

    }


}
