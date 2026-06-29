using Logix.Domain.BCM.BCM_CR;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.CR
{
    public class BcmCrThreatsPlansVwConfig : IEntityTypeConfiguration<BcmCrThreatsPlansVw>
    {
        public void Configure(EntityTypeBuilder<BcmCrThreatsPlansVw> entity)
        {
            entity.ToView("BCM_CR_Threats_Plans_VW");
        }
    }

}