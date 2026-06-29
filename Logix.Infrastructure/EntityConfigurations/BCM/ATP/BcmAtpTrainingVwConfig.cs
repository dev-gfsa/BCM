using Logix.Domain.BCM.ATP;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.ATP
{
    public class BcmAtpTrainingVwConfig : IEntityTypeConfiguration<BcmAtpTrainingVw>
    {
        public void Configure(EntityTypeBuilder<BcmAtpTrainingVw> entity)
        {
            entity.ToView("BCM_ATP_TrainingVw");
        }
    }
}
