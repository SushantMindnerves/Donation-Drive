using DonationDrive.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace DonationDrive.DAL
{
    public class UserDal
    {
        DBConnection objDb = null;
        public UserDal()
        {
            objDb = new DBConnection();
        }

        public UserInfo GetLoggedUserInfo(string DomainId)
        {
            UserInfo usr = new UserInfo();
            List<SqlParameter> lstparam = new List<SqlParameter>() {
                new SqlParameter { ParameterName="@DomainId", SqlDbType=SqlDbType.NVarChar, Value=DomainId }
            };
            var dt = objDb.ExecuteReader("DD_USP_Get_UserMaster", lstparam);
            if (dt.Rows.Count > 0)
            {
                DataRow dr = dt.Rows[0];
                usr.DomainID = dr["DomainId"].ToString();
                usr.Name = dr["EmpName"].ToString();
                usr.EmailId = dr["EmailId"].ToString();
                usr.EmpCode = dr["EmpCode"].ToString();
                usr.RoleId = Convert.ToInt32(dr["RoleId"]);
            }
            return usr;
        }
    }
}