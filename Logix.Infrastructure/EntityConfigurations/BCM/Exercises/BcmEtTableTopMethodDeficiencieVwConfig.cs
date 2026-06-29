using Logix.Domain.BCM.Exercises;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.Exercises
{
    public class BcmEtTableTopMethodDeficiencieVwConfig : IEntityTypeConfiguration<BcmEtTableTopMethodDeficiencieVw>
    {
        public void Configure(EntityTypeBuilder<BcmEtTableTopMethodDeficiencieVw> entity)
        {

            entity.ToView("BCM_ET_TableTopMethodDeficiencie_VW");
        }
    }
}
