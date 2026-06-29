using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Logix.Domain.BCM.Crises;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace Logix.Infrastructure.EntityConfigurations.BCM.Crises
{
    public class BcmCmpRelatedCrisesResponsePlanVwConfig : IEntityTypeConfiguration<BcmCmpRelatedCrisesResponsePlanVw>
    {
        public void Configure(EntityTypeBuilder<BcmCmpRelatedCrisesResponsePlanVw> entity)
        {
            entity.ToView("BCM_CMP_RelatedCrisesResponsePlanVW");


        }
    }
}
