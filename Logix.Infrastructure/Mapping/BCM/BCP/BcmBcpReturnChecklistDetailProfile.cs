using AutoMapper;
using Logix.Application.DTOs.BCM.BCP;
using Logix.Domain.BCM.BCP;

namespace Logix.Infrastructure.Mapping.BCM.BCP
{
    public class BcmBcpReturnChecklistDetailProfile : Profile //BcpPlanAuthor 
    {
        public BcmBcpReturnChecklistDetailProfile()
        {
            CreateMap<BcmBcpReturnChecklistDetailDto, BcmBcpReturnChecklistDetail>().ReverseMap();

            //Mapping CreateDto To Entity
            CreateMap<BcmBcpReturnChecklistDetailEditDto, BcmBcpReturnChecklistDetailDto>().ReverseMap();

            //Mapping EditDto To Entity
            CreateMap<BcmBcpReturnChecklistDetailEditDto, BcmBcpReturnChecklistDetail>().ReverseMap();
        }
    }
}
