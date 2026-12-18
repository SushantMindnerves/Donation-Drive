using DonationDrive.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace DonationDrive.DAL
{
	public class SurveyMSTDAL
	{
		DBConnection conn = null;

		public SurveyMSTDAL()
		{
			conn = new DBConnection();
		}

		public List<SurveyModel> Get_SurveyMasterList(long SurveyId = 0)
		{ 
			List<SurveyModel> lstSurveyMst = new List<SurveyModel>();
            List<SqlParameter> param = new List<SqlParameter>()
            {
                    new SqlParameter() {ParameterName = "@SurveyId", SqlDbType =SqlDbType.BigInt, Value= SurveyId }
            };
            var dt = conn.ExecuteReader("DD_USP_GET_SurveyMaster", param);
			if (dt.Rows.Count > 0)
			{
				foreach (DataRow dr in dt.Rows)   
				{
					SurveyModel objJob = new SurveyModel();
					objJob.SurveyId =Convert.ToInt32((dr["SurveyId"]));
					objJob.SurveyName = dr["SurveyName"].ToString();
					objJob.SurveyDescription = dr["SurveyDescription"].ToString();
					objJob.TargetAmount =Convert.ToDecimal( dr["TargetAmount"]); 
					objJob.DonationType = Convert.ToBoolean(dr["DonationType"]);				
					objJob.CreatedOn = Convert.ToDateTime(dr["CreatedOn"]);
					objJob.CreatedBy = dr["CreatedBy"].ToString();
                    //objJob.IsActive = dr["IsActive"].ToString();
                    objJob.IsActive = Convert.ToBoolean(dr["IsActive"]);
                    if (objJob.IsActive == false)
                    {
                       //objJob.Deactive = true;
                    }
				
					lstSurveyMst.Add(objJob);
				}
			}
			return lstSurveyMst;
		}
		public long CreateUpdateSurveyMaster(SurveyModel _Survey)
		{
			long res = 0;
			SqlConnection con = conn.GetConnection();
			con.Open();
			SqlTransaction sqlTrans = con.BeginTransaction();
			try
			{
				List<SqlParameter> lstparam = new List<SqlParameter>()
				{       new SqlParameter { ParameterName="@SurveyId", SqlDbType=SqlDbType.BigInt, Value=_Survey.SurveyId },
						new SqlParameter { ParameterName="@SurveyName", SqlDbType=SqlDbType.NVarChar, Value=_Survey.SurveyName },
						new SqlParameter { ParameterName="@SurveyDescription", SqlDbType=SqlDbType.NVarChar, Value=_Survey.SurveyDescription},
						new SqlParameter { ParameterName="@TargetAmount", SqlDbType=SqlDbType.NVarChar, Value=_Survey.TargetAmount },
						new SqlParameter { ParameterName="@IsActive", SqlDbType=SqlDbType.Bit, Value=_Survey.IsActive },
			            new SqlParameter { ParameterName="@DonationType", SqlDbType=SqlDbType.Bit, Value=_Survey.DonationType },
						new SqlParameter { ParameterName="@CreatedBy", SqlDbType=SqlDbType.NVarChar, Value=_Survey.CreatedBy }

				};
				
			         res = conn.ExecuteScalar(con, sqlTrans, "DD_USP_InsUpd_SurveyMaster", lstparam);
				sqlTrans.Commit();
			}
			catch (Exception ex)
			{
				sqlTrans.Rollback();
				throw ex;
			}
			finally
			{
				con.Close();
			}
			return res;
		}

  
	}

}
		