using Logix.Application.DTOs.Main;
using Logix.Application.Wrapper;
using Logix.Domain.Main;

namespace Logix.Application.Interfaces.IServices.Main
{
    public interface ISysUserService : IGenericQueryService<SysUserDto, SysUserVw>, IGenericWriteService<SysUserAddDto, SysUserEditDto>
    {

        Task<IResult<string>> UpdetProfile(SysUserEditprofilDto entity, CancellationToken cancellationToken = default);
        Task<string?> GetUserPhotoPathAsync(long userId); // لجلب مسار الصورة
        Task<bool> RemoveUserPhotoPathAsync(long userId); // لإزالة مسار الصورة
        Task<string?> GetUserPhotoPath(long userId);
    }
}
