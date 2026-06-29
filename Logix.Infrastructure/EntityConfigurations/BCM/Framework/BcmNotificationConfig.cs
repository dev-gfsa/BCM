using Logix.Domain.BCM.Main;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.Framework
{
    public class BcmNotificationConfig : IEntityTypeConfiguration<BcmNotification> //DocumentApprover 
    {
        public void Configure(EntityTypeBuilder<BcmNotification> entity)
        {

        }
    }
}
