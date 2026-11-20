using AutoMapper;
using Connect.Application.DTOs.Requests;
using Connect.Application.DTOs.Responses;
using Connect.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Connect.Application.Mappings
{
    public class RoleTypeProfile : Profile
    {
        public RoleTypeProfile()
        {
            CreateMap<RoleType, RoleTypeResponseDto>();

            CreateMap<RoleTypeRequestDto, RoleType>(MemberList.Source)
                .ForMember(d => d.RoleId, o => o.Ignore())
                .ForMember(d => d.RoleName, o => o.MapFrom(s => s.RoleName.Trim()));
        }
    }
}
