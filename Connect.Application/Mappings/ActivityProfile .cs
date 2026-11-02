using AutoMapper;
using Connect.Application.DTOs.Requests;
using Connect.Domain.Entities;

namespace Connect.Application.Mappings
{
    public class ActivityProfile : Profile
    {
        public ActivityProfile()
        {
            CreateMap<ClientActivityRequestDto, ActivityMaster>();
                
        }
    }
}
