using Logix.Domain.BCM.OCP;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.COP
{
    public class BcmCopExternalServiceProvidersVwConfig : IEntityTypeConfiguration<BcmCopExternalServiceProvidersVw>
    {
        public void Configure(EntityTypeBuilder<BcmCopExternalServiceProvidersVw> entity)
        {
            entity.ToView("BCM_COP_ExternalServiceProvidersVw");
        }
    }
}