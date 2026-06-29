using AutoMapper;
using Logix.Application.DTOs.BCM.FRP;
using Logix.Domain.BCM.FRP;

namespace Logix.Infrastructure.Mapping.BCM.FRP

{
    public class BcmFrpInternalContactListProfile : Profile //BcmFrpInternalDependency 
    {
        public BcmFrpInternalContactListProfile()
        {
            CreateMap<BcmFrpInternalContactListDto, BcmFrpInternalContactList>().ReverseMap();

            //Mapping CreateDto To Entity
            CreateMap<BcmFrpInternalContactListDto, BcmFrpInternalContactListEditDto>().ReverseMap();

            //Mapping EditDto To Entity
            CreateMap<BcmFrpInternalContactListEditDto, BcmFrpInternalContactList>().ReverseMap();
        }
    }
}

