using AutoMapper;
using Logix.Application.DTOs.BCM.BCP;
using Logix.Domain.BCM.BCP;

namespace Logix.Infrastructure.Mapping.BCM.BCP
{
    public class BcmBcpScopeAppProfile : Profile //BcpCommunicationChannelType 
    {
        public BcmBcpScopeAppProfile()
        {
            CreateMap<BcmBcpScopeAppDto, BcmBcpScopeApp>().ReverseMap();

            //Mapping CreateDto To Entity
            CreateMap<BcmBcpScopeAppEditDto, BcmBcpScopeApp>().ReverseMap();

            //Mapping EditDto To Entity
            CreateMap<BcmBcpScopeAppEditDto, BcmBcpScopeAppDto>().ReverseMap();
        }
    }
}
