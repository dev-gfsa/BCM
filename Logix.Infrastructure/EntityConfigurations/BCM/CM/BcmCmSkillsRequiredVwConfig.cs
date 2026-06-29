using Logix.Domain.BCM.CM;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.CM
{
    public class BcmCmSkillsRequiredVwConfig : IEntityTypeConfiguration<BcmCmSkillsRequiredVw>
    {
        public void Configure(EntityTypeBuilder<BcmCmSkillsRequiredVw> entity)
        {
            entity.ToView("BCM_CM_SkillsRequired_VW");
        }

    }

}
