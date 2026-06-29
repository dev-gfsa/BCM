using Logix.Domain.BCM.CM;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.CM
{
    public class BcmCmAffectedDocumentVwConfig : IEntityTypeConfiguration<BcmCmAffectedDocumentVw>
    {
        public void Configure(EntityTypeBuilder<BcmCmAffectedDocumentVw> entity)
        {
            entity.ToView("BCM_CM_Affected_Document_VW");
        }

    }
}
