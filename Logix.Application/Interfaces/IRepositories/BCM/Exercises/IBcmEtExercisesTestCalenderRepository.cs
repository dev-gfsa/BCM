
using System.Linq.Expressions;
using Logix.Application.DTOs.BCM.Exercises;
using Logix.Domain.BCM.Excersise;
using Logix.Domain.BCM.Exercises;

namespace Logix.Application.Interfaces.IRepositories.BCM.Exercises
{
    public interface IBcmEtExercisesTestCalenderRepository : IGenericRepository<BcmEtExercisesTestCalender>
    {
        Task<List<BcmEtExercisesTestCalenderVw>> GetAllVW(Expression<Func<BcmEtExercisesTestCalenderVw, bool>> expression);

        Task<List<CalenderList>> GetAllCalender();
    }

}
