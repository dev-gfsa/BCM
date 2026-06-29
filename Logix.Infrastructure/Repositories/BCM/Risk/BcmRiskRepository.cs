using System.Data;
using System.Data.SqlClient;
using System.Dynamic;
using Logix.Application.Interfaces.IRepositories.BCM.Risk;
using Logix.Domain.BCM.Risk;
using Logix.Infrastructure.DbContexts;
using Microsoft.Extensions.Configuration;

namespace Logix.Infrastructure.Repositories.BCM.Risk
{
    public class BcmRiskRepository : GenericRepository<BcmRisk>, IBcmRiskRepository
    {
        private readonly ApplicationDbContext context;
        private readonly IConfiguration configuration;

        // تعديل الـ constructor لتمرير IConfiguration
        public BcmRiskRepository(ApplicationDbContext context, IConfiguration configuration) : base(context)
        {
            this.context = context;
            this.configuration = configuration; // تعيين IConfiguration
        }

        public async Task<IEnumerable<dynamic>> GetRiskAssessmentMatrixInitial()
        {
            List<dynamic> result = new List<dynamic>();

            try
            {
                // استخدام configuration الممررة للحصول على ConnectionString
                using (SqlConnection objCnn = new SqlConnection(configuration.GetConnectionString("LogixLocal")))
                {
                    await objCnn.OpenAsync();
                    using (SqlCommand command = new SqlCommand("GetRiskAssessmentMatrixInitial", objCnn))
                    {
                        using (SqlDataReader reader = await command.ExecuteReaderAsync())
                        {
                            DataTable dataTable = new DataTable();
                            dataTable.Load(reader);

                            foreach (DataRow row in dataTable.Rows)
                            {
                                dynamic reportDto = new ExpandoObject();
                                var reportDictionary = (IDictionary<string, object>)reportDto;

                                foreach (DataColumn column in dataTable.Columns)
                                {
                                    reportDictionary[column.ColumnName] = row[column] != DBNull.Value ? row[column] : "";
                                }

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




    }
}
