using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Logix.Application.DTOs.Main;
using Logix.Application.Interfaces.IRepositories.Main;
using Logix.Application.Interfaces.IServices.Main;
using Logix.Application.Wrapper;
using Logix.Domain.Main;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace Logix.Application.Services.Main
{
    public class AuthService : IAuthService
    {
        private readonly ISysUserRepository userRepository;
        private readonly IConfiguration config;

        public AuthService(ISysUserRepository userRepository, IConfiguration config)
        {
            this.userRepository = userRepository;
            this.config = config;
        }
        public async Task<IResult<SysUserVw>> Login(LoginDto login)
        {
            try
            {
                if (login == null) return await Result<SysUserVw>.FailAsync($"Error in login of: {GetType()}, the passed entity is NULL !!!.");

                if (string.IsNullOrEmpty(login.UserName))
                {
                    return await Result<SysUserVw>.FailAsync($"Username is required");
                }

                if (string.IsNullOrEmpty(login.Password) || login.Password.Count() < 3)
                {
                    return await Result<SysUserVw>.FailAsync($"Password is required");
                }
                var user = await userRepository.GetOne(u => u.UserName == login.UserName && u.Enable == 1 && u.Isdel == false && u.IsAgree == true);

                if (user == null)
                {
                    return await Result<SysUserVw>.FailAsync($"User not found or account is disabled");
                }
                var userVw = await userRepository.Login(login.UserName, login.Password, login.FacilityId);
                if (userVw == null)
                {
                    return await Result<SysUserVw>.FailAsync($"User not found");
                }
                /* if (!await CheckPassword(user, login.Password))
                 {
                     return await Result<AuthDto>.FailAsync($"password not correct");
                 }*/
                return await Result<SysUserVw>.SuccessAsync(userVw, "login done successfully");

            }
            catch (Exception exp)
            {
                return await Result<SysUserVw>.FailAsync($"{exp.Message}");
            }
        }

        public string GetJWTToken(SysUserVw user, string secret, int lang)
        {
            // authentication successful so generate jwt token
            var tokenHandler = new JwtSecurityTokenHandler();
            /*            var appSetting = config.GetSection("AppSettings");
                        var secret = appSetting.GetValue<string>("Secret");*/
            var key = Encoding.UTF8.GetBytes(secret);

            List<Claim> claims = new List<Claim>
                {
                    new Claim("Username", user.UserName),
                    new Claim("FullName", user.UserFullname),
                    new Claim("EmpCode", user.EmpCode),
                    new Claim("EmpId", user.EmpId.ToString()),
                    new Claim("GroupId", user.GroupsId),
                    new Claim("UserId", user.UserId.ToString()),
                    new Claim("DeptId", user.BcmDepartmentId.ToString()),
                    new Claim("Language", lang.ToString()), 
                };
            SigningCredentials signingCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256);

            var tokenOptions = new JwtSecurityToken
            (

            claims: claims,
            expires: DateTime.UtcNow.AddYears(1),
            signingCredentials: signingCredentials
            );

            var token = tokenHandler.WriteToken(tokenOptions);

            return token;
        }
        public async Task<IResult<SysUser>> GetByName(string username)
        {
            try
            {
                if (string.IsNullOrEmpty(username))
                {
                    return await Result<SysUser>.FailAsync($"Username is required");
                }
                var user = await userRepository.GetOne(u => u.UserName == username && u.Enable == 1 && u.Isdel == false && u.IsAgree == true);
                if (user == null)
                {
                    return await Result<SysUser>.FailAsync($"account not found");
                }
                return await Result<SysUser>.SuccessAsync(user, $"");
            }
            catch (Exception exp)
            {
                return await Result<SysUser>.FailAsync($"EXP: {exp.Message}");
            }
        }

        public async Task<IResult<SysUser>> GetById(long id)
        {
            try
            {
                if (id == 0)
                {
                    return await Result<SysUser>.FailAsync($"userId is required");
                }
                var user = await userRepository.GetOne(u => u.UserId == id && u.Enable == 1 && u.Isdel == false && u.IsAgree == true);
                if (user == null)
                {
                    return await Result<SysUser>.FailAsync($"user not found");
                }
                return await Result<SysUser>.SuccessAsync(user, $"");
            }
            catch (Exception exp)
            {
                return await Result<SysUser>.FailAsync($"EXP: {exp.Message}");
            }
        }

        public async Task<IResult<IEnumerable<SysUserVw>>> GetUsersByEmpId(int empId, long userId)
        {
            try
            {
                if (empId == 0 || userId == 0)
                {
                    return await Result<IEnumerable<SysUserVw>>.FailAsync($"Username is required");
                }
                var users = await userRepository.GetUsersByEmpId(empId, userId);
                if (users == null)
                {
                    return await Result<IEnumerable<SysUserVw>>.FailAsync($"no users found for this employee");
                }
                return await Result<IEnumerable<SysUserVw>>.SuccessAsync(users, $"");
            }
            catch (Exception exp)
            {
                return await Result<IEnumerable<SysUserVw>>.FailAsync($"EXP: {exp.Message}");
            }
        }

        /*private async Task<bool> CheckPassword(SysUser user, string password)
        {
            try
            {
                var hasher = new PasswordHasher();
                if (user == null || password == null) return false;

                return hasher.VerifyPassword(password, user.Password);
            }
            catch (Exception)
            {

                return false;
            }
        }*/

    }
}
