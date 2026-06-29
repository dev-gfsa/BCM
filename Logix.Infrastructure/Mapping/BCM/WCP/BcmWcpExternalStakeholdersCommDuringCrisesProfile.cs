using AutoMapper;
using Logix.Application.DTOs.BCM.WCP;
using Logix.Domain.BCM.WCP;

namespace Logix.Infrastructure.Mapping.BCM.WCP

{
    public class BcmWcpExternalStakeholdersCommDuringCrisesProfile : Profile //BcmWcpExternalStakeholdersCommDuringCrises 
    {
        public BcmWcpExternalStakeholdersCommDuringCrisesProfile()
        {
            CreateMap<BcmWcpExternalStakeholdersCommDuringCrisesDto, BcmWcpExternalStakeholdersCommDuringCrises>().ReverseMap();

            //Mapping CreateDto To Entity
            CreateMap<BcmWcpExternalStakeholdersCommDuringCrisesAddDto, BcmWcpExternalStakeholdersCommDuringCrises>().ReverseMap();

            //Mapping EditDto To Entity
            CreateMap<BcmWcpExternalStakeholdersCommDuringCrisesEditDto, BcmWcpExternalStakeholdersCommDuringCrises>().ReverseMap();
        }
    }


}

