using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Application.DTOs.BCM.WCP
{
    [Table("BCM_WCP_MediaCommunicationDuringCrises")]
    public class BcmWcpMediaCommunicationDuringCrisesDto
    {
        public long Id { get; set; }
        public long? MediaAgencyId { get; set; }
        public string? ContactPerson { get; set; }
        public long? PressReleaseTypeId { get; set; }
        public string? PressReleaseTemplate { get; set; }
        public long? CommSpokeManId { get; set; }

        public DateTime? TimeofCommunication { get; set; }
        public string? CommunicationSummry { get; set; }
        public string? QuestionsNotAnswered { get; set; }

        public string? AssurancesOnReverting { get; set; }

        public long? WcplanId { get; set; }

        public bool? IsDeleted { get; set; }
    }

    public class BcmWcpMediaCommunicationDuringCrisesAddDto

    {
        public long? MediaAgencyId { get; set; }
        public string? ContactPerson { get; set; }
        public long? PressReleaseTypeId { get; set; }
        public string? PressReleaseTemplate { get; set; }
        public long? CommSpokeManId { get; set; }

        public DateTime? TimeofCommunication { get; set; }
        public string? CommunicationSummry { get; set; }
        public string? QuestionsNotAnswered { get; set; }

        public string? AssurancesOnReverting { get; set; }
        public long? WcplanId { get; set; }
        public bool? IsDeleted { get; set; }

    }


    public class BcmWcpMediaCommunicationDuringCrisesEditDto

    {
        public long Id { get; set; }

        public long? MediaAgencyId { get; set; }
        public string? ContactPerson { get; set; }
        public long? PressReleaseTypeId { get; set; }
        public string? PressReleaseTemplate { get; set; }
        public long? CommSpokeManId { get; set; }

        public DateTime? TimeofCommunication { get; set; }
        public string? CommunicationSummry { get; set; }
        public string? QuestionsNotAnswered { get; set; }

        public string? AssurancesOnReverting { get; set; }
        public long? WcplanId { get; set; }

    }

    public class BcmWcpMediaCommunicationDuringCrisesFilterDto
    {
        public long? MediaAgencyId { get; set; }
        public string? ContactPerson { get; set; }
        public long? PressReleaseTypeId { get; set; }
        public string? PressReleaseTemplate { get; set; }
        public long? CommSpokeManId { get; set; }

        public DateTime? TimeofCommunication { get; set; }
        public string? CommunicationSummry { get; set; }
        public string? QuestionsNotAnswered { get; set; }

        public string? AssurancesOnReverting { get; set; }

        public long? WcplanId { get; set; }




    }

}


