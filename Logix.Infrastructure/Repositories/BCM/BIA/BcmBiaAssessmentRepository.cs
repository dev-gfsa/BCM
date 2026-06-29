using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using Dapper;
using Logix.Application.DTOs.BCM.BIA;
using Logix.Application.Interfaces.IRepositories.BCM.BIA;
using Logix.Domain.BCM.BIA;
using Logix.Infrastructure.DbContexts;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Logix.Infrastructure.Repositories.BCM.BIA
{
    public class BcmBiaAssessmentRepository : GenericRepository<BcmBiaAssessment>, IBcmBiaAssessmentRepository
    {
        private readonly ApplicationDbContext _context;

        public BcmBiaAssessmentRepository(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }

    }
}

