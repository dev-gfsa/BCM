using Logix.Application.DTOs.BCM.CR;
using Logix.Application.Wrapper;
using Logix.Domain.BCM.BCM_CR;

namespace Logix.Application.Interfaces.IServices.BCM.CR
{
    public interface IBcmTeamContactService : IGenericQueryService<BcmTeamContactDto, BcmTeamContactVw>, IGenericWriteService<BcmTeamContactAddDto, BcmTeamContactEditDto> //BcmTeamContact 
    {
        Task<IResult> UpdateParentId(long Id, CancellationToken cancellationToken = default);
        //  Task GetAll(Expression<Func<BcmTeamContactDto, bool>> filterExpression);
    }

}
