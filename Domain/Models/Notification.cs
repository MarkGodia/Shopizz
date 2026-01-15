using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace Shopizz.Domain.Models
{
    public class Notification
    {
        [Required]
        public string messsage { get; set; }
        [Required]
        public string status { get; set; }
        [Required]
        public DateTime created { get; set; }
        [Required]
        public DateTime updated { get; set; }
        [Required]
        public DateTime lastUpdated { get; set; }
        [Required]
        public DateTime confirmed { get; set; }
        [Required]
        public DateTime lastConfirmed { get; set; }

        public Notification(string Message, string Status, DateTime Created, DateTime Updated, DateTime LastUpdated, DateTime Confirmed, DateTime LastConfirmed)
        { 
            Message = messsage;
            Status = status;
            Created = created;
            Updated = updated;
            LastUpdated = lastUpdated;
            Confirmed = confirmed;
            LastConfirmed = lastConfirmed;
            
        }
        public Notification() 
        { 

        }

        public static Notification AddNewNotification (string Message, string Status, DateTime Created, DateTime Updated, DateTime LastUpdated, DateTime Confirmed, DateTime LastConfirmed) 
        {
            return new Notification(Message, Status, Created, Updated, LastUpdated, Confirmed, LastConfirmed);
        }


    }
}
