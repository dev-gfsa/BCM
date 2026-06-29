using Logix.Domain.BCM.OCP;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.COP
{
    public class BcmCopServiceProviderAssessmentChecklistVwConfig : IEntityTypeConfiguration<BcmCopServiceProviderAssessmentChecklistVw>
    {
        public void Configure(EntityTypeBuilder<BcmCopServiceProviderAssessmentChecklistVw> entity)
        {
            entity.ToView("BCM_COP_ServiceProviderAssessmentChecklistVw");
        }
    }
}
