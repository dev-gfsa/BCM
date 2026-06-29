using AutoMapper;
using Logix.Application.DTOs.BCM.CM;
using Logix.Domain.BCM.CM;

namespace Logix.Infrastructure.Mapping.BCM.CM
{
    public class BcmCmChangeExecutionRecordProfile : Profile
    {
        public BcmCmChangeExecutionRecordProfile()
        {
            CreateMap<BcmCmChangeExecutionRecordDto, BcmCmChangeExecutionRecord>().ReverseMap();
            CreateMap<BcmCmChangeExecutionRecordAddDto, BcmCmChangeExecutionRecord>().ReverseMap();
            CreateMap<BcmCmChangeExecutionRecordEditDto, BcmCmChangeExecutionRecord>().ReverseMap();
        }
    }
}
