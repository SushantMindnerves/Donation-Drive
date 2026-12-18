using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace DonationDrive.Models
{
    public class ErrorLog
    {
        public long? ErrorId { get; set; }
        public string FuntName { get; set; }
        public string FileName { get; set; }
        public string Message { get; set; }
        public string StackTrace { get; set; }
        public string CreatedBy { get; set; }
    }
}