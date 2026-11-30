using AutoMapper;
using DTO;
using Entities;

namespace BLL
{
    public class ExchangeProfile : Profile
    {
        public ExchangeProfile()
        {
            CreateMap<Exchange, ExchangeDto>()
                .ForMember(d => d.From, opt => opt.MapFrom(s => s.StartDate))
                .ForMember(d => d.To, opt => opt.MapFrom(s => s.EndDate));

            CreateMap<ExchangeDto, Exchange>()
                .ForMember(d => d.StartDate, opt => opt.MapFrom(s => s.From))
                .ForMember(d => d.EndDate, opt => opt.MapFrom(s => s.To));
        }
    }
}