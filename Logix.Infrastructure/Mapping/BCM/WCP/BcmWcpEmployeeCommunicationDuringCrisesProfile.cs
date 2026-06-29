using AutoMapper;
using Logix.Application.DTOs.BCM.WCP;
using Logix.Domain.BCM.WCP;

namespace Logix.Infrastructure.Mapping.BCM.WCP

{
    public class BcmWcpEmployeeCommunicationDuringCrisesProfile : Profile //BcmWcpEmployeeCommunicationDuringCrises 
    {
        public BcmWcpEmployeeCommunicationDuringCrisesProfile()
        {
            CreateMap<BcmWcpEmployeeCommunicationDuringCrisesDto, BcmWcpEmployeeCommunicationDuringCrises>().ReverseMap();

            //Mapping CreateDto To Entity
            CreateMap<BcmWcpEmployeeCommunicationDuringCrisesAddDto, BcmWcpEmployeeCommunicationDuringCrises>().ReverseMap();

            //Mapping EditDto To Entity
            CreateMap<BcmWcpEmployeeCommunicationDuringCrisesEditDto, BcmWcpEmployeeCommunicationDuringCrises>().ReverseMap();
        }
    }


}

