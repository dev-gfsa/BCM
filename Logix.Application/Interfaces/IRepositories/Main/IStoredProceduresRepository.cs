
using Logix.Application.DTOs.Main;
using Logix.Application.DTOs.WF;

namespace Logix.Application.Interfaces.IRepositories.Main
{
    public interface IStoredProceduresRepository
    {
        Task<IEnumerable<SendEmailDto>> WF_UsersEmail_App_Sp(long id);


        #region Stored Procedure in main system
        Task<string> GetDecryptUserPassword(long id);
        Task<string> AddUserByProcedure(SysUserAddDto obj);
        Task<string> EditUserByProcedure(SysUserEditDto obj);
        #endregion
    }

}
