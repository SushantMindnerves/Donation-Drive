using DonationDrive.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Newtonsoft.Json;
using System.Security.Principal;

namespace DonationDrive.DAL
{
    public class DonateDAL
    {
        DBConnection conn = null;
        public DonateDAL()
        {
            conn = new DBConnection();
        }
        public List<SurveyModel> GetSurveyList()
        {
            List<SurveyModel> lstSurvey = new List<SurveyModel>();
            var dt = conn.ExecuteReader("DD_Usp_Get_SurveyList");
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    SurveyModel objSurvey = new SurveyModel();
                    objSurvey.SurveyId = Convert.ToInt32(dr["SurveyId"]);
                    objSurvey.SurveyName = Convert.ToString(dr["SurveyName"]);
                    lstSurvey.Add(objSurvey);
                }
                
            }
            return lstSurvey;
        }
        public List<FinancialYearModel> GetFinancialYear()
        {
            List<FinancialYearModel> lstyear = new List<FinancialYearModel>();
            var dt = conn.ExecuteReader("DD_USP_Get_FinancialYear");
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    FinancialYearModel objfinancial = new FinancialYearModel();
                    objfinancial.Id = Convert.ToInt32(dr["Id"]);
                    objfinancial.FinancialYear = Convert.ToString(dr["FYear"]);
                    lstyear.Add(objfinancial);
                }

            }
            return lstyear;
        }
        public string GetDonatedAmtEmployee(string EmpDomainId )
        {
            List<SurveyModel> objSurveyAmt = new List<SurveyModel>();
            try
            {
                string EmpTotalDonatedAmt = string.Empty;
                List<SqlParameter> param = new List<SqlParameter>()
                {
                    new SqlParameter() {ParameterName = "@EmpDomainId", SqlDbType =SqlDbType.NVarChar, Value= EmpDomainId }
                };
                EmpTotalDonatedAmt = conn.ExecuteScalar("DD_Usp_Get_TotalDonatedAmtEmpWise", param).ToString();
                
                return EmpTotalDonatedAmt;
            }
            catch (Exception ex)
            {
                return "0";
            }

        }

		public DataTable GetDonationinfobyID(long donateId)
		{
			DataTable dt = new DataTable();
			dt.Clear();
			List<SqlParameter> param = new List<SqlParameter>()
				{
					new SqlParameter() {ParameterName = "@donateId", SqlDbType =SqlDbType.BigInt, Value= donateId }
				};
			dt = conn.ExecuteReader("usp_getDonationinfoByDonationid", param);
			return dt;
		}

		public JsonResult GetSurveyWiseAmt(long SurrveyId = 0)
        {
            List<SurveyModel> objSurveyAmt = new List<SurveyModel>();
            try
            {
                SurveyModel ObjSurveyAmt = new SurveyModel();
                List<SqlParameter> param = new List<SqlParameter>()
                {
                    new SqlParameter() {ParameterName = "@SurveyId", SqlDbType =SqlDbType.BigInt, Value= SurrveyId }
                };
                var dt = conn.ExecuteReader("DD_Usp_Get_SurveyWiseAmt", param);
                if (dt.Rows.Count > 0)
                {
                    DataRow dr = dt.Rows[0];
					ObjSurveyAmt.TargetAmount = Convert.ToDecimal(dr["TargetAmount"]);
                    ObjSurveyAmt.CollectedAmount = Convert.ToDecimal(dr["CollectedAmount"]);
                    ObjSurveyAmt.SurveyDescription = Convert.ToString(dr["SurveyDescription"]);

					//ObjSurveyAmt.DeclarationType = (Convert.ToString (dr["DonationType"]==null? ""): true?"Regular":null).ToString();

					if (Convert.ToBoolean(dr["DonationType"]) ==false)
					{
						ObjSurveyAmt.DeclarationType = "";
					}
					else
					{
						ObjSurveyAmt.DeclarationType = "Regular";
					}
				}
                return new JsonResult { Data = ObjSurveyAmt, JsonRequestBehavior = JsonRequestBehavior.AllowGet };
            }
            catch (Exception ex)
            {
                return new JsonResult { Data = null, JsonRequestBehavior = JsonRequestBehavior.AllowGet };
            }
            
        }
        public long Get_DonateCountSurveyAndEmpWise(long SurrveyId, string CreatedBy,string FinancialYear)
        {
            long Count = 0;
            try
            {
                List<SqlParameter> param = new List<SqlParameter>()
                {
                    new SqlParameter() {ParameterName = "@SurveyId", SqlDbType =SqlDbType.BigInt, Value= SurrveyId },
                    new SqlParameter() {ParameterName = "@CreatedBy", SqlDbType =SqlDbType.BigInt, Value= CreatedBy },
					 new SqlParameter() {ParameterName = "@FinancialYear", SqlDbType =SqlDbType.NVarChar, Value= FinancialYear }

				};
                Count = conn.ExecuteScalar("DD_Usp_Get_DonateCountSurveyAndEmpWise", param);
                return Count;
            }
            catch (Exception ex)
            {

                return Count = 0;
            }
        }

		public List<DonateModel> Get_CreatedDonateList(long SurveyId = 0, string FinancialYear = null,string DomainID=null)
        {
            UserInfo usr = (UserInfo)HttpContext.Current.Session["__DonateUser"];

            
            List<DonateModel> lstJobs = new List<DonateModel>();
			List<SqlParameter> lstparam = new List<SqlParameter>()
			{
				new SqlParameter { ParameterName="@DomainId", SqlDbType=SqlDbType.NVarChar, Value=DomainID },
				new SqlParameter { ParameterName="@FinancialYear", SqlDbType=SqlDbType.NVarChar,Value= FinancialYear },
                 new SqlParameter { ParameterName="@SurveyId", SqlDbType=SqlDbType.BigInt,Value= SurveyId }

            };
            var dt = conn.ExecuteReader("DD_USP_Get_Donate_List_EmpWise", lstparam);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    DonateModel objJob = new DonateModel();
					objJob.DonateId =Convert.ToInt64(dr["DonateId"].ToString());
                    objJob.EmpName = dr["EmpName"].ToString();
                    objJob.SurveyName = dr["SurveyName"].ToString();
                    objJob.DonateAmount = dr["DonateAmount"].ToString();
                    objJob.CreatedOn =Convert.ToDateTime(dr["CreatedOn"]);
                    objJob.TargetAmount = dr["TargetAmount"].ToString();
                    objJob.CollectedAmount = dr["CollectedAmount"].ToString();
					objJob.DeclarationType = dr["DeclarationType"].ToString();
                    objJob.RequestorType = dr["RequestorType"].ToString() == "True" ? true : false;
                    objJob.BeHalfOf = dr["BehalfOf"].ToString();
                    objJob.CreatedBy = dr["CreatedBy"].ToString();
                    lstJobs.Add(objJob);
                }
            }
            return lstJobs;
        }

        public long CreateUpdateNewDonate(DonateModel _Donate)
        {
            long res = 0;
            string JsonBdayCauseList = string.Empty;
            string JsonAddaptionCauseList = string.Empty;

            try
            {
                List<SqlParameter> lstparam = new List<SqlParameter>()
                 {
                    new SqlParameter { ParameterName="@DonateId", SqlDbType=SqlDbType.BigInt, Value=_Donate.DonateId },
                    new SqlParameter { ParameterName="@EmpName", SqlDbType=SqlDbType.NVarChar, Value=_Donate.EmpName },
                    new SqlParameter { ParameterName="@EmpCode", SqlDbType=SqlDbType.NVarChar, Value=_Donate.EmpCode },
                    new SqlParameter { ParameterName="@EmpDomain", SqlDbType=SqlDbType.NVarChar, Value=_Donate.EmpDomain },
                    new SqlParameter { ParameterName="@EmpEmail", SqlDbType=SqlDbType.NVarChar, Value=_Donate.EmpEmail },
                    new SqlParameter { ParameterName="@TargetAmount", SqlDbType=SqlDbType.NVarChar, Value=_Donate.TargetAmount },
                    new SqlParameter { ParameterName="@CollectedAmount", SqlDbType=SqlDbType.NVarChar, Value=_Donate.CollectedAmount },
                    new SqlParameter { ParameterName="@SurveyId", SqlDbType=SqlDbType.BigInt, Value=_Donate.SurveyId },
                    new SqlParameter { ParameterName="@DonateAmount", SqlDbType=SqlDbType.NVarChar, Value=_Donate.DonateAmount },
                    new SqlParameter { ParameterName="@SurveyDescription", SqlDbType=SqlDbType.NVarChar, Value=_Donate.SurveyDescription },
                    new SqlParameter { ParameterName="@DeclarationType", SqlDbType=SqlDbType.NVarChar, Value=_Donate.DeclarationType },
                    new SqlParameter { ParameterName="@FinancialYear", SqlDbType=SqlDbType.NVarChar, Value=_Donate.FinancialYear },
                    new SqlParameter { ParameterName="@RequestorType", SqlDbType=SqlDbType.Bit, Value=_Donate.RequestorType },
                    new SqlParameter { ParameterName="@BehalfOf", SqlDbType=SqlDbType.NVarChar, Value=_Donate.BeHalfOf },
                    new SqlParameter { ParameterName="@NameOfBdayCause", SqlDbType=SqlDbType.NVarChar, Value=_Donate.NameOfBdayCause },
                    new SqlParameter { ParameterName="@NameOfAddaption", SqlDbType=SqlDbType.NVarChar, Value=_Donate.NameOfAddaption },
                    new SqlParameter { ParameterName="@BirthdayMonth", SqlDbType=SqlDbType.NVarChar, Value=_Donate.BirthdayMonth },
                    new SqlParameter { ParameterName="@CreatedBy", SqlDbType=SqlDbType.NVarChar, Value=_Donate.CreatedBy }
				    /*	new SqlParameter { ParameterName="@DonationType", SqlDbType=SqlDbType.NVarChar, Value=_Donate.DonationType }*/,
                  };
                res = conn.ExecuteScalar("DD_USP_InsUpd_Donate_Details", lstparam);

                if (_Donate.SurveyName == "Meaningful birthday celebrations by Suzlonians!")
                {
                    if (_Donate.lstBdayCause != null && _Donate.lstBdayCause.Count > 0)
                    {
                        JsonBdayCauseList = JsonConvert.SerializeObject(_Donate.lstBdayCause);
                    }

                    if (JsonBdayCauseList != "")
                    {
                        List<SqlParameter> remparam_BdayCause = new List<SqlParameter>()
                            {
                            new SqlParameter() {ParameterName = "@DonateId", SqlDbType =SqlDbType.BigInt, Value=res },
                            new SqlParameter() {ParameterName = "@SurveyId", SqlDbType =SqlDbType.BigInt, Value= _Donate.SurveyId },
                            new SqlParameter() {ParameterName = "@CreatedBy", SqlDbType =SqlDbType.NVarChar, Value= _Donate.CreatedBy },
                            new SqlParameter() {ParameterName = "@JsonBdayCauseList", SqlDbType =SqlDbType.NVarChar, Value= JsonBdayCauseList},
                                };
                        int icount = Convert.ToInt32(conn.ExecuteScalar("DD_USP_InsUpd_DonateBdayCause_Details", remparam_BdayCause));

                    }
                }

                else if (_Donate.SurveyName == "Su-Siksha: Adopt a Student, Shape of a Future")
                {
                    if (_Donate.lstAddaptionCause != null && _Donate.lstAddaptionCause.Count > 0)
                    {
                        JsonAddaptionCauseList = JsonConvert.SerializeObject(_Donate.lstAddaptionCause);
                    }

                    if (JsonAddaptionCauseList != "")
                    {
                        List<SqlParameter> remparam_BdayCause = new List<SqlParameter>()
                        { 
                            new SqlParameter() {ParameterName = "@DonateId", SqlDbType =SqlDbType.BigInt, Value=res },
                            new SqlParameter() {ParameterName = "@SurveyId", SqlDbType =SqlDbType.BigInt, Value= _Donate.SurveyId },
                            new SqlParameter() {ParameterName = "@CreatedBy", SqlDbType =SqlDbType.NVarChar, Value= _Donate.CreatedBy },
                            new SqlParameter() {ParameterName = "@JsonAddaptionCauseList", SqlDbType =SqlDbType.NVarChar, Value= JsonAddaptionCauseList},
                        };

                        int icount = Convert.ToInt32(conn.ExecuteScalar("DD_USP_InsUpd_AddaptionCause_Details", remparam_BdayCause));

                    }
                }
            }
            catch (Exception ex)
            {

                res = 0;
            }

            
            return res;
        }

        public DataTable GetMailTemplates(string Status)
        {
            List<SqlParameter> Input = new List<SqlParameter>() {
                    new SqlParameter() {ParameterName = "@Status", SqlDbType = SqlDbType.BigInt, Value= Status }
            };
            return conn.ExecuteReader("DD_IJP_USP_GET_MailTemplate", Input);
        }
        public long Get_DonateCountSurveyAEmpWise(long SurrveyId, string CreatedBy)
        {
            long Count = 0;
            try
            {
                List<SqlParameter> param = new List<SqlParameter>()
                {
                    new SqlParameter() {ParameterName = "@SurveyId", SqlDbType =SqlDbType.BigInt, Value= SurrveyId },
                    new SqlParameter() {ParameterName = "@CreatedBy", SqlDbType =SqlDbType.NVarChar, Value= CreatedBy },


                };
                Count = conn.ExecuteScalar("DD_Usp_Get_DonateCountSurveyEmpWise", param);
                return Count;
            }
            catch (Exception ex)
            {

                return Count = 0;
            }
        }
        public List<DonateListExcelExport> ExportToExcelDonateList(long SurveyId = 0, string FinancialYear = null)
        {
            UserInfo usr = (UserInfo)HttpContext.Current.Session["__DonateUser"];
            List<DonateListExcelExport> lstJobs = new List<DonateListExcelExport>();
            List<SqlParameter> lstparam = new List<SqlParameter>()
            {
                new SqlParameter { ParameterName="@DomainId", SqlDbType=SqlDbType.NVarChar, Value=usr.DomainID },
                new SqlParameter { ParameterName="@FinancialYear", SqlDbType=SqlDbType.NVarChar,Value= FinancialYear },
                new SqlParameter { ParameterName="@SurveyId", SqlDbType=SqlDbType.BigInt,Value= SurveyId }

            };
            var dt = conn.ExecuteReader("DD_USP_Get_Donate_List_EmpWise", lstparam);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    DonateListExcelExport objJob = new DonateListExcelExport();
                    objJob.SurveyName = dr["SurveyName"].ToString();
                    objJob.DonationDate = Convert.ToDateTime(dr["CreatedOn"]);
                    objJob.DonationAmount = dr["DonateAmount"].ToString();
                    objJob.DeclarationType = dr["DeclarationType"].ToString();
                   
                    
                    lstJobs.Add(objJob);
                }
            }
            return lstJobs;
        }

        public List<_80GModel> Get80GCertificates(string FinancialYear = null)
        {
            UserInfo usr = (UserInfo)HttpContext.Current.Session["__DonateUser"];
            List<_80GModel> lstFile = new List<_80GModel>();
            List<SqlParameter> lstparam = new List<SqlParameter>()
            {
                new SqlParameter { ParameterName="@EmpCode", SqlDbType=SqlDbType.NVarChar, Value=usr.EmpCode },
                new SqlParameter { ParameterName="@FinancialYear", SqlDbType=SqlDbType.NVarChar, Value=FinancialYear},

            };
            var dt = conn.ExecuteReader("DD_USP_Get_80G_CertificateList", lstparam);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    _80GModel objFile = new _80GModel();
                    objFile.Id =Convert.ToInt64( dr["Id"]);
                    objFile.FileName = dr["FileName"].ToString();
                    objFile.FilePath = dr["FilePath"].ToString();
                    //objFile.UUID = dr["UUID"].ToString();
                    lstFile.Add(objFile);
                }
            }
            return lstFile;
        }

        //Download multip file
        public List<_80GModel> ViewFiles(long DocId)
        {
            List<_80GModel> lst = new List<_80GModel>();
            List<SqlParameter> _input = new List<SqlParameter>()
            {
                new SqlParameter { ParameterName="@DocId", SqlDbType=SqlDbType.BigInt, Value=DocId },
            };
            DataTable dt = conn.ExecuteReader("[dbo].[DD_USP_Get_80G_SelectedCertificateDownload]", _input);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    _80GModel doc = new _80GModel();
                    doc.Id = Convert.ToInt64(dr["Id"]);
                    doc.FileName = dr["FileName"].ToString();
                    doc.FilePath = dr["FilePath"].ToString();
                   // doc.UUID = dr["UUID"].ToString();
                    lst.Add(doc);
                }
            }
            return lst;
        }

        public DataTable GetBirthayCausList()
        {
            DataTable dt = new DataTable();
            dt.Clear();
            dt = conn.ExecuteReader("DD_USP_Get_BirthdayCauseList");
            return dt;
        }
        
        public DataTable GetAddaptionCausList()
        {
            DataTable dt = new DataTable();
            dt.Clear();
            dt = conn.ExecuteReader("DD_USP_Get_AddaptionList");
            return dt;
        }

        //10BE
        public List<TenBEModel> Get10BECertificates(string FinancialYear = null)
        {
            UserInfo usr = (UserInfo)HttpContext.Current.Session["__DonateUser"];
            List<TenBEModel> lstFile = new List<TenBEModel>();
            List<SqlParameter> lstparam = new List<SqlParameter>()
            {
                new SqlParameter { ParameterName="@DomainID", SqlDbType=SqlDbType.NVarChar, Value=usr.DomainID },
                new SqlParameter { ParameterName="@FinancialYear", SqlDbType=SqlDbType.NVarChar, Value=FinancialYear},
            };
            var dt = conn.ExecuteReader("DD_USP_Get_10BE_CertificateList", lstparam);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    TenBEModel objFile = new TenBEModel();
                    objFile.Id = Convert.ToInt64(dr["ID"]);
                    objFile.FileName = dr["FileName"].ToString();
                    objFile.FilePath = dr["FilePath"].ToString();
                    lstFile.Add(objFile);
                }
            }
            return lstFile;
        }
        public List<TenBEModel> ViewFiles10BE(long DocId)
        {
            List<TenBEModel> lst = new List<TenBEModel>();
            List<SqlParameter> _input = new List<SqlParameter>()
            {
                new SqlParameter { ParameterName="@DocId", SqlDbType=SqlDbType.BigInt, Value=DocId },
            };
            DataTable dt = conn.ExecuteReader("DD_USP_Get_10BE_SelectedCertificateDownload", _input);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    TenBEModel doc = new TenBEModel();
                    doc.Id = Convert.ToInt64(dr["Id"]);
                    doc.FileName = dr["FileName"].ToString();
                    doc.FilePath = dr["FilePath"].ToString();
                    // doc.UUID = dr["UUID"].ToString();
                    lst.Add(doc);
                }
            }
            return lst;
        }
        
    }
}