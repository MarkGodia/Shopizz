using Shopizz.Domain.Shared;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Shopizz.Domain.Models
{
    public class Seller : BaseEntity
    {
        [Required]
        public Guid SellerId { get; set; }
        [Required]
        public string firstName { get; set; }
        [Required]
        public string lastName { get; set; }
        [Required]
        public string email { get; set; }

        [Required]
        public int phoneNumber{ get; set; }
        [Required]
        public string location { get; set; }
        public ICollection<Product> Products { get; set; } = new List<Product>();

        public Seller(string FirstName, string LastName, string Email, int PhoneNumber, string Location)
        { 
            FirstName = firstName;
            LastName = lastName;
            Email = email;
            PhoneNumber = phoneNumber;
            Location = location;   
        }
        public Seller()
        { 

        }
        public static Seller AddNewSeller(string FirstName, string LastName, string Email, int PhoneNumber, string Location)
        {
          return new Seller(FirstName, LastName, Email, PhoneNumber, Location);
        }
          
    }
}
