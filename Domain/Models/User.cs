using Shopizz.Domain.Shared;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Shopizz.Domain.Models
{
    public class User : BaseEntity
    {
        [Required]
        public string firstName { get; set; }
        [Required]
        public string lastName { get; set; }
        [Required]
        public string email { get; set; }
        [Required]
        public string password { get; set; }
        [Required]
        public int phoneNumber { get; set; }
        [Required]
        public string city { get; set; }
        [Required]
        public string location { get; set; }
        public ICollection<Order> Orders { get; set; } = new List<Order>();

        public User(string FirstName, string LastName, string Email, string Password, int PhoneNumber, string City, string Location) 
        { 
            FirstName = firstName;
            LastName = lastName;
            Email = email;
            Password = password;
            PhoneNumber = phoneNumber;
            City = city;
            Location = location;
        }
        public User() 
        { 

        }
        public static User AddNewUser(string FirstName, string LastName, string Email, string Password, int PhoneNumber, string City, string Location) 
        {
            return new User(FirstName, LastName, Email, Password, PhoneNumber, City, Location);
        }


       

    }
}
