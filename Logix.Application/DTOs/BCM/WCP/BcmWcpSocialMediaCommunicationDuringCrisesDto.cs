using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Application.DTOs.BCM.WCP
{
    [Table("BCM_WCP_SocialMediaCommunicationDuringCrises")]
    public class BcmWcpSocialMediaCommunicationDuringCrisesDto
    {
        public long Id { get; set; }
        public long? SocialMediaId { get; set; }

        public string? SocialMediaMsg { get; set; }
        public long? CommSpokeManId { get; set; }

        public DateTime? TimeofCommunication { get; set; }

        public long? WcplanId { get; set; }

        public bool? IsDeleted { get; set; }
    }

    public class BcmWcpSocialMediaCommunicationDuringCrisesAddDto

    {

        public long? SocialMediaId { get; set; }

        public string? SocialMediaMsg { get; set; }
        public long? CommSpokeManId { get; set; }

        public DateTime? TimeofCommunication { get; set; }
        public long? WcplanId { get; set; }

    }


    public class BcmWcpSocialMediaCommunicationDuringCrisesEditDto

    {


        public long Id { get; set; }


        public long? SocialMediaId { get; set; }

        public string? SocialMediaMsg { get; set; }
        public long? CommSpokeManId { get; set; }

        public DateTime? TimeofCommunication { get; set; }


        public long? WcplanId { get; set; }

    }

    public class BcmWcpSocialMediaCommunicationDuringCrisesFilterDto
    {
        public long? SocialMediaId { get; set; }
        public string? SocialMediaMsg { get; set; }
        public long? CommSpokeManId { get; set; }

        public DateTime? TimeofCommunication { get; set; }

        public long? WcplanId { get; set; }

    }

}


