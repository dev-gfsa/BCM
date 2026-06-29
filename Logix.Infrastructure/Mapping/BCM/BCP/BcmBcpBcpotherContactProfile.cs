using AutoMapper;
using Logix.Application.DTOs.BCM.BCP;
using Logix.Domain.BCM.BCP;

namespace Logix.Infrastructure.Mapping.BCM.BCP
{
    public class BcmBcpBcpotherContactProfile : Profile //BcpPlanAuthor 
    {
        public BcmBcpBcpotherContactProfile()
        {
            CreateMap<BcmBcpBcpotherContactDto, BcmBcpBcpotherContact>().ReverseMap();

            //Mapping CreateDto To Entity
            CreateMap<BcmBcpBcpotherContactEditDto, BcmBcpBcpotherContactDto>().ReverseMap();

            //Mapping EditDto To Entity
            CreateMap<BcmBcpBcpotherContactEditDto, BcmBcpBcpotherContact>().ReverseMap();
        }
    }
}
