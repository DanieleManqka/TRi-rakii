using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TRi_rakii.Model
{
    public class Client
    {
        public string Name { get; set; }
        public string LastName { get; set; }
        public string Number { get; set; }
        
        public int Guests { get; set; }
        public string Date { get; set; }
        public string Bonusinfo {  get; set; }

        public Client(string name, string lastName, string number, int guest, string date, string bonusinfo)
        {
            Name = name;
            LastName = lastName;
            Number = number;
            Guests = guest;
            Date = date;
            Bonusinfo = bonusinfo;
        }
        public override string ToString()
        {
            return $"{Name} {LastName} {Number} {Guests} {Date} {Bonusinfo}";
        }
    }
}
