using Logix.Application.DTOs.BCM.Exercises;
using Logix.Domain.BCM.Exercises;

namespace Logix.Application.Interfaces.IServices.BCM.Exercises
{
    public interface IBcmEtCheckListExerciseReviewCommentService : IGenericQueryService<BcmEtCheckListExerciseReviewCommentDto, BcmEtCheckListExerciseReviewCommentVw>, IGenericWriteService<BcmEtCheckListExerciseReviewCommentAddDto, BcmEtCheckListExerciseReviewCommentEditDto>
    {

    }
}
