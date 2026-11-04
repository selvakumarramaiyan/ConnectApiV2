using AutoMapper;
using Connect.Application.DTOs.Requests;
using Connect.Application.DTOs.Responses;
using Connect.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Connect.Application.Mappings
{
    public class ProcessProfile : Profile
    {
        public ProcessProfile()
        {
            CreateMap<ProcessMaster, ProcessResponseDto>();

            // MemberList.Source: only request fields are mapped; audit columns are set in the service.
            CreateMap<ProcessRequestDto, ProcessMaster>(MemberList.Source)
                .ForMember(d => d.Id, o => o.Ignore())
                .ForMember(d => d.ProcessName, o => o.MapFrom(s => s.ProcessName.Trim()));
        }
    }
}
