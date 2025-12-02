using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TRi_rakii.Model
{
    public class Reservation
    {
        public List<Client> reservations {  get; set; }
        public Reservation()
        {
            reservations = new List<Client>();
        }
    }
}
