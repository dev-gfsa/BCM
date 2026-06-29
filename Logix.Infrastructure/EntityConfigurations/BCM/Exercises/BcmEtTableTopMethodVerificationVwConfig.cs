using Logix.Domain.BCM.Exercises;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.Exercises
{
    public class BcmEtTableTopMethodVerificationVwConfig : IEntityTypeConfiguration<BcmEtTableTopMethodVerificationVw>
    {
        public void Configure(EntityTypeBuilder<BcmEtTableTopMethodVerificationVw> entity)
        {
            entity.ToView("BCM_ET_TableTopMethodVerification_VW");

        }
    }
}
