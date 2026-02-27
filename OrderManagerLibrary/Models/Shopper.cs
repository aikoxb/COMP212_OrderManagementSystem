using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrderManagerLibrary.Models
{
    //Represents a shopper/customer
    public class Shopper
    {
        
        public int IdShopper { get; set; } // PK
        public string Email { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Address { get; set; }
        public string City { get; set; }
        public string StateProvince { get; set; }
        public string Country { get; set; }
        public string ZipCode { get; set; }

        public List<Basket> Baskets { get; set; } //Navigation to baskets (one shopper can have many baskets)
    }
}
