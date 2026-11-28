using Entities;

namespace DAL
{
    public class ApartmentDAL
    {
        public List<Apartment> GetAll()
        {
            using ApartmentDBContext ctx = new ApartmentDBContext();
            return ctx.Apartments.ToList();
        }

        public Apartment? GetById(int id)
        {
            using ApartmentDBContext ctx = new ApartmentDBContext();
            return ctx.Apartments.Find(id);
        }

        public void Add(Apartment apartment)
        {
            using ApartmentDBContext ctx = new ApartmentDBContext();
            ctx.Apartments.Add(apartment);
            ctx.SaveChanges();
        }

        public bool Update(Apartment apartment)
        {
            using ApartmentDBContext ctx = new ApartmentDBContext();
            Apartment? existing = ctx.Apartments.Find(apartment.Id);
            if (existing == null)
                return false;
            ctx.Entry(existing).CurrentValues.SetValues(apartment);
            ctx.SaveChanges();
            return true;
        }

        public bool Delete(int id)
        {
            using ApartmentDBContext ctx = new ApartmentDBContext();
            Apartment? apartment = ctx.Apartments.Find(id);
            if (apartment == null)
                return false;
            ctx.Apartments.Remove(apartment);
            ctx.SaveChanges();
            return true;
        }
    }
}
