using System.Data;
using System.Data.SqlClient;
using Logix.Application.Interfaces.IRepositories.Main;
using Logix.Infrastructure.DbContexts;
using Microsoft.EntityFrameworkCore;

namespace Logix.Infrastructure.Repositories.Main
{
    public class DbFunctionsRepository : IDbFunctionsRepository
    {
        private readonly ApplicationDbContext context;

        public DbFunctionsRepository(ApplicationDbContext context)
        {
            this.context = context;
        }

        public async Task<int> DateDiff_day2(string SDate, string EDate)
        {
            int result = 0;

            using (var connection = new SqlConnection(context.Database.GetDbConnection().ConnectionString))
            {
                await connection.OpenAsync();

                using (var command = connection.CreateCommand())
                {
                    command.CommandType = CommandType.Text;
                    command.CommandText = "SELECT dbo.DateDiff_day2(@SDate, @EDate)";
                    command.Parameters.Add(new SqlParameter("@SDate", SDate));
                    command.Parameters.Add(new SqlParameter("@EDate", EDate));
                    var obj = await command.ExecuteScalarAsync();

                    if (obj != null)
                    {
                        result = Convert.ToInt32(obj);
                    }
                }
            }

            return result;

        }
    }
}
