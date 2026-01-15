using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Shopizz.Domain.Models
{
    public class ChartMessage
    {
        [Required]
        public string senderId { get; set; }
        [Required]
        public string senderName { get; set; }
        [Required]
        public int senderPhoneNumber { get; set; }
        [Required]
        public string senderEmail { get; set; }
        [Required]
        public string receiverId { get; set; }
        [Required]
        public string receiverName { get; set; }
        [Required]
        public int receiverPhoneNumber { get; set; }
        [Required]
        public string receiverEmail { get; set; }
        [Required]
        public string messageStatus{ get; set; }
        [Required]
        public DateTime messageSent { get; set; }
        [Required]
        public DateTime messageReceived { get; set; }

        public ChartMessage
            ( string SenderId,
            string SenderName, 
            int SenderPhoneNumber, 
            string SenderEmail, 
            string ReceiverId, 
            string ReceiverName, 
            int ReceiverPhoneNumber, 
            string RecieverEmail, 
            string MessageStatus, 
            DateTime MessageSent, 
            DateTime MessageRecieved) 
        { 
            SenderId = senderId;
            SenderName = senderName;
            SenderPhoneNumber = senderPhoneNumber;
            SenderEmail = senderEmail;
            ReceiverId = receiverId;
            ReceiverName = receiverName;
            ReceiverPhoneNumber = receiverPhoneNumber;
            RecieverEmail = receiverEmail;
            MessageStatus = messageStatus;
            MessageSent = messageSent;
            MessageRecieved = messageReceived;       
        }
        public ChartMessage() 
        { 

        }
        public static ChartMessage AddNewChartMessages(string SenderId,
            string SenderName,
            int SenderPhoneNumber,
            string SenderEmail,
            string ReceiverId,
            string ReceiverName,
            int ReceiverPhoneNumber,
            string RecieverEmail,
            string MessageStatus,
            DateTime MessageSent,
            DateTime MessageRecieved) 
        {
            return new ChartMessage(SenderId, SenderName, SenderPhoneNumber, SenderEmail, ReceiverId, ReceiverName, ReceiverPhoneNumber, RecieverEmail, MessageStatus, MessageSent, MessageRecieved);                    
        }
    }
}
