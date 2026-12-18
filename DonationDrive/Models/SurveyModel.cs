using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace DonationDrive.Models
{
    public class SurveyModel
    {
        public long SurveyId { get; set; }
        public string SurveyName { get; set; }
        public string SurveyDescription { get; set; }
        public decimal TargetAmount { get; set; }
        public decimal CollectedAmount { get; set; }
	
		public bool  IsActive { get; set; }
		public string CreatedBy { get; set; }
		public DateTime CreatedOn { get; set; }
		public string DocName { get; set; }
		public bool DonationType { get; set; }
		public string DeclarationType { get; set; }
    }


	public class DeclarationTypeModel
	{
		public string DeclarationType { get; set; }
	}
}