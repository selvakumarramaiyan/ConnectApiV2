using AutoMapper;
using Connect.Application.DTOs.Requests;
using Connect.Application.DTOs.Responses;
using Connect.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Connect.Application.Mappings
{
    public class CAPALogProfile : Profile
    {
        public CAPALogProfile() {

            CreateMap<CAPALogRequestDto, CAPALog>()
                .ForMember(dest => dest.CAPAID, opt => opt.Ignore())
                .ForMember(dest => dest.Active, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedBy, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedByName, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedDate, opt => opt.Ignore())
                .ForMember(dest => dest.ModifiedBy, opt => opt.Ignore())
                .ForMember(dest => dest.ModifiedByName, opt => opt.Ignore())
                .ForMember(dest => dest.ModifiedDate, opt => opt.Ignore())
                .ForMember(dest => dest.DeletedBy, opt => opt.Ignore())
                .ForMember(dest => dest.DeletedByName, opt => opt.Ignore())
                .ForMember(dest => dest.DeletedDate, opt => opt.Ignore());


            CreateMap<CAPALog, CAPALogResponseDto>();

            CreateMap<CAPAErrorMasterRequestDto, CAPAErrorMaster>()
                .ForMember(dest => dest.ErrorId, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedDate, opt => opt.Ignore())
                .ForMember(dest => dest.ParentError, opt => opt.Ignore())
                .ForMember(dest => dest.ChildErrors, opt => opt.Ignore());

            CreateMap<CAPAErrorMaster, CAPAErrorMasterResponseDto>()
                .ForMember(dest => dest.ParentErrorName,
                    opt => opt.MapFrom(src =>
                        src.ParentError != null ? src.ParentError.ErrorName : null));

        }
    }
}
