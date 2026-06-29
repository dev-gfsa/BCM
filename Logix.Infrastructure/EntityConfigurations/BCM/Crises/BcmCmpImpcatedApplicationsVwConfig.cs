using Logix.Domain.BCM.Crises;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;


namespace Logix.Infrastructure.EntityConfigurations.BCM.Crises
{
    public class BcmCmpImpcatedApplicationsVwConfig : IEntityTypeConfiguration<BcmCmpImpcatedApplicationsVw>
    {
        public void Configure(EntityTypeBuilder<BcmCmpImpcatedApplicationsVw> entity)
        {
            entity.ToView("BCM_CMP_ImpcatedApplications_VW");



        }
    }


}
