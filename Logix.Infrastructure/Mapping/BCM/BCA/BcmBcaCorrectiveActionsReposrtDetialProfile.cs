using AutoMapper;
using Logix.Application.DTOs.BCM.BCA;
using Logix.Domain.BCM.BCA;

namespace Logix.Infrastructure.Mapping.IMP
{
    public class BcmBcaCorrectiveActionsReposrtDetialProfile : Profile
    {
        public BcmBcaCorrectiveActionsReposrtDetialProfile()
        {
            CreateMap<BcmBcaCorrectiveActionsReposrtDetialDto, BcmBcaCorrectiveActionsReposrtDetial>().ReverseMap();
            CreateMap<BcmBcaCorrectiveActionsReposrtDetialEditDto, BcmBcaCorrectiveActionsReposrtDetial>().ReverseMap();
            CreateMap<BcmBcaCorrectiveActionsReposrtDetialEditDto, BcmBcaCorrectiveActionsReposrtDetialDto>().ReverseMap();
        }
    }
}
