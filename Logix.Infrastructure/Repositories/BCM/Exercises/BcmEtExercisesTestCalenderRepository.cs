
using System.Linq.Expressions;
using Logix.Application.DTOs.BCM.Exercises;
using Logix.Application.Interfaces.IRepositories.BCM.Exercises;
using Logix.Domain.BCM.Excersise;
using Logix.Domain.BCM.Exercises;
using Logix.Infrastructure.DbContexts;
using Microsoft.EntityFrameworkCore;

namespace Logix.Infrastructure.Repositories.BCM.Exercises
{
    public class BcmEtExercisesTestCalenderRepository : GenericRepository<BcmEtExercisesTestCalender>, IBcmEtExercisesTestCalenderRepository

    {
        private readonly ApplicationDbContext _context;
        public BcmEtExercisesTestCalenderRepository(ApplicationDbContext context) : base(context)
        {
            this._context = context;
        }

        public async Task<List<BcmEtExercisesTestCalenderVw>> GetAllVW(Expression<Func<BcmEtExercisesTestCalenderVw, bool>> expression)
        {
            return await _context.Set<BcmEtExercisesTestCalenderVw>().Where(expression).ToListAsync();
        }

        public async Task<List<CalenderList>> GetAllCalender()
        {
            try
            {

                var calenderList = await _context.BcmEtExercisesTestCalenderVw
                .Where(o => o.IsDeleted == false)
                .ToListAsync();

                var calenderIds = calenderList.Select(o => o.Id).ToList();

                var timeCalenders = await _context.BcmEtTimeExercisesTestCalenders
               .Where(tc => tc.ExercisesTestCalenderId.HasValue && calenderIds.Contains(tc.ExercisesTestCalenderId.Value) && tc.IsDeleted == false)
               .ToListAsync();
                var result = calenderList.Select(c => new CalenderList
                {
                    Id = c.Id,
                    
                    TestCalenderType = c.TestCalenderType,
                    TestType = c.TestType,
                    PlanToTestid = c.PlanToTestid,
                    Plantest = c.PlanName,
                    TestFrequency = c.TestFrequency,
                    ExerciseId = c.ExerciseId,
                    Frquency = c.Frquency,
                    IsDeleted = c.IsDeleted,
                    TemsList = timeCalenders.Where(tc => tc.ExercisesTestCalenderId == c.Id).Select(tc => new BcmEtTimeExercisesTestCalenderDto
                    {
                        Id = tc.Id,
                        Year = tc.Year,
                        Q1 = tc.Q1,
                        Q2 = tc.Q2,
                        Q3 = tc.Q3,
                        Q4 = tc.Q4,
                        ExercisesTestCalenderId = tc.ExercisesTestCalenderId,
                        YearId = tc.YearId,
                        IsDeleted = tc.IsDeleted,

                    }).ToList()
                }).ToList();

                return result;


            }
            catch (Exception ex)
            {
                throw new NotImplementedException();
            }
        }

    }
}



