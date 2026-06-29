using Logix.Domain.BCM.BCP;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.BCP
{
    public class BcmBcpSupportingDocumentsVwConfig : IEntityTypeConfiguration<BcmBcpSupportingDocumentsVw> //BcmBcpSupportingDocumentsVw 
    {
        public void Configure(EntityTypeBuilder<BcmBcpSupportingDocumentsVw> entity)
        {
            entity.ToView("BCM_BCP_SupportingDocumentsVw");
        }
    }
}
