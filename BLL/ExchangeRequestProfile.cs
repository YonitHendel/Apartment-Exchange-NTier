using AutoMapper;
using DTO;
using Entities;

namespace BLL
{
    public class ExchangeRequestProfile : Profile
    {
        public ExchangeRequestProfile()
        {
            CreateMap<ExchangeRequest, ExchangeRequestDto>()
                .ForMember(d => d.Date, opt => opt.MapFrom(s => s.RequestDate));

            CreateMap<ExchangeRequestDto, ExchangeRequest>()
                .ForMember(d => d.RequestDate, opt => opt.MapFrom(s => s.Date));
        }
    }
}