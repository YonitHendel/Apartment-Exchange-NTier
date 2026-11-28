using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities
{
    public class ExchangeRequest
    {
        public int Id { get; set; }
        public int? RequesterId { get; set; }
        public int ApartmentId { get; set; }
        public string Status { get; set; } = "Pending";
        public DateTime RequestDate { get; set; }

        [ForeignKey("RequesterId")]
        public virtual User? Requester { get; set; }

        public virtual Apartment? Apartment { get; set; }
    }
}
