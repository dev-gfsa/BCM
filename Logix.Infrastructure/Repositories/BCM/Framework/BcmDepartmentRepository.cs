using Logix.Application.DTOs.BCM.Framework;
using Logix.Application.Interfaces.IRepositories.BCM.Framework;
using Logix.Domain.BCM.Framework;
using Logix.Infrastructure.DbContexts;
using Microsoft.EntityFrameworkCore;

namespace Logix.Infrastructure.Repositories.BCM.Framework
{
    public class BcmDepartmentRepository : GenericRepository<BcmDepartment>, IBcmDepartmentRepository //Department 
    {
        readonly private ApplicationDbContext _context;
        public BcmDepartmentRepository(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }

      
    }
}
