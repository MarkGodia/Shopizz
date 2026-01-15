using Shopizz.Domain.Shared;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Shopizz.Domain.Models
{
    public class Payment : BaseEntity
    {
        [Required]
        public string paymentMethod { get; set; }
        [Required]
        public int paymentNumber { get; set; }
        [Required]
        public decimal totalAmount { get; set; }
        [Required]
        public int accountNumber { get; set; }
       public Payment(string PaymentMethod, int PaymentNumber, decimal TotalAmount, int AccountNumber) 
        {
            PaymentMethod = paymentMethod;
            PaymentNumber = paymentNumber;
            TotalAmount = totalAmount;
            AccountNumber = accountNumber;

        }
        public Payment()
        {

        }
        public static Payment AddNewPayments(string PaymentMethod, int PaymentNumber, decimal TotalAmount, int AccountNumber) 
        {
            return new Payment (PaymentMethod, PaymentNumber, TotalAmount, AccountNumber); 
        }
    }
}
