using AutoMapper;
using Logix.Application.DTOs.BCM.CR;
using Logix.Domain.BCM.BCM_CR;

namespace Logix.Infrastructure.Mapping.BCM.CR
{
    public class BcmCrEmergencyContactProfile : Profile //BcmCrEmergencyContact 
    {
        public BcmCrEmergencyContactProfile()
        {
            CreateMap<BcmCrEmergencyContactDto, BcmCrEmergencyContact>().ReverseMap();

            //Mapping CreateDto To Entity
            CreateMap<BcmCrEmergencyContactAddDto, BcmCrEmergencyContact>().ReverseMap();

            //Mapping EditDto To Entity
            CreateMap<BcmCrEmergencyContactEditDto, BcmCrEmergencyContact>().ReverseMap();
        }
    }
}
