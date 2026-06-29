using Logix.Domain.BCM.BCM_CR;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.CR
{
    public class BcmTeamContactVwConfig : IEntityTypeConfiguration<BcmTeamContactVw>
    {
        public void Configure(EntityTypeBuilder<BcmTeamContactVw> entity)
        {


            entity.ToView("BCM_Team_Contact_VW", "UBcm");
        }
    }
}