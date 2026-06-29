using System.ComponentModel.DataAnnotations;
using Logix.Application.Validators;

namespace Logix.Application.DTOs.BCM.CR
{
    public class BcmCrCrisesResponseTeamDto
    {
        public long Id { get; set; }
        public long? BcmTeamId { get; set; }
        public long? BcmCrisesResponseId { get; set; }
        public bool IsDeleted { get; set; }
    }

    public class BcmCrCrisesResponseTeamAddDto
    {


        public long? BcmTeamId { get; set; }

        public long? BcmCrisesResponseId { get; set; }

    }


    public class BcmCrCrisesResponseTeamEditDto
    {
        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long Id { get; set; }



        public long? BcmTeamId { get; set; }



        public long? BcmCrisesResponseId { get; set; }


    }

    public class BcmCrCrisesResponseTeamFilterDto
    {

        public long? BcmTeamId { get; set; } = 0;
        public long? BcmCrisesResponseId { get; set; } = 0;

    }


}
