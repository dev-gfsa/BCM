using Logix.Domain.BCM.BCM_CR;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.CR
{
    public class BcmCrThreatVwConfig : IEntityTypeConfiguration<BcmCrThreatVw>
    {
        public void Configure(EntityTypeBuilder<BcmCrThreatVw> entity)
        {
            entity.ToView("BCM_CR_Threat_VW");
        }
    }
}