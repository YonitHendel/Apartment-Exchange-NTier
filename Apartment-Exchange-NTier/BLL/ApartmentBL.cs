using DAL;
using Entities;

namespace BLL
{
    public class ApartmentBL
    {
        private readonly ApartmentDAL dal = new ApartmentDAL();

        public List<Apartment> GetAll()
        {
            return dal.GetAll();
        }

        public Apartment? GetById(int id)
        {
            return dal.GetById(id);
        }

        public void Add(Apartment apartment)
        {
            dal.Add(apartment);
        }

        public bool Update(Apartment apartment)
        {
            return dal.Update(apartment);
        }

        public bool Delete(int id)
        {
            return dal.Delete(id);
        }
    }
}
