using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Application.DTOs.BCM.WCP
{
    [Table("BCM_WCP_ExternalStakeholdersCommAfterCrises")]
    public class BcmWcpExternalStakeholdersCommAfterCrisesDto
    {
        public long Id { get; set; }
        public long? StakeholderId { get; set; }
        public long? ResponsibleForCommId { get; set; }

        public string? CommMsg { get; set; }

        public long? WcplanId { get; set; }
        public bool? IsDeleted { get; set; }
    }

    public class BcmWcpExternalStakeholdersCommAfterCrisesAddDto

    {
		public long? Id { get; set; }
		public long? StakeholderId { get; set; }
        public long? ResponsibleForCommId { get; set; }
        public string? CommMsg { get; set; }

        public long? WcplanId { get; set; }
        //public bool? IsDeleted { get; set; }

    }


    public class BcmWcpExternalStakeholdersCommAfterCrisesEditDto

    {


        public long Id { get; set; }


        public long? StakeholderId { get; set; }
        public long? ResponsibleForCommId { get; set; }

        public string? CommMsg { get; set; }

        public long? WcplanId { get; set; }

    }

    public class BcmWcpExternalStakeholdersCommAfterCrisesFilterDto
    {
        public long? StakeholderId { get; set; }
        public long? ResponsibleForCommId { get; set; }

        public string? CommMsg { get; set; }

        public long? WcplanId { get; set; }
        public bool? IsDeleted { get; set; }

    }

}


