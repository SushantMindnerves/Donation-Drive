using System;
using DonationDrive.Models;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data.SqlClient;
using System.Data;

namespace DonationDrive.DAL
{
    public class EightyGDAL
    {

        DBConnection conn = null;
        ErrorLog _log = new ErrorLog();
        public EightyGDAL()
        {
            conn = new DBConnection();
        }


        public static List<FinancialYearModel> GetFinancialYearsFrom2017()
        {
            var listFinanceYear = new List<FinancialYearModel>();

            // Determine the current financial year's start year
            var today = DateTime.Now;
            int currentFyStartYear = (today.Month >= 4) ? today.Year : today.Year - 1;

            // Generate from 2017–2018 up to current FY (inclusive)
            for (int startYear = 2017; startYear <= currentFyStartYear; startYear++)
            {
                listFinanceYear.Add(new FinancialYearModel
                {
                    FinancialYear = $"{startYear}-{startYear + 1}"
                });
            }

            return listFinanceYear;
        }


        public List<EightyGErrorLogModel> Get_EightyGErrorLogList()
        {
            List<EightyGErrorLogModel> lst80GErrorLog = new List<EightyGErrorLogModel>();
           
            var dt = conn.ExecuteReader("DD_USP_Get_80G_ErrorLog");
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    EightyGErrorLogModel objErrorLog = new EightyGErrorLogModel();
                    objErrorLog.FileName = dr["FileName"].ToString();
                    objErrorLog.Subject = dr["Subject"].ToString();
                    objErrorLog.EmpCode = dr["CreatedBy"].ToString();
                    objErrorLog.CreatedOn = Convert.ToDateTime(dr["CreatedOn"]);
                    
                    lst80GErrorLog.Add(objErrorLog);
                }
            }
            return lst80GErrorLog;
        }
        public long Insert80GFile(string fileName, string UploadedFolderPath, string CreatedBy, string CurrentFinancialYear, string UUID)
        {
            long res = 0;
            try
            {
                List<SqlParameter> lstParamIns80G = new List<SqlParameter>()
                 {
                    new SqlParameter { ParameterName="@FileName", SqlDbType=SqlDbType.NVarChar, Value=fileName },
                    new SqlParameter { ParameterName="@FilePath", SqlDbType=SqlDbType.NVarChar, Value=UploadedFolderPath },
                    new SqlParameter { ParameterName="@EmpCode", SqlDbType=SqlDbType.NVarChar, Value=CreatedBy },
                    new SqlParameter { ParameterName="@FinancialYear", SqlDbType=SqlDbType.NVarChar, Value=CurrentFinancialYear },
                    //new SqlParameter { ParameterName="@UUID", SqlDbType=SqlDbType.NVarChar, Value=UUID },
                };
                res = conn.ExecuteScalar("DD_80G_Usp_InsUpd_Certificates", lstParamIns80G);


            }
            catch (Exception ex)
            {

                _log.CreatedBy = CreatedBy;
                _log.FileName = fileName;
                _log.FuntName = "Insert80GFile";
                _log.Message = ex.Message;
                _log.StackTrace = (ex.StackTrace.Length > 500 ? ex.StackTrace.Substring(0, 500) : ex.StackTrace);
                AddErrorLog(_log);
            }
            return res;
        }
        public long AddErrorLog(ErrorLog _log)
        {
            long res = 0;
            try
            {
                List<SqlParameter> lstParamIns80GErrorLog = new List<SqlParameter>()
                 {
                    new SqlParameter { ParameterName="@FunctionName", SqlDbType=SqlDbType.NVarChar, Value= _log.FuntName },
                    new SqlParameter { ParameterName="@FileName", SqlDbType=SqlDbType.NVarChar, Value=_log.FileName },
                    new SqlParameter { ParameterName="@Subject", SqlDbType=SqlDbType.NVarChar, Value=_log.Message },
                    new SqlParameter { ParameterName="@StackTrace", SqlDbType=SqlDbType.NVarChar, Value=_log.StackTrace },
                    new SqlParameter { ParameterName="@CreatedBy", SqlDbType=SqlDbType.NVarChar, Value=_log.CreatedBy },
                };
                res = conn.ExecuteScalar("DD_80G_Usp_InsUpd_ErrorLog", lstParamIns80GErrorLog);

            }
            catch (Exception ex)
            {

                throw;
            }

            
            return res;
        }

        //Get EmpDetails
        public string Get_EmployeeEmail( string CreatedBy)
        {
            string EmailId = string.Empty;
            List<SqlParameter> lstParamEmpDetails = new List<SqlParameter>()
            {
                    new SqlParameter { ParameterName = "@EmpCode", SqlDbType = SqlDbType.NVarChar, Value = CreatedBy },
            };
            DataTable dt = conn.ExecuteReader("DD_USP_Get_80G_EmpEmail", lstParamEmpDetails);

            if(dt.Rows.Count>0)
            {
                EmailId= dt.Rows[0][0].ToString();
            }
            else
            {
                EmailId = "";
            }
            return EmailId;
        }

        public long ResolvedErrorLog(string EmpCode ,string DomainID)
        {
            long res = 0;
            try
            {
                List<SqlParameter> lstParamIns80GErrorLog = new List<SqlParameter>()
                 {
                    
                    new SqlParameter { ParameterName="@EmpCode", SqlDbType=SqlDbType.NVarChar, Value=EmpCode },
                    new SqlParameter { ParameterName="@ResolvedBy", SqlDbType=SqlDbType.NVarChar, Value=DomainID },
                };
                res = conn.ExecuteScalar("DD_80G_Usp_Resolved_ErrorLog", lstParamIns80GErrorLog);
                res = 1;
            }
            catch (Exception ex)
            {

                res = 0;
            }


            return res;
        }
    }
}