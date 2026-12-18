using DonationDrive.Models;
using iText.Kernel.Pdf;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace DonationDrive.DAL
{
    public class TenBEDal
    {
        DBConnection conn = null;
        ErrorLog10BE _log = new ErrorLog10BE();
        public TenBEDal()
        {
            conn = new DBConnection();
        }

        public List<ErrorLog10BE> Get_TenBEErrorLogList()
        {
            List<ErrorLog10BE> lst10BEErrorLog = new List<ErrorLog10BE>();

            var dt = conn.ExecuteReader("DD_USP_Get_10BE_ErrorLog");
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    ErrorLog10BE objErrorLog = new ErrorLog10BE();
                    objErrorLog.FileName = dr["FileName"].ToString();
                    objErrorLog.Pan_Number = dr["PAN_Number"].ToString();
                    objErrorLog.ErrorMessage = dr["ErrorMessage"].ToString();
                    objErrorLog.CreatedOn = Convert.ToDateTime(dr["CreatedOn"]);
                    objErrorLog.FinancialYear = dr["FinancialYear"].ToString();

                    lst10BEErrorLog.Add(objErrorLog);
                }
            }
            return lst10BEErrorLog;
        }

        public UserInfo Get_10BE_Certificates_Partners(string Pan_Number)
        {
            UserInfo userInfo = new UserInfo();
            using (SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["DBConn"].ToString()))
            {
                using (SqlCommand command = new SqlCommand("DD_Get_10BE_Certificates_Partners", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    // Add parameters
                    command.Parameters.Add("@PAN_Number", SqlDbType.VarChar).Value = Pan_Number;

                    // Open the connection
                    connection.Open();

                    DataTable dataTable = new DataTable();

                    // Fill the DataTable with the result set from the stored procedure
                    using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                    {
                        adapter.Fill(dataTable);
                    }

                    if (dataTable.Rows.Count > 0)
                    {
                        // Retrieve the first row from the DataTable
                        DataRow row = dataTable.Rows[0];

                        userInfo.EmailId = row["EmailID"].ToString();
                        userInfo.DomainID = row["FullName"].ToString();
                        userInfo.Name = row["FullName"].ToString();
                    }
                }
            }
            return userInfo;
        }

        public bool DD_Get_10BE_Documents_PAN_Year(string Pan_Number, string FinancialYear)
        {
            using (SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["DBConn"].ToString()))
            {
                using (SqlCommand command = new SqlCommand("DD_Get_10BE_Documents_PAN_Year", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    // Add parameters
                    command.Parameters.Add("@PAN_Number", SqlDbType.VarChar).Value = Pan_Number;
                    command.Parameters.Add("@Financialyear", SqlDbType.VarChar).Value = FinancialYear;

                    // Open the connection
                    connection.Open();

                    DataTable dataTable = new DataTable();

                    // Fill the DataTable with the result set from the stored procedure
                    using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                    {
                        adapter.Fill(dataTable);
                    }

                    if (dataTable.Rows.Count > 0)
                    {
                        // Retrieve the first row from the DataTable
                        //DataRow row = dataTable.Rows[0];

                        //// Access the values from the DataRow
                        //int id = Convert.ToInt32(row["ID"]);
                        //string fileName = row["FileName"].ToString();
                        //string filePath = row["FilePath"].ToString();
                        //// Add more columns as needed

                        //// Do something with the retrieved data
                        //Console.WriteLine($"ID: {id}, FileName: {fileName}, FilePath: {filePath}");
                        return true;
                    }
                    else
                    {
                        // No rows returned, handle accordingly
                        Console.WriteLine("No data found.");
                        return false;
                    }
                }
            }
            return false;
        }

        public long UpdateMailStatus_10BE_Documents(string fileName, string Pan_Number, string FinancialYear)
        {
            long res = 0;
            try
            {
                List<SqlParameter> lstParamIns10BE = new List<SqlParameter>()
                 {
                    new SqlParameter { ParameterName="@PAN_Number", SqlDbType=SqlDbType.NVarChar, Value=Pan_Number },
                    new SqlParameter { ParameterName="@Financialyear", SqlDbType=SqlDbType.NVarChar, Value=FinancialYear },
                };
                res = conn.ExecuteScalar("DD_UpdateMailStatus_10BE_Documents", lstParamIns10BE);

            }
            catch (Exception ex)
            {
                ErrorLog10BE errorLog10BE = new ErrorLog10BE();
                errorLog10BE.FileName = fileName;
                errorLog10BE.Pan_Number = Pan_Number;
                errorLog10BE.FinancialYear = FinancialYear;
                errorLog10BE.ErrorMessage = "Issue is updating mail sent status";
                AddErrorLog(errorLog10BE);
            }


            return res;
        }

        public long AddErrorLog(ErrorLog10BE _log)
        {
            long res = 0;
            try
            {
                List<SqlParameter> lstParamIns10BEErrorLog = new List<SqlParameter>()
                 {
                    new SqlParameter { ParameterName="@FileName", SqlDbType=SqlDbType.NVarChar, Value= _log.FileName },
                    new SqlParameter { ParameterName="@PAN_Number", SqlDbType=SqlDbType.NVarChar, Value=_log.Pan_Number },
                    new SqlParameter { ParameterName="@ErrorMessage", SqlDbType=SqlDbType.NVarChar, Value=_log.ErrorMessage },
                    new SqlParameter { ParameterName="@FinancialYear", SqlDbType=SqlDbType.NVarChar, Value=_log.FinancialYear },
                    new SqlParameter { ParameterName="@StackTrace", SqlDbType=SqlDbType.NVarChar, Value=_log.StackTrace },
                };
                res = conn.ExecuteScalar("DD_10BE_USP_InsUpd_ErrorLog", lstParamIns10BEErrorLog);

            }
            catch (Exception ex)
            {

                throw;
            }


            return res;
        }

        public long Insert10BEDocument(string fileName, string UploadedFolderPath, string DomainID, string Pan_Number, string CurrentFinancialYear, string CreatedBy)
        {
            long res = 0;
            try
            {
                List<SqlParameter> lstParamIns10BE = new List<SqlParameter>()
                 {
                    new SqlParameter { ParameterName="@FileName", SqlDbType=SqlDbType.NVarChar, Value=fileName },
                    new SqlParameter { ParameterName="@FilePath", SqlDbType=SqlDbType.NVarChar, Value=UploadedFolderPath },
                    new SqlParameter { ParameterName="@DomainID", SqlDbType=SqlDbType.NVarChar, Value=DomainID },
                    new SqlParameter { ParameterName="@Financialyear", SqlDbType=SqlDbType.NVarChar, Value=CurrentFinancialYear },
                    new SqlParameter { ParameterName="@PAN_Number", SqlDbType=SqlDbType.NVarChar, Value=Pan_Number },
                    new SqlParameter { ParameterName="@CreatedBy", SqlDbType=SqlDbType.NVarChar, Value=CreatedBy }
                };
                res = conn.ExecuteScalar("DD_Insert_10BE_Documents", lstParamIns10BE);


            }
            catch (Exception ex)
            {

                _log.CreatedBy = DomainID;
                _log.FileName = fileName;
                _log.ErrorMessage = ex.Message;
                AddErrorLog(_log);
            }
            return res;
        }

    }
}