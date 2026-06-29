using Logix.Application.Interfaces.IRepositories.BCM.Exercises;
using Logix.Domain.BCM.Exercises;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.Exercises
{
    public class BcmEtExerciseRepository : GenericRepository<BcmEtExercise>, IBcmEtExerciseRepository

    {
        private readonly ApplicationDbContext _context;
        public BcmEtExerciseRepository(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }


    }
}



