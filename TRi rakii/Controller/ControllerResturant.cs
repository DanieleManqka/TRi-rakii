using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TRi_rakii.Model;

namespace TRi_rakii.Controller
{
    public class ControllerResturant
    {
        private Reservation reservation {  get; set; }
       
        public ControllerResturant()
        {
            reservation = new Reservation();
        }
        public string AddClients(string name, string lastName, string number, int guests,string date, string bonusinfo)
        {
            int sum = 0;
            var n = reservation.reservations.Where(x => x.Date == date);
            foreach(var item in n)
            {
                sum += item.Guests;
            }
            if (sum + guests <= 70)
            {
                Client client1 = new Client(name, lastName, number, guests, date, bonusinfo);
                reservation.reservations.Add(client1);
                return $"Резервацията за {client1} е успешно добавена!";
            }
            else
            {
                return "няма достатъчно място";
            }
        }
        public string Remove(string num)
        {
            var n = reservation.reservations.FirstOrDefault(x=>x.Number==num);
            if(n != null)
            {
                reservation.reservations.Remove(n);
                return "Резервацията беше изтрита успешно";
            }
            else
            {
                return "Няма резервация с този номер";
            }
        }
        public string ChangeDate(string num, string date)
        {
            var n = reservation.reservations.FirstOrDefault(x => x.Number == num);
            if (n != null)
            {
               n.Date=date;
                return "Датата на тази резервация беше променена";
            }
            else
            {
                return "Няма резервация с този номер";
            }
        }
        public string ChangePeople(string num,int newguests)
        {
            var n = reservation.reservations.FirstOrDefault(x => x.Number == num);
            if (n != null)
            {
                n.Guests = newguests;
                return "Броят на гостите на тази резервация беше променена";
            }
            else
            {
                return "Няма резервация с този номер";
            }
        }
        public string ChangeBonusInfo(string num, string Bonus)
        {
            var n = reservation.reservations.FirstOrDefault(x => x.Number == num);
            if (n != null)
            {
                n.Bonusinfo = Bonus;
                return "Бонус информацията на тази резервация беше променена";
            }
            else
            {
                return "Няма резервация с този номер";
            }
        }

    }
}
