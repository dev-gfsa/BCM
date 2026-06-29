using Logix.Domain.BCM.Exercises;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.Exercises
{
    public class BcmEtTableTopPersonsInvolvedVwConfig : IEntityTypeConfiguration<BcmEtTableTopPersonsInvolvedVw>
    {
        public void Configure(EntityTypeBuilder<BcmEtTableTopPersonsInvolvedVw> entity)
        {

            entity.ToView("BCM_ET_TableTopPersonsInvolved_VW");
        }
    }
}
