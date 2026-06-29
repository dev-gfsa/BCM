using Logix.Domain.BCM.CDI;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.CDI
{


    public class BcmCdiReviewingAuthorityVwConfig : IEntityTypeConfiguration<BcmCdiReviewingAuthorityVw>
    {
        public void Configure(EntityTypeBuilder<BcmCdiReviewingAuthorityVw> entity)
        {
            entity.ToView("BCM_CDI_ReviewingAuthorityVw");

        }
    }

}


