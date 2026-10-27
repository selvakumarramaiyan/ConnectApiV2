using AutoMapper;
using Connect.Application.DTOs.Requests;
using Connect.Application.DTOs.Responses;
using Connect.Domain.Entities;

namespace Connect.Application.Mappings
{
    public class UserProfile:Profile
    {
        public UserProfile()
        {
            CreateMap<USERS_MASTERS, UserResponseDto>();
            CreateMap<UserSaveRequestDto, USERS_MASTERS>()
                .ForMember(dest => dest.User_ID,
                    opt => opt.Ignore())
                .ForMember(dest => dest.Password,
                    opt => opt.Ignore());
        }
    }
}
