using AutoMapper;
using Logix.Application.DTOs.BCM.FRP;
using Logix.Domain.BCM.FRP;

namespace Logix.Infrastructure.Mapping.BCM.FRP

{
    public class BcmFrpPreRequisiteChecklistProfile : Profile //BcmFrpPreRequisiteChecklist 
    {
        public BcmFrpPreRequisiteChecklistProfile()
        {
            CreateMap<BcmFrpPreRequisiteChecklistDto, BcmFrpPreRequisiteChecklist>().ReverseMap();

            //Mapping CreateDto To Entity
            CreateMap<BcmFrpPreRequisiteChecklistDto, BcmFrpPreRequisiteChecklist>().ReverseMap();

            //Mapping EditDto To Entity
            CreateMap<BcmFrpPreRequisiteChecklistEditDto, BcmFrpPreRequisiteChecklist>().ReverseMap();
        }
    }
}

