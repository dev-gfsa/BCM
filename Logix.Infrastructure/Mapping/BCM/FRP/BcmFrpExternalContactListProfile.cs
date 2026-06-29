using AutoMapper;
using Logix.Application.DTOs.BCM.FRP;
using Logix.Domain.BCM.FRP;

namespace Logix.Infrastructure.Mapping.BCM.FRP

{
    public class BcmFrpExternalContactListProfile : Profile //BcmFrpExternalDependency 
    {
        public BcmFrpExternalContactListProfile()
        {
            CreateMap<BcmFrpExternalContactListDto, BcmFrpExternalContactList>().ReverseMap();

            //Mapping CreateDto To Entity
            CreateMap<BcmFrpExternalContactListEditDto, BcmFrpExternalContactListDto>().ReverseMap();

            //Mapping EditDto To Entity
            CreateMap<BcmFrpExternalContactListEditDto, BcmFrpExternalContactList>().ReverseMap();
        }
    }


}

