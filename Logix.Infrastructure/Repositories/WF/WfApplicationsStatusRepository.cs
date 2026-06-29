using System.Data;
using Logix.Application.DTOs.WF;
using Logix.Application.Interfaces.IRepositories.WF;
using Logix.Domain.WF;
using Logix.Infrastructure.DbContexts;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace Logix.Infrastructure.Repositories.WF
{
    public class WfApplicationsStatusRepository : GenericRepository<WfApplicationsStatus>, IWfApplicationsStatusRepository
    {
        private readonly ApplicationDbContext context;

        public WfApplicationsStatusRepository(ApplicationDbContext context) : base(context)
        {
            this.context = context;
        }

        public async Task<string> InsertApplicationsStatus(WfApplicationsStatusDto entity)
        {
            try
            {
                using (SqlConnection objCnn = new SqlConnection(context.Database.GetDbConnection().ConnectionString))
                using (SqlCommand objCmd = objCnn.CreateCommand())
                {
                    objCmd.CommandType = CommandType.StoredProcedure;
                    objCmd.CommandText = "[WF_Applications_Status_SP]";

                    objCmd.Parameters.AddWithValue("@ID", entity.Id);
                    objCmd.Parameters.AddWithValue("@Applications_ID", entity.ApplicationsId);
                    objCmd.Parameters.AddWithValue("@Applicants_ID", entity.ApplicantsId);
                    objCmd.Parameters.AddWithValue("@Status_ID", entity.StatusId);
                    objCmd.Parameters.AddWithValue("@New_Status_ID", entity.NewStatusId);
                    objCmd.Parameters.AddWithValue("@Step_ID", entity.StepId);
                    objCmd.Parameters.AddWithValue("@Note", entity.Note);
                    objCmd.Parameters.AddWithValue("@Council_No", entity.CouncilNo);
                    objCmd.Parameters.AddWithValue("@Council_Date", entity.CouncilDate);
                    objCmd.Parameters.AddWithValue("@CreatedBy", entity.CreatedBy);
                    objCmd.Parameters.AddWithValue("@CMDTYPE", 1);
                    objCmd.CommandTimeout = 600;
                    await objCnn.OpenAsync();
                    var obj = await objCmd.ExecuteScalarAsync();

                    return obj?.ToString() ?? "";
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred: {ex.Message}");
                throw;
            }
        }
    }
}
