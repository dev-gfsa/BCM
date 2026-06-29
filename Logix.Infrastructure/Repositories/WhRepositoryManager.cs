using Logix.Application.Common;
using Logix.Application.Interfaces.IRepositories;
using Logix.Application.Interfaces.IRepositories.WH;

namespace Logix.Infrastructure.Repositories
{

    public class WhRepositoryManager : IWhRepositoryManager
    {
        private readonly IWhUnitRepository whUnitRepository;
        private readonly IWhInventoryRepository whInventoryRepository;
        private readonly IWhItemRepository whItemRepository;
        private readonly IWhInventoriesDetaileRepository whInventoriesDetaileRepository;
        private readonly IWhTransactionsTypeRepository whTransactionsTypeRepository;
        private readonly IWhItemTemplateRepository whItemTemplateRepository;
        private readonly IUnitOfWork unitOfWork;

        public WhRepositoryManager(
            IWhUnitRepository whUnitRepository,
            IWhInventoryRepository whInventoryRepository,
            IWhItemRepository whItemRepository,
            IWhInventoriesDetaileRepository whInventoriesDetaileRepository,
            IWhTransactionsTypeRepository whTransactionsTypeRepository,
            IWhItemTemplateRepository whItemTemplateRepository,
            IUnitOfWork unitOfWork
            )
        {
            this.whUnitRepository = whUnitRepository;
            this.whInventoryRepository = whInventoryRepository;
            this.whItemRepository = whItemRepository;
            this.whInventoriesDetaileRepository = whInventoriesDetaileRepository;
            this.whTransactionsTypeRepository = whTransactionsTypeRepository;
            this.whItemTemplateRepository = whItemTemplateRepository;
            this.unitOfWork = unitOfWork;
        }

        public IWhUnitRepository WhUnitRepository => whUnitRepository;
        public IWhInventoryRepository WhInventoryRepository => whInventoryRepository;
        public IWhItemRepository WhItemRepository => whItemRepository;
        public IWhInventoriesDetaileRepository WhInventoriesDetaileRepository => whInventoriesDetaileRepository;
        public IWhTransactionsTypeRepository WhTransactionsTypeRepository => whTransactionsTypeRepository;
        public IWhItemTemplateRepository WhItemTemplateRepository => whItemTemplateRepository;
        public IUnitOfWork UnitOfWork => unitOfWork;
    }
}
