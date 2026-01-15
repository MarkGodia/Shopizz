using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Shopizz.Domain.Models
{
    public class Order
    {
        [Required]
        public Guid UserId { get; set; }
        [Required]
        public User User { get; set; }
        [Required]
        public ICollection<Order> Items{ get; set; } = new List<Order>();

        [Required]
        public int totalOrders { get; set; }
        [Required]
        public int items { get; set; }
        [Required]
        public string orderDescription { get; set; }
        public Order(int TotalOrders, int Items, string OrderDescription)
        {
            TotalOrders = totalOrders;
            Items = items;
            OrderDescription = orderDescription;

        }
        public Order() 
        { 
        }
        public static Order AddNewOrders(int TotalOrders, int Items, string OrderDescription)
        { 
            return new Order(TotalOrders, Items, OrderDescription);
        }
    }
}
