using Logix.Application.DTOs.Main;
using Logix.Application.Wrapper;
using Logix.Domain.Main;

namespace Logix.Application.Interfaces.IServices.Main
{
    public interface IAuthService
    {
        Task<IResult<SysUserVw>> Login(LoginDto login);
        Task<IResult<SysUser>> GetByName(string username);
        Task<IResult<SysUser>> GetById(long id);
        Task<IResult<IEnumerable<SysUserVw>>> GetUsersByEmpId(int empId, long userId);
        string GetJWTToken(SysUserVw user, string secret, int lang);
        // Task<IResult<UserViewDto>> CreateUser(CreateUserDto user);
    }
}
