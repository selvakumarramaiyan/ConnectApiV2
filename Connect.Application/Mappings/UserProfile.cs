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
            CreateMap<AssignProcessRequestDto, UserProcessAssignment>()
            .ForMember(
                dest => dest.ProcessAssigned,
                opt => opt.MapFrom(src => string.Join(",", src.Processes)))
            .ForMember(
                dest => dest.UserID,
                opt => opt.MapFrom(src => src.UserId.ToString()))
            .ForMember(
                dest => dest.ClientID,
                opt => opt.MapFrom(src => src.ClientId))
            .ForMember(
                dest => dest.ClientName,
                opt => opt.MapFrom(src => src.ClientName))
            .ForMember(dest => dest.ID, opt => opt.Ignore())
            .ForMember(dest => dest.EmpID, opt => opt.Ignore())
            .ForMember(dest => dest.Active, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedDate, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedBy, opt => opt.Ignore())
            .ForMember(dest => dest.UpdatedDate, opt => opt.Ignore())
            .ForMember(dest => dest.UpdatedBy, opt => opt.Ignore());
        


        CreateMap<CreateUserRequestDto, USERS_MASTERS>()
           .ForMember(dest => dest.User_ID,
               opt => opt.Ignore())
           .ForMember(dest => dest.Username,
               opt => opt.MapFrom(src => src.Username.Trim()))
           .ForMember(dest => dest.Password,
               opt => opt.Ignore())
           .ForMember(dest => dest.First_Name,
               opt => opt.MapFrom(src => src.FirstName.Trim()))
           .ForMember(dest => dest.Last_Name,
               opt => opt.MapFrom(src => src.LastName.Trim()))
           .ForMember(dest => dest.Title,
               opt => opt.MapFrom(src => src.Designation))
           .ForMember(dest => dest.CountryCode,
               opt => opt.MapFrom(src => src.CountryCode.Trim()))
           .ForMember(dest => dest.Reporting_manager,
               opt => opt.MapFrom(src =>
                   src.ReportingManagerId > 0
                       ? src.ReportingManagerId.ToString()
                       : null))
           .ForMember(dest => dest.Is_Manager,
               opt => opt.MapFrom(src =>
                   src.IsManager ? "Yes" : "No"))
           .ForMember(dest => dest.Role_Id,
               opt => opt.MapFrom(src => src.RoleId))
           .ForMember(dest => dest.Active,
               opt => opt.MapFrom(src => src.IsActive))
           .ForMember(dest => dest.Createdby,
               opt => opt.Ignore())
           .ForMember(dest => dest.Createddate,
               opt => opt.Ignore())
           .ForMember(dest => dest.UpdatedBy,
               opt => opt.Ignore())
           .ForMember(dest => dest.Updateddate,
               opt => opt.Ignore())
           .ForMember(dest => dest.Notification_Email,
               opt => opt.Ignore())
           .ForMember(dest => dest.Photo,
               opt => opt.Ignore())
           .ForMember(dest => dest.PA,
               opt => opt.MapFrom(src =>
                   src.PracticeAreaId > 0
                       ? src.PracticeAreaId.ToString()
                       : null))
           .ForMember(dest => dest.DOJ,
               opt => opt.MapFrom(src => src.DateOfJoining))
           .ForMember(dest => dest.SuperManager,
               opt => opt.MapFrom(src =>
                   src.SuperManagerId > 0
                       ? (int?)src.SuperManagerId
                       : null))
           .ForMember(dest => dest.IsMIS,
               opt => opt.MapFrom(src => src.IsMis))
           .ForMember(dest => dest.IsSPLI,
               opt => opt.MapFrom(src => src.IsSpli))
           .ForMember(dest => dest.Login_Status,
               opt => opt.Ignore())
           .ForMember(dest => dest.IsMFA,
               opt => opt.MapFrom(src => src.IsMFA))
           .ForMember(dest => dest.TextNotify,
               opt => opt.MapFrom(src => src.TextNotify))
           .ForMember(dest => dest.EmailNotify,
               opt => opt.MapFrom(src => src.EmailNotify))
           .ForMember(dest => dest.PwdModifiedOn,
               opt => opt.Ignore())
           .ForMember(dest => dest.PerUnit,
               opt => opt.Ignore());

            CreateMap<UpdateUserRequestDto, USERS_MASTERS>()
                .ForMember(dest => dest.User_ID,
                    opt => opt.Ignore())
                .ForMember(dest => dest.Username,
                    opt => opt.Ignore())
                .ForMember(dest => dest.Password,
                    opt => opt.Ignore())
                .ForMember(dest => dest.First_Name,
                    opt => opt.MapFrom(src => src.FirstName.Trim()))
                .ForMember(dest => dest.Last_Name,
                    opt => opt.MapFrom(src => src.LastName.Trim()))
                .ForMember(dest => dest.Title,
                    opt => opt.MapFrom(src => src.Designation))
                .ForMember(dest => dest.CountryCode,
                    opt => opt.MapFrom(src => src.CountryCode.Trim()))
                .ForMember(dest => dest.Reporting_manager,
                    opt => opt.MapFrom(src =>
                        src.ReportingManagerId > 0
                            ? src.ReportingManagerId.ToString()
                            : null))
                .ForMember(dest => dest.Is_Manager,
                    opt => opt.MapFrom(src =>
                        src.IsManager ? "Yes" : "No"))
                .ForMember(dest => dest.Role_Id,
                    opt => opt.MapFrom(src => src.RoleId))
                .ForMember(dest => dest.Active,
                    opt => opt.MapFrom(src => src.IsActive))
                .ForMember(dest => dest.Createdby,
                    opt => opt.Ignore())
                .ForMember(dest => dest.Createddate,
                    opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedBy,
                    opt => opt.Ignore())
                .ForMember(dest => dest.Updateddate,
                    opt => opt.Ignore())
                .ForMember(dest => dest.Notification_Email,
                    opt => opt.Ignore())
                .ForMember(dest => dest.Photo,
                    opt => opt.Ignore())
                .ForMember(dest => dest.PA,
                    opt => opt.MapFrom(src =>
                        src.PracticeAreaId > 0
                            ? src.PracticeAreaId.ToString()
                            : null))
                .ForMember(dest => dest.DOJ,
                    opt => opt.MapFrom(src => src.DateOfJoining))
                .ForMember(dest => dest.SuperManager,
                    opt => opt.MapFrom(src =>
                        src.SuperManagerId > 0
                            ? (int ?)src.SuperManagerId
                            : null))
                .ForMember(dest => dest.IsMIS,
                    opt => opt.MapFrom(src => src.IsMis))
                .ForMember(dest => dest.IsSPLI,
                    opt => opt.MapFrom(src => src.IsSpli))
                .ForMember(dest => dest.Login_Status,
                    opt => opt.Ignore())
                .ForMember(src => src.IsMFA,
                    opt => opt.Ignore())
                .ForMember(src => src.TextNotify,
                    opt => opt.Ignore())
                .ForMember(src => src.EmailNotify,
                    opt => opt.Ignore())
                .ForMember(dest => dest.PwdModifiedOn,
                    opt => opt.Ignore())
                .ForMember(dest => dest.PerUnit,
                    opt => opt.Ignore());

           
        }
    }
}
