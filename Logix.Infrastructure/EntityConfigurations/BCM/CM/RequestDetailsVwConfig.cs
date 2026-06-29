using Logix.Domain.BCM.CM;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.BCM.CM
{
    public class RequestDetailsVwConfig : IEntityTypeConfiguration<RequestDetailsVw>
    {
        public void Configure(EntityTypeBuilder<RequestDetailsVw> entity)
        {
            entity.ToView("Request_Details_VW");
        }

    }
}
