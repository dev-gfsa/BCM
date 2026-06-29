using Logix.Domain.BCM.BCM_CR;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.CR
{
    public class BcmCrEmergencyContactVwConfig : IEntityTypeConfiguration<BcmCrEmergencyContactVw>
    {
        public void Configure(EntityTypeBuilder<BcmCrEmergencyContactVw> entity)
        {
            entity.ToView("BCM_CR_Emergency_Contact_VW");
        }
    }
}