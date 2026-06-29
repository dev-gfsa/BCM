using AutoMapper;
using Logix.Application.DTOs.BCM.BCP;
using Logix.Domain.BCM.BCP;

namespace Logix.Infrastructure.Mapping.BCM.BCP
{
    public class BcmBcpRoleProfile : Profile //BcpRole 
    {
        public BcmBcpRoleProfile()
        {
            CreateMap<BcmBcpRoleDto, BcmBcpRole>().ReverseMap();

            //Mapping CreateDto To Entity
            CreateMap<BcmBcpRoleAddDto, BcmBcpRole>().ReverseMap();

            //Mapping EditDto To Entity
            CreateMap<BcmBcpRoleEditDto, BcmBcpRole>().ReverseMap();
        }
    }
}
