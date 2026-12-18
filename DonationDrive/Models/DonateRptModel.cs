using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace DonationDrive.Models
{
    public class DonateRptModel
    {
        
        public string EmpCode { get; set; }
        public string EmpDomain { get; set; }
        public string EmpName { get; set; }
        public string EmpEmail { get; set; }
        public string DonateAmount { get; set; }
        public string SurveyName { get; set; }
        public string SurveyDate { get; set; }
        public string DeclarationType { get; set; }
        public string TargetAmount { get; set; }
        public string CollectedAmount { get; set; }
        //public string SurveyDescription { get; set; }
        
    }
}