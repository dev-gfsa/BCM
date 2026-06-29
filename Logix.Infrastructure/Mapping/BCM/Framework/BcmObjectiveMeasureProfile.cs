using AutoMapper;
using Logix.Application.DTOs.BCM.Framework;
using Logix.Domain.BCM.Framework;

namespace Logix.Infrastructure.Mapping.BCM.Framework
{
    public class BcmObjectiveMeasureProfile : Profile //ObjectiveMeasure 
    {
        public BcmObjectiveMeasureProfile()
        {
            CreateMap<BcmObjectiveMeasureDto, BcmObjectiveMeasure>().ReverseMap();

            //Mapping CreateDto To Entity
            CreateMap<BcmObjectiveMeasureAddDto, BcmObjectiveMeasure>().ReverseMap();

            //Mapping EditDto To Entity
            CreateMap<BcmObjectiveMeasureEditDto, BcmObjectiveMeasure>().ReverseMap();
        }
    }
}
