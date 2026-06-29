using Logix.Domain.BCM.Main;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.Main
{
    public class BcmPlansVwConfig : IEntityTypeConfiguration<BcmPlansVw> //BcmPlansVw 
    {
        public void Configure(EntityTypeBuilder<BcmPlansVw> entity)
        {
            entity.ToView("BCM_PlansVw");
        }
    }
}
