using AutoMapper;
using DAL;
using DTO;
using Entities;
using Microsoft.Extensions.Logging.Abstractions;

namespace BLL
{
    public class ApartmentBL
    {
        private ApartmentDAL _dal = new();

        private IMapper _mapper = new MapperConfiguration(cfg =>
        {
            cfg.AddProfile<ApartmentProfile>();
        }, NullLoggerFactory.Instance).CreateMapper();

        public List<ApartmentDto> GetAll()
        {
            return _mapper.Map<List<ApartmentDto>>(_dal.GetAll());
        }

        public ApartmentDto? GetById(int id)
        {
            var apartment = _dal.GetById(id);

            return apartment is null
                ? null
                : _mapper.Map<ApartmentDto>(apartment);
        }

        public ApartmentDto? Add(ApartmentDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.City))
                return null;

            var apartment = _mapper.Map<Apartment>(dto);
            apartment.Id = 0;
            _dal.Add(apartment);

            return _mapper.Map<ApartmentDto>(apartment);
        }

        public bool Update(ApartmentDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.City))
                return false;

            return _dal.Update(_mapper.Map<Apartment>(dto));
        }

        public bool Delete(int id)
        {
            return _dal.Delete(id);
        }
    }
}