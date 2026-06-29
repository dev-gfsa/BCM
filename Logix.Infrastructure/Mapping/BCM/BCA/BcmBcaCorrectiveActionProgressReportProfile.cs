using AutoMapper;
using Logix.Application.DTOs.BCA;
using Logix.Domain.BCA;

namespace Logix.Infrastructure.Mapping.IMP
{
    public class BcmBcaCorrectiveActionProgressReportProfile : Profile
    {
        public BcmBcaCorrectiveActionProgressReportProfile()
        {
            CreateMap<BcmBcaCorrectiveActionProgressReportDto, BcmBcaCorrectiveActionProgressReport>().ReverseMap();
            CreateMap<BcmBcaCorrectiveActionProgressReportEditDto, BcmBcaCorrectiveActionProgressReport>().ReverseMap();
            CreateMap<BcmBcaCorrectiveActionProgressReportEditDto, BcmBcaCorrectiveActionProgressReportDto>().ReverseMap();
        }
    }
}
