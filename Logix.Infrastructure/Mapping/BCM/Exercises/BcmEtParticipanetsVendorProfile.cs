using AutoMapper;
using Logix.Application.DTOs.BCM.Exercises;
using Logix.Domain.BCM.Excersise;

namespace Logix.Infrastructure.Mapping.BCM.Excersise
{
    public partial class BcmEtParticipanetsVendorProfile : Profile

    {
        public BcmEtParticipanetsVendorProfile()
        {
            CreateMap<BcmEtParticipanetsVendorDto, BcmEtParticipanetsVendor>().ReverseMap();

            CreateMap<BcmEtParticipanetsVendorAddDto, BcmEtParticipanetsVendor>().ReverseMap();

            CreateMap<BcmEtParticipanetsVendorEditDto, BcmEtParticipanetsVendor>().ReverseMap();


        }


    }
}
