using Logix.Domain.BCM.Framework;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.Framework
{
    public class BcmTeamsVwConfig : IEntityTypeConfiguration<BcmTeamsVw> //TeamVw 
    {
        public void Configure(EntityTypeBuilder<BcmTeamsVw> entity)
        {
            entity.ToView("BCM_Teams_VW", "UBcm");
        }
    }
}
