using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Shopizz.Domain.Models
{
    public class Cart
    {
       
        [Required]
        public string description { get; set; }
        [Required]
        public string item { get; set; }
        [Required]
        public int quantity { get; set; }
        [Required]
        public int price { get; set; }

        public Cart(string Description, string Item, int Quantity, int Price) 
        { 
            Description = description;
            Item = item;
            Quantity = quantity;
            Price = price;
        }
        public Cart() 
        {

        }
        public static Cart AddNewCart(string Description, string Item, int Quantity, int Price) 
        { 
            return new Cart(Description, Item, Quantity, Price);
        }
    }
}
