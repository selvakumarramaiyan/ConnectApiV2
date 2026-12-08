using AutoMapper;
using Connect.Application.DTOs.Requests;
using Connect.Application.DTOs.Responses;
using Connect.Domain.Entities;


namespace Connect.Application.Mappings
{
    public class ClientProcessManagerProfile : Profile
    {
        public ClientProcessManagerProfile()
        {
            CreateMap<ClientProcessManager, ClientProcessManagerResponseDto>()
                .ForMember(d => d.Active, o => o.MapFrom(s => s.Active == 1));

            // Audit fields and Active are set in the service, not from the request.
            CreateMap<ClientProcessManagerRequestDto, ClientProcessManager>(MemberList.Source)
                 .ForSourceMember(s => s.Id, o => o.DoNotValidate())
                 .ForMember(d => d.Id, o => o.Ignore())
                 .ForMember(d => d.Active, o => o.Ignore())
                 .ForMember(d => d.CreatedById, o => o.Ignore())
                 .ForMember(d => d.CreatedOn, o => o.Ignore())
                 .ForMember(d => d.ModifiedById, o => o.Ignore())
                 .ForMember(d => d.ModifiedOn, o => o.Ignore());
        }
    }
}
