using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrderManagerLibrary.Models
{
    //Represents a shopping basket created by a shopper
    public class Basket
    {
        public int IdBasket { get; set; } //PK
        public int IdShopper { get; set; } //FK to Shopper
        public byte Quantity { get; set; }
        public decimal SubTotal { get; set; }
        public DateTime OrderDate { get; set; }

        public Shopper Shopper { get; set; } //Navigation to related shopper (this basket belongs to one shopper)
        public List<BasketItem> BasketItems { get; set; } //Navigation to the related basket items (this basket can have many items)


        //To display the basket in the ComboBox as "email basketID"
        [NotMapped] //Marked so EF Core doesn't treat this as a column in the database
        public string BasketDisplay
        {
            get
            {
                // If Shopper exists, return email and basket ID together
                if (Shopper != null)
                {
                    return Shopper.Email + " " + IdBasket;
                }
                else
                {
                    // If Shopper is not loaded yet, return only the basket ID
                    return IdBasket.ToString();
                }
            }
        }
    }
}
