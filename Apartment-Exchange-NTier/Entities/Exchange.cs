using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities
{
   public class Exchange
    {
        public int Id { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        public int? FirstApartmentId { get; set; }
        [ForeignKey("FirstApartmentId")]
        public virtual Apartment? FirstApartment { get; set; }

        public int? SecondApartmentId { get; set; }
        [ForeignKey("SecondApartmentId")]
        public virtual Apartment? SecondApartment { get; set; }
    }
}
