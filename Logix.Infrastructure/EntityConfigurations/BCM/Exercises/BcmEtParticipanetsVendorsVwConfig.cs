using Logix.Domain.BCM.Exercises;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.Exercises
{
    public class BcmEtParticipanetsVendorsVwConfig : IEntityTypeConfiguration<BcmEtParticipanetsVendorsVw>
    {
        public void Configure(EntityTypeBuilder<BcmEtParticipanetsVendorsVw> entity)
        {
            entity.ToView("BCM_ET_ParticipanetsVendors_VW");

        }
    }
}
