using Logix.Application.Interfaces.IServices;
using Logix.Application.Interfaces.IServices.WH;

namespace Logix.Application.Services
{
    public class WhServiceManager : IWhServiceManager
    {
        private readonly IWhUnitService whUnitService;
        private readonly IWhInventoryService whInventoryService;
        private readonly IWhItemService whItemService;
        private readonly IWhInventoriesDetaileService whInventoriesDetaileService;
        private readonly IWhTransactionsTypeService whTransactionsTypeService;
        private readonly IWhItemTemplateService whItemTemplateService;

        public WhServiceManager(
            IWhUnitService whUnitService,
            IWhInventoryService whInventoryService,
            IWhItemService whItemService,
            IWhInventoriesDetaileService whInventoriesDetaileService,
            IWhTransactionsTypeService whTransactionsTypeService,
            IWhItemTemplateService whItemTemplateService
            )
        {
            this.whUnitService = whUnitService;
            this.whInventoryService = whInventoryService;
            this.whItemService = whItemService;
            this.whInventoriesDetaileService = whInventoriesDetaileService;
            this.whTransactionsTypeService = whTransactionsTypeService;
            this.whItemTemplateService = whItemTemplateService;
        }

        public IWhUnitService WhUnitService => whUnitService;
        public IWhInventoryService WhInventoryService => whInventoryService;
        public IWhItemService WhItemService => whItemService;
        public IWhInventoriesDetaileService WhInventoriesDetaileService => whInventoriesDetaileService;
        public IWhTransactionsTypeService WhTransactionsTypeService => whTransactionsTypeService;
        public IWhItemTemplateService WhItemTemplateService => whItemTemplateService;
    }
}
