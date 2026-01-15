using Shopizz.Domain.Shared;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Shopizz.Domain.Models
{
    public class Product : BaseEntity
    {
        [Required]
        public Guid SellerId { get; set; }
        [Required]
        public string productType { get; set; }
        [Required]
        public string productName { get; set; } 
        [Required]
        public string productDescription { get; set; }
        [Required]
        public string productCategory { get; set; }
        [Required]
        public int productCount { get; set; }
        public ICollection<Product> Products { get; set; } = new List<Product>();

        public Product(string ProductType, string ProductName, string ProductDescription, string ProductCategory, int ProductCount)
        {
            ProductType = productType;
            ProductName = productName;
            ProductDescription = productDescription;
            ProductCategory = productCategory;
            ProductCount = productCount;
        }
        public Product()
        { 

        }
        public static Product AddNewProducts(string ProductType, string ProductName, string ProductDescription, string ProductCartegory, int ProductCount)
        { 
            return new Product (ProductType, ProductName, ProductDescription, ProductCartegory, ProductCount );
        }
    }
}
