using AutoMapper;
using Connect.Application.DTOs.Requests;
using Connect.Application.DTOs.Responses;
using Connect.Domain.Entities;

namespace Connect.Application.Mappings
{
    public class ClientProfile : Profile
    {
        public ClientProfile()
        {
            CreateMap<ClientDemographicsRequestDto, Client>()
            .ForMember(dest => dest.ClientId, opt => opt.Ignore())
            .ForMember(dest => dest.ClientName,
                opt => opt.MapFrom(src => src.ClientName.Trim()))
            .ForMember(dest => dest.Industry,
                opt => opt.MapFrom(src => src.Industry == null ? null : src.Industry.Trim()))
            .ForMember(dest => dest.Address,
                opt => opt.MapFrom(src => src.Address.Trim()))
            .ForMember(dest => dest.City,
                opt => opt.MapFrom(src => src.City.Trim()))
            .ForMember(dest => dest.State,
                opt => opt.MapFrom(src => src.State.Trim()))
            .ForMember(dest => dest.Zip,
                opt => opt.MapFrom(src => src.Zip.Trim()))
            .ForMember(dest => dest.PhoneNo,
                opt => opt.MapFrom(src => src.PhoneNo == null ? null : src.PhoneNo.Trim()))
            .ForMember(dest => dest.Logos,
                opt => opt.MapFrom(src => src.Logos == null ? null : src.Logos.Trim()))
            .ForMember(dest => dest.StartDate,
                opt => opt.MapFrom(src => src.StartDate))
            .ForMember(dest => dest.TypeOfClient,
                opt => opt.MapFrom(src => src.TypeOfClient.Trim()))
            // Audit fields should not be overwritten by request mapping
            .ForMember(dest => dest.Createdby, opt => opt.Ignore())
            .ForMember(dest => dest.Createddate, opt => opt.Ignore())
            .ForMember(dest => dest.Updatedby, opt => opt.Ignore())
            .ForMember(dest => dest.Updateddate, opt => opt.Ignore());
        

            CreateMap<ClientContact, ClientContactResponseDto>();
            CreateMap<ClientContactRequestDto, ClientContact>();

            CreateMap<Client, ClientDemographicsResponseDto>();

            CreateMap<ClientCompiled, ClientProcessResponseDto>();

            // MemberList.Source: only request fields are mapped, so an update never wipes
            // SubProcess, ParentId, Std_Time, audit columns etc.
            CreateMap<ClientProcessRequestDto, ClientCompiled>(MemberList.Source)
                .ForMember(d => d.CompiledId, o => o.Ignore())
                .ForMember(d => d.Process, o => o.MapFrom(s => s.Process.Trim()));

            CreateMap<ClientCompiled, ClientSubProcessResponseDto>();

            CreateMap<ClientSubProcessRequestDto, ClientCompiled>(MemberList.Source)
                .ForMember(d => d.CompiledId, o => o.Ignore())
                .ForMember(d => d.SubProcess, o => o.MapFrom(s => s.SubProcess.Trim()));

            CreateMap<ActivityMaster, ClientActivityResponseDto>();

            CreateMap<ClientActivityRequestDto, ActivityMaster>(MemberList.Source)
                .ForMember(d => d.Aid, o => o.Ignore())
                .ForMember(d => d.ActivityName, o => o.MapFrom(s => s.ActivityName.Trim()))
                .ForMember(d => d.Frequency, o => o.MapFrom(s => TrimOrNull(s.Frequency)))
                .ForMember(d => d.Description, o => o.MapFrom(s => TrimOrNull(s.Description)))
                .ForMember(d => d.SlaTat, o => o.MapFrom(s => TrimOrNull(s.SlaTat)))
                .ForMember(d => d.StdTime, o => o.MapFrom(s => TrimOrNull(s.StdTime)))
                .ForMember(d => d.Fte, o => o.MapFrom(s => TrimOrNull(s.Fte)))
                .ForMember(d => d.ClientSpocOne, o => o.MapFrom(s => TrimOrNull(s.ClientSpocOne)))
                .ForMember(d => d.ClientSpocTwo, o => o.MapFrom(s => TrimOrNull(s.ClientSpocTwo)))
                .ForMember(d => d.ClientSpocThree, o => o.MapFrom(s => TrimOrNull(s.ClientSpocThree)));

            // helper, inside the profile class

            CreateMap<ClientSow, ClientSowResponseDto>();

            CreateMap<ClientSowRequestDto, ClientSow>(MemberList.Source)
                .ForMember(d => d.SowId, o => o.Ignore())
                .ForMember(d => d.Fte, o => o.MapFrom(s => TrimOrNull(s.Fte)))
                .ForMember(d => d.Hrly, o => o.MapFrom(s => TrimOrNull(s.Hrly)))
                .ForMember(d => d.FlatFee, o => o.MapFrom(s => TrimOrNull(s.FlatFee)));

            CreateMap<ClientMsa, ClientMsaResponseDto>();

            CreateMap<ClientMsaRequestDto, ClientMsa>(MemberList.Source)
                .ForMember(d => d.MsaId, o => o.Ignore());

            CreateMap<ClientOtherDoc, ClientOtherDocResponseDto>();

            CreateMap<ClientOtherDocRequestDto, ClientOtherDoc>(MemberList.Source)
                .ForMember(d => d.OdsId, o => o.Ignore());


            CreateMap<ClientSopRequestDto, ClientSop>()
                .ForMember(dest => dest.SopId, opt => opt.Ignore())
                .ForMember(dest => dest.ClientName, opt => opt.Ignore())
                .ForMember(dest => dest.SopName, opt => opt.Ignore())
                .ForMember(dest => dest.SopPath, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedDate, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedById, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedByName, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedDate, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedById, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedByName, opt => opt.Ignore());
            CreateMap<ClientSop, ClientSopResponseDto>();

            CreateMap<ClientContact, ClientContactDropdownResponseDto>()
                .ForMember(dest => dest.Value, opt => opt.MapFrom(src => src.Ccid))
                .ForMember(dest => dest.Label, opt => opt.MapFrom(src => src.ContactName));
        }

        private static string? TrimOrNull(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();


    }
}
