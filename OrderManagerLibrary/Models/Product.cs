using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrderManagerLibrary.Models
{
    //Represents a product that can be ordered
    public class Product
    {
        public short IdProduct { get; set; } //PK
        public string ProductName { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }

        public List<BasketItem> BasketItems { get; set; } //Navigation to basket items (one product is in many basket items)
    }
}
