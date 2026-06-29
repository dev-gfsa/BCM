using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Logix.Application.DTOs.BCM.Crises
{
    public class BcmCmpRelatedCrisesResponsePlanDto
    {
        public long Id { get; set; }

        public long CriseEventId { get; set; }

        public long CrisesResponsePlanId { get; set; }

        public bool? IsDeleted { get; set; }

    }

    public class BcmCmpRelatedCrisesResponsePlanAddDto
    {
        public long? Id { get; set; }

        public long CriseEventId { get; set; }

        public long CrisesResponsePlanId { get; set; }

        public bool? IsDeleted { get; set; }

    }
    public class BcmCmpRelatedCrisesResponsePlanEditDto
    {
        public long Id { get; set; }

        public long CriseEventId { get; set; }

        public long CrisesResponsePlanId { get; set; }

        public bool? IsDeleted { get; set; }

    }
    public class BcmCmpRelatedCrisesResponsePlanFilterDto
    {
        public long? Id { get; set; }

        public long? CriseEventId { get; set; } = 0;
        public string? CriseEvent { get; set; } = "";

        public long? CrisesResponsePlanId { get; set; } = 0;
        public string? CrisesResponsePlan { get; set; } = "";

        public bool? IsDeleted { get; set; }

    }


}
