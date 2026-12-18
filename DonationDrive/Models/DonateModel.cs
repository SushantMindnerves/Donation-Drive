using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace DonationDrive.Models
{
    public class DonateModel
    {
        public long DonateId { get; set; }
        public string EmpName { get; set; }
        public string EmpCode { get; set; }
        public string EmpDomain { get; set; }
        public string EmpEmail { get; set; }
        public string TotalDonatedAmount { get; set; }
        public string FinancialYear { get; set; }
        public string TargetAmount { get; set; }
        public string CollectedAmount { get; set; }
        public long SurveyId { get; set; }
        public string SurveyName { get; set; }
        public string SurveyDescription { get; set; }
        public string DonateAmount { get; set; }
        public string DeclarationType { get; set; }
        public bool RequestorType { get; set; }
        public string BeHalfOf { get; set; }
        public string NameOfBdayCause { get; set; }
        public string BirthdayMonth { get; set; }
        public string CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public string OneTime { get; set; }
        public string Regular { get; set; }
        public string DonationType { get; set; }
        public string NameOfAddaption { get; set; }

        public List<BirthdayCause> lstBdayCause { get; set; }
        public List<AddaptionCause> lstAddaptionCause { get; set; }

    }

    public class BirthdayCause
    {
        public string SrNo { get; set; }
        public string Cause { get; set; }
        public string BdayDonateAmount { get; set; }
        public string NoOfSet { get; set; }

    }
    public class AddaptionCause
    {
        public string SrNo { get; set; }
        public string Cause { get; set; }
        public string BdayDonateAmount { get; set; }
        public string NoOfSet { get; set; }

    }
}