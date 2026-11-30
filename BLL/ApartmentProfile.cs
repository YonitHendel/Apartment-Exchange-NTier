using AutoMapper;
using DTO;
using Entities;

namespace BLL
{
    public class ApartmentProfile : Profile
    {
        public ApartmentProfile()
        {
            CreateMap<Apartment, ApartmentDto>()
                .ForMember(d => d.Rooms, opt => opt.MapFrom(s => s.NumberOfRooms))
                .ForMember(d => d.OwnerId, opt => opt.MapFrom(s => s.UserId))
                .ForMember(d => d.Details, opt => opt.MapFrom(s =>
                    s.Description == "" ? null : s.Description));

            CreateMap<ApartmentDto, Apartment>()
                .ForMember(d => d.NumberOfRooms, opt => opt.MapFrom(s => s.Rooms))
                .ForMember(d => d.UserId, opt => opt.MapFrom(s => s.OwnerId))
                .ForMember(d => d.Description, opt => opt.MapFrom(s =>
                    s.Details ?? string.Empty));
        }
    }
}