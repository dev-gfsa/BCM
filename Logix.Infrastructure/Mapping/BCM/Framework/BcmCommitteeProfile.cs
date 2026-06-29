using AutoMapper;
using Logix.Application.DTOs.BCM.Framework;
using Logix.Domain.BCM.Framework;

namespace Logix.Infrastructure.Mapping.BCM.Framework
{
    public class BcmCommitteeProfile : Profile //Committee 
    {
        public BcmCommitteeProfile()
        {
            CreateMap<BcmCommitteeDto, BcmCommittee>().ReverseMap();

            //Mapping CreateDto To Entity
            CreateMap<BcmCommitteeAddDto, BcmCommittee>().ReverseMap();

            //Mapping EditDto To Entity
            CreateMap<BcmCommitteeEditDto, BcmCommittee>().ReverseMap();
        }
    }
}
