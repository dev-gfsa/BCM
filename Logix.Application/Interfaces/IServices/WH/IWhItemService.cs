using Logix.Application.DTOs.WH;

namespace Logix.Application.Interfaces.IServices.WH
{
    public interface IWhItemService : IGenericQueryService<WhItemDto>, IGenericWriteService<WhItemDto, WhItemEditDto>
    {

    }


}
