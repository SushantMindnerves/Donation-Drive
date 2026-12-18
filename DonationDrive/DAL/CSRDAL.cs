using DonationDrive.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace DonationDrive.DAL
{
    public class CSRDAL
    {
        DBConnection conn = null;

        public CSRDAL()
        {
            conn = new DBConnection();
        }

        //Donate Report
        public List<DonateRptModel> Get_CreatedDonateSurveyWiseList(long? SurveyId,string DeclarationType)
        {
            List<DonateRptModel> lstJobs = new List<DonateRptModel>();
            List<SqlParameter> lstparam = new List<SqlParameter>() {
                new SqlParameter { ParameterName="@SurveyId", SqlDbType=SqlDbType.NVarChar, Value=SurveyId },
				 new SqlParameter { ParameterName="@DeclarationType", SqlDbType=SqlDbType.NVarChar, Value=DeclarationType }
			};
            var dt = conn.ExecuteReader("DD_USP_Get_Donate_List_SurveyWise", lstparam);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    DonateRptModel objJob = new DonateRptModel();
                    objJob.SurveyName = dr["SurveyName"].ToString();
					objJob.DeclarationType = dr["DeclarationType"].ToString();
					objJob.EmpName = dr["EmpName"].ToString();
                    objJob.EmpDomain = dr["EmpDomain"].ToString();
                    objJob.EmpCode = dr["EmpCode"].ToString();
                    objJob.EmpEmail = dr["EmpEmail"].ToString();
                    objJob.DonateAmount = dr["DonateAmount"].ToString();
                    objJob.SurveyDate = Convert.ToString(dr["SurveyDate"]);
                    objJob.TargetAmount = dr["TargetAmount"].ToString();
                   objJob.CollectedAmount = dr["CollectedAmount"].ToString();
                  //  objJob.SurveyDescription = dr["SurveyDescription"].ToString();
                    //objJob.Declaration = dr["Declaration"].ToString();
                    lstJobs.Add(objJob);
                }
            }
            return lstJobs;
        }

        //Summary Report
        public List<CSRSummaryRptModel> Get_SummaryReport()
        {
            List<CSRSummaryRptModel> lstDonateSummary = new List<CSRSummaryRptModel>();
            //List<SqlParameter> lstparam = new List<SqlParameter>() {
            //    new SqlParameter { ParameterName="@SurveyId", SqlDbType=SqlDbType.NVarChar, Value=SurveyId }
            //};
            var dt = conn.ExecuteReader("DD_USP_Get_Rpt_Summary");
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    CSRSummaryRptModel objJob = new CSRSummaryRptModel();
                    objJob.SurveyName = dr["SurveyName"].ToString();
                    objJob.SurveyDescription = dr["SurveyDescription"].ToString();
                    objJob.TargetAmount = dr["TargetAmount"].ToString();
                    objJob.CollectedAmount = dr["CollectedAmount"].ToString();
                    objJob.FinancialYear = dr["FinancialYear"].ToString();
                    lstDonateSummary.Add(objJob);
                }
            }
            return lstDonateSummary;
        }

        //Bday Report
        public List<CSRRptModel> Get_BdayCauseRpt(long? SurveyId, string DeclarationType, string BdayCause, string FromDate, string ToDate, string FinancialYear)
        {
            List<CSRRptModel> lstJobs = new List<CSRRptModel>();
            List<SqlParameter> lstparam = new List<SqlParameter>() {
                new SqlParameter { ParameterName="@SurveyId", SqlDbType=SqlDbType.NVarChar, Value=SurveyId },
                new SqlParameter { ParameterName="@DeclarationType", SqlDbType=SqlDbType.NVarChar, Value=DeclarationType },
                new SqlParameter { ParameterName="@BdayCause", SqlDbType=SqlDbType.NVarChar, Value=BdayCause },
                new SqlParameter { ParameterName="@FromDate", SqlDbType=SqlDbType.VarChar, Value=FromDate },
                new SqlParameter { ParameterName="@ToDate", SqlDbType=SqlDbType.VarChar, Value=ToDate },
                new SqlParameter { ParameterName="@FinancialYear", SqlDbType=SqlDbType.VarChar, Value=FinancialYear },
            };
            var dt = conn.ExecuteReader("DD_USP_Get_RPT_BdayCauseList", lstparam);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    CSRRptModel objJob = new CSRRptModel();
                    objJob.SurveyName = dr["SurveyName"].ToString();
                    objJob.DeclarationType = dr["DeclarationType"].ToString();
                    objJob.NameOfBdayCause = dr["NameOfBdayCause"].ToString();
                    objJob.BirthdayMonth = dr["BirthdayMonth"].ToString();
                    objJob.EmpName = dr["EmpName"].ToString();
                    objJob.EmpDomain = dr["EmpDomain"].ToString();
                    string EmpCodeDomain= dr["EmpCode"].ToString();
                    string[] EmpCodeSplit = EmpCodeDomain.Split('/');
                    objJob.EmpCode = EmpCodeSplit[0];
                    objJob.EmpEmail = dr["EmpEmail"].ToString();
                    objJob.DonateAmount = dr["DonateAmount"].ToString();
                    objJob.CreatedOn = Convert.ToDateTime(dr["CreatedOn"]);
                    objJob.TargetAmount = dr["TargetAmount"].ToString();
                    objJob.CollectedAmount = dr["CollectedAmount"].ToString();
                    objJob.SurveyDescription = dr["SurveyDescription"].ToString();
                    objJob.DonateId = Convert.ToInt64(dr["DonateId"]);


                    objJob.SrNo1 = Convert.ToDecimal(dr["1"]);
                    objJob.SrNo2 = Convert.ToDecimal(dr["2"]);
                    objJob.SrNo3 = Convert.ToDecimal(dr["3"]);
                    //objJob.SrNo4 = Convert.ToDecimal(dr["4"]);
                    //objJob.SrNo5 = Convert.ToDecimal(dr["5"]);
                    //objJob.SrNo6 = Convert.ToDecimal(dr["6"]);
                    //var BdayDt = Get_BdaySubList(objJob.DonateId, objJob);
                    lstJobs.Add(objJob);

                }
            }
            return lstJobs;
        }
           
        public List<CSRRptModel> Get_AdaptionCauseRpt(long? SurveyId, string DeclarationType, string BdayCause, string FromDate, string ToDate, string FinancialYear)
        {
            List<CSRRptModel> lstJobs = new List<CSRRptModel>();
            List<SqlParameter> lstparam = new List<SqlParameter>() {
                new SqlParameter { ParameterName="@SurveyId", SqlDbType=SqlDbType.NVarChar, Value=SurveyId },
                new SqlParameter { ParameterName="@DeclarationType", SqlDbType=SqlDbType.NVarChar, Value=DeclarationType },
                new SqlParameter { ParameterName="@BdayCause", SqlDbType=SqlDbType.NVarChar, Value=BdayCause },
                new SqlParameter { ParameterName="@FromDate", SqlDbType=SqlDbType.VarChar, Value=FromDate },
                new SqlParameter { ParameterName="@ToDate", SqlDbType=SqlDbType.VarChar, Value=ToDate },
                new SqlParameter { ParameterName="@FinancialYear", SqlDbType=SqlDbType.VarChar, Value=FinancialYear },
            };
            var dt = conn.ExecuteReader("[DD_USP_Get_RPT_AdaptionCauseList]", lstparam);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    CSRRptModel objJob = new CSRRptModel();
                    objJob.SurveyName = dr["SurveyName"].ToString();
                    objJob.DeclarationType = dr["DeclarationType"].ToString();
                    objJob.NameOfAddaption = dr["NameOfAddaption"].ToString();
                    objJob.BirthdayMonth = dr["BirthdayMonth"].ToString();
                    objJob.EmpName = dr["EmpName"].ToString();
                    objJob.EmpDomain = dr["EmpDomain"].ToString();
                    string EmpCodeDomain = dr["EmpCode"].ToString();
                    string[] EmpCodeSplit = EmpCodeDomain.Split('/');
                    objJob.EmpCode = EmpCodeSplit[0];
                    objJob.EmpEmail = dr["EmpEmail"].ToString();
                    objJob.DonateAmount = dr["DonateAmount"].ToString();
                    objJob.CreatedOn = Convert.ToDateTime(dr["CreatedOn"]);
                    objJob.TargetAmount = dr["TargetAmount"].ToString();
                    objJob.CollectedAmount = dr["CollectedAmount"].ToString();
                    objJob.SurveyDescription = dr["SurveyDescription"].ToString();
                    objJob.DonateId = Convert.ToInt64(dr["DonateId"]);

                    // Handle the dynamic columns (e.g., SrNo1, SrNo2, etc.)
                    objJob.SrNo1 = dr["1"] != DBNull.Value ? Convert.ToDecimal(dr["1"]) : 0;
                    objJob.SrNo2 = dr["2"] != DBNull.Value ? Convert.ToDecimal(dr["2"]) : 0;
                    objJob.SrNo3 = dr["3"] != DBNull.Value ? Convert.ToDecimal(dr["3"]) : 0;

                    // Handle newly added column NoOfSet
                    objJob.NoOfSet = dr["NoOfSet"] != DBNull.Value ? Convert.ToInt32(dr["NoOfSet"]) : 0;

                    //objJob.SrNo4 = Convert.ToDecimal(dr["4"]);
                    //objJob.SrNo5 = Convert.ToDecimal(dr["5"]);
                    //objJob.SrNo6 = Convert.ToDecimal(dr["6"]);
                    //var BdayDt = Get_BdaySubList(objJob.DonateId, objJob);
                    lstJobs.Add(objJob);

                }
            }
            return lstJobs;
        }


        //public List<BirthdayCause> Get_BdaySubList(long? DonateId, CSRRptModel objJob)
        //{
        //    List<BirthdayCause> lstBdayCause = new List<BirthdayCause>();
        //    List<SqlParameter> lstparamBdyCause = new List<SqlParameter>() {
        //        new SqlParameter { ParameterName="@DonateId", SqlDbType=SqlDbType.NVarChar, Value=DonateId },
        //    };
        //    var dt = conn.ExecuteReader("DD_USP_Get_Donate_BdayCauseEmpDetails", lstparamBdyCause);
        //    if (dt.Rows.Count > 0)
        //    {
        //        objJob.lstBdayCause = new List<BirthdayCause>();
        //        foreach (DataRow dr in dt.Rows)
        //        {

        //            BirthdayCause objBdayCause = new BirthdayCause();
        //            objBdayCause.SrNo = dr["SrNo"].ToString();
        //            objBdayCause.Cause = dr["Cause"].ToString();
        //            objBdayCause.BdayDonateAmount = dr["DonateAmount"].ToString();
        //            objBdayCause.NoOfSet = dr["NoOfSet"].ToString();
        //            //lstBdayCause.Add(objBdayCause);
        //            objJob.lstBdayCause.Add(objBdayCause);
        //        }
        //    }
        //    return lstBdayCause;
        //}
    }
}