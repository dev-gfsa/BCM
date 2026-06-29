using Logix.Application.Common;
using Logix.Application.Interfaces.IRepositories.WH;

namespace Logix.Application.Interfaces.IRepositories
{
    public interface IWhRepositoryManager
    {

        IWhUnitRepository WhUnitRepository { get; }
        IWhInventoryRepository WhInventoryRepository { get; }
        IWhItemRepository WhItemRepository { get; }
        IWhInventoriesDetaileRepository WhInventoriesDetaileRepository { get; }
        IUnitOfWork UnitOfWork { get; }
        IWhTransactionsTypeRepository WhTransactionsTypeRepository { get; }
        IWhItemTemplateRepository WhItemTemplateRepository { get; }
    }
}
