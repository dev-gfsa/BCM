using Logix.Application.DTOs.WH;

namespace Logix.Application.Interfaces.IServices.WH
{
    public interface IWhInventoryService : IGenericQueryService<WhInventoryDto>, IGenericWriteService<WhInventoryDto, WhInventoryEditDto>
    {

    }


}
