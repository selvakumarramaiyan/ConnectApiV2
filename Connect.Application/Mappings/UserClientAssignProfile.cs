using AutoMapper;
using Connect.Application.DTOs.Requests;
using Connect.Application.DTOs.Responses;
using Connect.Domain.Entities;

namespace Connect.Application.Mappings
{
    public class UserClientAssignProfile : Profile
    {
        public UserClientAssignProfile()
        {
            // Request DTO to Entity
            CreateMap<UserClientsAssignRequestDto, UserClientAssign>()
                .ForMember(d => d.Cid, o => o.Ignore())
                .ForMember(d => d.Active, o => o.Ignore());

            // Entity to Response DTO
            CreateMap<UserClientAssign, UserClientAssignResponseDto>()
                .ForMember(d => d.Id, o => o.MapFrom(s => s.Cid))
                .ForMember(d => d.Active, o => o.MapFrom(s => s.Active == true))
                .ForMember(d => d.Clients, o => o.Ignore());
        }
    }
}
