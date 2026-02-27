using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrderManagerLibrary.Models
{
    //Represents one item inside a specific basket
    public class BasketItem
    {
        public int IdBasketItem { get; set; } //PK
        public short IdProduct { get; set; } //FK to Product
        public byte Quantity { get; set; }
        public int IdBasket { get; set; } //FK to Basket

        public Product Product { get; set; } //Navigation to the related product (one item is for one product)
        public Basket Basket { get; set; } //Navigation to the related basket (one item belongs to one basket)
    }
}
