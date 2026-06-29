using Logix.Application.DTOs.Main;
using Logix.Domain.Main;

namespace Logix.Application.Interfaces.IServices.Main
{
    public interface ISysCustomerTypeService : IGenericQueryService<SysCustomerTypeDto, SysCustomerType>, IGenericWriteService<SysCustomerTypeDto, SysCustomerTypeDto>
    {
    }

}
