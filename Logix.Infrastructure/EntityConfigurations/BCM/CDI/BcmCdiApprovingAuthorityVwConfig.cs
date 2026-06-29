using Logix.Domain.BCM.CDI;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.CDI
{
    public class BcmCdiApprovingAuthorityVwConfig : IEntityTypeConfiguration<BcmCdiApprovingAuthorityVw>
    {
        public void Configure(EntityTypeBuilder<BcmCdiApprovingAuthorityVw> entity)
        {
            entity.ToView("BCM_CDI_ApprovingAuthorityVw");

        }
    }
}