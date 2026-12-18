using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace DonationDrive.Models
{
    public class ErrorLog10BE
    {
        public string FileName { get; set; } = null;
        public string Pan_Number { get; set; } = null;
        public string ErrorMessage { get; set; } = null;
        public string FinancialYear { get; set; } = null;
        public string StackTrace { get; set; } = null;
        public string CreatedBy { get; set; } = null;
        public DateTime CreatedOn { get; set; }
        public string ResolvedBy { get; set; } = null;
        public DateTime ResolvedOn { get; set; }
    }
}