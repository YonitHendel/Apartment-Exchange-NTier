using AutoMapper;
using DTO;
using Entities;

namespace BLL
{
    public class UserProfile : Profile
    {
        public UserProfile()
        {
            CreateMap<User, UserDto>()
                .ForMember(d => d.Name, opt => opt.MapFrom(s => s.FullName))
                .ForMember(d => d.PhoneNumber, opt => opt.MapFrom(s =>
                    s.Phone == "" ? null : s.Phone));

            CreateMap<UserDto, User>()
                .ForMember(d => d.FullName, opt => opt.MapFrom(s => s.Name))
                .ForMember(d => d.Phone, opt => opt.MapFrom(s =>
                    s.PhoneNumber ?? string.Empty));
        }
    }
}