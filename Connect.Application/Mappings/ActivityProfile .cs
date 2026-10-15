using AutoMapper;
using Connect.Application.DTOs.Requests;
using Connect.Domain.Entities;

namespace Connect.Application.Mappings
{
    public class ActivityProfile : Profile
    {
        public ActivityProfile()
        {
            CreateMap<ActivitySaveRequestDto, ActivityMaster>()
                .ForMember(dest => dest.AId, opt => opt.Ignore())
                .ForMember(dest => dest.Eff_Date, opt => opt.MapFrom(src => src.EffDate))
                .ForMember(dest => dest.SLA_TAT, opt => opt.MapFrom(src => src.SLATAT))
                .ForMember(dest => dest.SLA_Accuracy, opt => opt.MapFrom(src => src.SLAAccuracy))
                .ForMember(dest => dest.Std_Time, opt => opt.MapFrom(src => src.StdTime))
                .ForMember(dest => dest.Audit_Billing, opt => opt.MapFrom(src => src.AuditBilling))
                .ForMember(dest => dest.ClientSPOC_One, opt => opt.MapFrom(src => src.ClientSPOCOne))
                .ForMember(dest => dest.ClientSPOC_Two, opt => opt.MapFrom(src => src.ClientSPOCTwo))
                .ForMember(dest => dest.ClientSPOC_Three, opt => opt.MapFrom(src => src.ClientSPOCThree));
        }
    }
}
