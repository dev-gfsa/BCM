using Logix.Application.DTOs.Main;
using Logix.Application.Wrapper;
using Logix.Domain.Main;

namespace Logix.Application.Interfaces.IServices.Main
{
    public interface ISysScreenPermissionPropertyService : IGenericService<SysScreenPermissionPropertyDto>
    {
        Task<IResult<SysScreenPermissionPropertyDto>> GetByProperty(long propertyId, long userId);
        Task<IResult<SysScreenPermissionPropertiesVw>> GetByPropertyVw(long propertyId, long userId);
        Task<IResult<IEnumerable<SysScreenPermissionPropertiesVw>>> GetAllVw();
        Task<IResult<IEnumerable<SysScreenPermissionPropertiesVw>>> GetAllVw(long UserId, long ScreenId, CancellationToken cancellationToken = default);
        Task<IResult<IEnumerable<SysScreenPermissionPropertiesVw>>> FormScreenpPermissionProperty(IEnumerable<SysScreenPermissionPropertiesVw> list, CancellationToken cancellationToken = default);
    }
}
