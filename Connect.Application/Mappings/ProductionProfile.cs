using AutoMapper;
using Connect.Application.DTOs.Requests;
using Connect.Application.DTOs.Responses;
using Connect.Domain.Entities;

namespace Connect.Application.Mappings
{
    public class ProductionProfile : Profile
    {
        public ProductionProfile()
        {
            CreateMap<Production, ProductionDetailsResponseDto>();
        }
    }
}
