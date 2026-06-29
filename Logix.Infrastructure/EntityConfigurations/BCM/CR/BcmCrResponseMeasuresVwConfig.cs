using Logix.Domain.BCM.BCM_CR;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.CR
{
    public class BcmCrResponseMeasuresVwConfig : IEntityTypeConfiguration<BcmCrResponseMeasuresVw>
    {
        public void Configure(EntityTypeBuilder<BcmCrResponseMeasuresVw> entity)
        {
            entity.ToView("BCM_CR_Response_Measures_VW");
        }
    }
}