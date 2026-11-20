using AutoMapper;
using Connect.Application.DTOs.Requests;
using Connect.Application.DTOs.Responses;
using Connect.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Connect.Application.Mappings
{
    public class MiscellaneousMasterProfile : Profile
    {
        public MiscellaneousMasterProfile()
        {
            CreateMap<MiscellaneousMaster, MiscellaneousMasterResponseDto>();
            // MemberList.Source: only request fields are mapped; audit columns are set in the service.
            CreateMap<MiscellaneousMasterRequestDto, MiscellaneousMaster>(MemberList.Source)
                .ForMember(d => d.MiscellaneousId, o => o.Ignore())
                .ForMember(d => d.MasterType, o => o.MapFrom(s => s.MasterType.Trim()))
                .ForMember(d => d.MasterCode, o => o.MapFrom(s => s.MasterCode.Trim()))
                .ForMember(d => d.MasterName, o => o.MapFrom(s => s.MasterName.Trim()));
        }
    }
}
