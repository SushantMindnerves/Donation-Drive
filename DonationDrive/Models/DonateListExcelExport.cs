using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace DonationDrive.Models
{
    public class DonateListExcelExport
    {
        public string SurveyName { get; set; }
        public DateTime DonationDate { get; set; }
        public string DonationAmount { get; set; }
        public string DeclarationType { get; set; }
        
    }
}