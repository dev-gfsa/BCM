using Logix.Application.Interfaces.IRepositories.BCM.Framework;
using Logix.Domain.BCM.Framework;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.Framework
{
    public class BcmDocumentAuthorRepository : GenericRepository<BcmDocumentAuthor>, IBcmDocumentAuthorRepository //DocumentAuthor 
    {
        public BcmDocumentAuthorRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
