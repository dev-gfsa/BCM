using AutoMapper;
using Logix.Application.DTOs.BCM.BCP;
using Logix.Domain.BCM.BCP;

namespace Logix.Infrastructure.Mapping.BCM.BCP
{
    public class BcmBcpEmergencyContactProfile : Profile //BcpPlanAuthor 
    {
        public BcmBcpEmergencyContactProfile()
        {
            CreateMap<BcmBcpEmergencyContactDto, BcmBcpEmergencyContact>().ReverseMap();

            //Mapping CreateDto To Entity
            CreateMap<BcmBcpEmergencyContactEditDto, BcmBcpEmergencyContactDto>().ReverseMap();

            //Mapping EditDto To Entity
            CreateMap<BcmBcpEmergencyContactEditDto, BcmBcpEmergencyContact>().ReverseMap();
        }
    }
}
