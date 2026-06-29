using Logix.Domain.BCM.CDI;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.CDI
{

    public class BcmCdiDocumentChangeRequestVwConfig : IEntityTypeConfiguration<BcmCdiDocumentChangeRequestVw>
    {
        public void Configure(EntityTypeBuilder<BcmCdiDocumentChangeRequestVw> entity)
        {
            entity.ToView("BCM_CDI_DocumentChangeRequestVw");

        }
    }

}