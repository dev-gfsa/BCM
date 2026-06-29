using System.Data;
using System.Data.SqlClient;
using Logix.Application.DTOs.Main;
using Logix.Application.DTOs.WF;
using Logix.Application.Interfaces.IRepositories.Main;
using Logix.Infrastructure.DbContexts;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace Logix.Infrastructure.Repositories.Main
{
    public class StoredProceduresRepository : IStoredProceduresRepository
    {
        private readonly ApplicationDbContext context;
        private readonly IConfiguration configuration;


        public StoredProceduresRepository(ApplicationDbContext context, IConfiguration configuration) 
        {
            this.context = context;
            this.configuration = configuration;
        }



        public async Task<IEnumerable<SendEmailDto>> WF_UsersEmail_App_Sp(long id)
        {
            List<SendEmailDto> result = new List<SendEmailDto>();

            try
            {
                using (SqlConnection connection = new SqlConnection(context.Database.GetDbConnection().ConnectionString))
                {
                    await connection.OpenAsync();

                    using (SqlCommand command = new SqlCommand("WF_UsersEmail_App_Sp", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;
                        command.Parameters.Add(new SqlParameter("@App_ID", id));
                        command.CommandTimeout = 300;
                        using (SqlDataReader reader = await command.ExecuteReaderAsync())
                        {
                            DataTable dataTable = new DataTable();
                            dataTable.Load(reader);

                            foreach (DataRow row in dataTable.Rows)
                            {
                                SendEmailDto reportDto = new SendEmailDto
                                {
                                    Email = Convert.ToString(row[0]),
                                    Subject = Convert.ToString(row[1]),
                                };
                                result.Add(reportDto);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred: {ex.Message}");
                throw;
            }

            return result;

        }



        #region Stored Procedure in main system
        public async Task<string> GetDecryptUserPassword(long id)
        {
            using (var connection = new SqlConnection(configuration.GetConnectionString("LogixLocal")))
            {
                await connection.OpenAsync();

                string sql = "SELECT dbo.Sys_DECRYPT(USER_PASSWORD) FROM [SYS_USER_VW] WHERE USER_ID=@UserId";
                using (SqlCommand command = new SqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@UserId", id);
                    string decryptedPassword = (string)command.ExecuteScalar();

                    return decryptedPassword;
                }
            }
        }

        public async Task<string> AddUserByProcedure(SysUserAddDto entity)
        {
            try
            {
                using (SqlConnection objCnn = new SqlConnection(configuration.GetConnectionString("LogixLocal")))
                using (SqlCommand objCmd = objCnn.CreateCommand())
                {
                    objCmd.CommandType = CommandType.StoredProcedure;
                    objCmd.CommandText = "[SYS_USER_SP]";
                    objCmd.Parameters.AddWithValue("@USER_FULLNAME", entity.UserFullname);
                    objCmd.Parameters.AddWithValue("@USER_EMAIL", entity.Email);
                    objCmd.Parameters.AddWithValue("@USER_NAME", entity.UserName);
                    objCmd.Parameters.AddWithValue("@USER_PASSWORD", entity.PasswordHash);
                    objCmd.Parameters.AddWithValue("@Mobile", entity.Mobile);
                    objCmd.Parameters.AddWithValue("@Emp_ID", entity.EmpId);
                    objCmd.Parameters.AddWithValue("@Groups_ID", entity.GroupsId);
                    objCmd.Parameters.AddWithValue("@IsAgree", entity.IsAgree);
                    objCmd.Parameters.AddWithValue("@Enable", entity.Enable);
                    objCmd.Parameters.AddWithValue("@User_Photo", entity.UserPhoto);
                    objCmd.Parameters.AddWithValue("@CreatedBy", entity.CreatedBy);



                    objCmd.CommandTimeout = 600;
                    await objCnn.OpenAsync();
                    var obj = await objCmd.ExecuteScalarAsync();

                    return obj?.ToString() ?? "";
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }




        public async Task<string> EditUserByProcedure(SysUserEditDto entity)
        {
            try
            {
                using (SqlConnection objCnn = new SqlConnection(configuration.GetConnectionString("LogixLocal")))
                using (SqlCommand objCmd = objCnn.CreateCommand())
                {
                    objCmd.CommandType = CommandType.StoredProcedure;
                    objCmd.CommandText = "[SysUserEdite_Pro]";
                    objCmd.Parameters.AddWithValue("@USER_NAME", entity.UserName);
                    objCmd.Parameters.AddWithValue("@USER_PASSWORD", entity.StringUserPassword);
                    objCmd.Parameters.AddWithValue("@USER_FULLNAME", entity.UserFullname);
                    objCmd.Parameters.AddWithValue("@USER_EMAIL", entity.UserEmail);
                    objCmd.Parameters.AddWithValue("@UserID", entity.UserId);
                    objCmd.Parameters.AddWithValue("@Groups_ID", entity.GroupsId);
                    objCmd.Parameters.AddWithValue("@User_Photo", entity.UserPhoto);
                    objCmd.Parameters.AddWithValue("@Emp_ID", entity.EmpId);
                    objCmd.Parameters.AddWithValue("@IsAgree", entity.IsAgree);
                    objCmd.Parameters.AddWithValue("@Enable", entity.Enable);
                    objCmd.Parameters.AddWithValue("@Mobile", entity.Mobile);
                    objCmd.CommandTimeout = 600;
                    await objCnn.OpenAsync();
                    var obj = await objCmd.ExecuteScalarAsync();

                    return obj?.ToString() ?? "";
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }








        #endregion

    }
}
