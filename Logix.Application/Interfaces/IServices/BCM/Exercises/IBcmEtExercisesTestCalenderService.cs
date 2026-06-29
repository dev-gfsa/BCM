using Logix.Application.DTOs.BCM.Exercises;
using Logix.Application.Wrapper;
using Logix.Domain.BCM.Exercises;

namespace Logix.Application.Interfaces.IServices.BCM.Excersise
{
    public interface IBcmEtExercisesTestCalenderService : IGenericQueryService<BcmEtExercisesTestCalenderDto, BcmEtExercisesTestCalenderVw>, IGenericWriteService<BcmEtExercisesTestCalenderAddDto, BcmEtExercisesTestCalenderEditDto>
    {
        Task<IResult<string>> CalenderAdd(CalenderAdd obj, CancellationToken cancellationToken = default);

        Task<IResult<string>> CalendarEdit(CalenderEdit obj, CancellationToken cancellationToken = default);
        Task<IResult<List<CalenderList>>> GetAllCalender(CancellationToken cancellationToken = default);

        Task<IResult<List<CalenderList>>> SearchCalender(BcmEtCalenderFilterDto filter, CancellationToken cancellationToken = default);

        Task<IResult<List<BcmPlanTestVw>>> GetPlanTestVw(CancellationToken cancellationToken = default);

    }

}
