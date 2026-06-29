using Logix.Application.Interfaces.IServices.WH;

namespace Logix.Application.Interfaces.IServices
{
    public interface IWhServiceManager
    {

        IWhUnitService WhUnitService { get; }
        IWhInventoryService WhInventoryService { get; }
        IWhItemService WhItemService { get; }
        IWhInventoriesDetaileService WhInventoriesDetaileService { get; }
        IWhTransactionsTypeService WhTransactionsTypeService { get; }
        IWhItemTemplateService WhItemTemplateService { get; }
    }
}
