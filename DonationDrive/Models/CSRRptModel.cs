using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace DonationDrive.Models
{
    public class CSRRptModel
    {
        public long DonateId { get; set; }
        public string SurveyName { get; set; }
        public string EmpName { get; set; }
        public string EmpCode { get; set; }
        public string EmpDomain { get; set; }
        public string EmpEmail { get; set; }
        public string DonateAmount { get; set; }
        public DateTime CreatedOn { get; set; }
        public string TargetAmount { get; set; }
        public string CollectedAmount { get; set; }
        public string SurveyDescription { get; set; }
        public string DeclarationType { get; set; }
        public string NameOfBdayCause { get; set; }
        public string NameOfAddaption { get; set; }
        public string BirthdayMonth { get; set; }

        public decimal SrNo1 { get; set; }
        public decimal SrNo2 { get; set; }
        public decimal SrNo3 { get; set; }
        public decimal SrNo4 { get; set; }
        public decimal SrNo5 { get; set; }
        public decimal SrNo6 { get; set; }

        public int NoOfSet { get; set; }  // Added NoOfSet

        // public List<BirthdayCause> lstBdayCause { get; set; }

    }
}