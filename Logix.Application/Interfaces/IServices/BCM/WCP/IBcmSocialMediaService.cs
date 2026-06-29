
using Logix.Application.DTOs.BCM.WCP;
using Logix.Domain.BCM.WCP;

namespace Logix.Application.Interfaces.IServices.BCM.WCP

{
    public interface IBcmSocialMediaService : IGenericQueryService<BcmSocialMediaDto, BcmSocialMedia>, IGenericWriteService<BcmSocialMediaAddDto, BcmSocialMediaEditDto> //BcmSocialMedia 
    {


    }

}
