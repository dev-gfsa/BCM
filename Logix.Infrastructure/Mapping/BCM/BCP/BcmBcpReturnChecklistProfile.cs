using AutoMapper;
using Logix.Application.DTOs.BCM.BCP;
using Logix.Domain.BCM.BCP;

namespace Logix.Infrastructure.Mapping.BCM.BCP
{
    public class BcmBcpReturnChecklistProfile : Profile //BcpPlanAuthor 
    {
        public BcmBcpReturnChecklistProfile()
        {
            CreateMap<BcmBcpReturnChecklistDto, BcmBcpReturnChecklist>().ReverseMap();

            //Mapping CreateDto To Entity
            CreateMap<BcmBcpReturnChecklistEditDto, BcmBcpReturnChecklistDto>().ReverseMap();

            //Mapping EditDto To Entity
            CreateMap<BcmBcpReturnChecklistEditDto, BcmBcpReturnChecklist>().ReverseMap();
        }
    }
}
