using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Web;

namespace DonationDrive.DAL
{
    public class FileRepository
    {

        private string dbConnString;
        List<string> reData = new List<string>();

        public FileRepository()
        {
            this.dbConnString = ConfigurationManager.ConnectionStrings["DBConnFileRep"].ToString();
        }


        public string SaveFileToDB_By_Path_FileBase(HttpPostedFileBase file, string AppName)
        {
            Byte[] bytes;
            string ContentType = string.Empty;
            ContentType = file.ContentType;
            using (BinaryReader br = new BinaryReader(file.InputStream))
            {
                bytes = br.ReadBytes(file.ContentLength);
            }
            string filename = file.FileName;
            return saveBytesToData(bytes, filename, AppName, ContentType);
        }

        private string saveBytesToData(Byte[] bytes, string filename, string AppName, string ContentType)
        {
            string UUIDF = string.Empty;
            Guid myuuid = Guid.NewGuid();
            UUIDF = myuuid.ToString();

            List<SqlParameter> sqlp = new List<SqlParameter>();
            SqlParameter UUID = new SqlParameter();
            UUID.ParameterName = "UUID";
            UUID.Value = UUIDF;

            SqlParameter Data = new SqlParameter();
            Data.ParameterName = "DATA";
            Data.Value = bytes;

            SqlParameter FileName = new SqlParameter();
            FileName.ParameterName = "FileName";
            FileName.Value = filename;

            SqlParameter ApplicationName = new SqlParameter();
            ApplicationName.ParameterName = "ApplicationName";
            ApplicationName.Value = AppName;


            SqlParameter Content = new SqlParameter();
            Content.ParameterName = "ContentType";
            Content.Value = ContentType;


            sqlp.Add(UUID);
            sqlp.Add(Data);
            sqlp.Add(FileName);
            sqlp.Add(ApplicationName);
            sqlp.Add(Content);
            DataTable dt = CallStoreProcedure("SaveFileToDB", sqlp);
            foreach (DataRow dr in dt.Rows)
            {
                UUIDF = dr[0].ToString() + "_AG066_" + UUIDF;
            }

            return UUIDF;
        }
        public FileDetails getFileByUUID(string UUIDI, string AppName)
        {
            string[] s = UUIDI.Split(new string[] { "_AG066_" }, StringSplitOptions.None);
            FileDetails fileDetail = new FileDetails();
            List<SqlParameter> sqlp = new List<SqlParameter>();
            SqlParameter UUID = new SqlParameter();
            UUID.ParameterName = "UUID";
            UUID.Value = s[1];
            SqlParameter Data = new SqlParameter();
            Data.ParameterName = "Id";
            Data.Value = s[0];

            SqlParameter ApplicationName = new SqlParameter();
            ApplicationName.ParameterName = "ApplicationName";
            ApplicationName.Value = AppName;

            sqlp.Add(UUID);
            sqlp.Add(Data);

            sqlp.Add(ApplicationName);
            DataTable dt = CallStoreProcedure("GETFileFromDB", sqlp);
            foreach (DataRow dr in dt.Rows)
            {
                fileDetail.Data = (Byte[])dr[0];
                fileDetail.FileName = dr[1].ToString();
                fileDetail.ContentType = dr[2].ToString();
            }

            return fileDetail;
        }

        private DataTable CallStoreProcedure(string SP_Name, List<SqlParameter> _param = null)
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(this.dbConnString))
            {
                SqlCommand cmd = new SqlCommand(SP_Name, conn);
                cmd.CommandType = CommandType.StoredProcedure;
                if (_param != null)
                    cmd.Parameters.AddRange(_param.ToArray());
                conn.Open();
                dt.Load(cmd.ExecuteReader());
                conn.Close();
            }
            return dt;
        }

    }
    public class FileDetails
    {
        public Byte[] Data { set; get; }
        public string FileName { set; get; }
        public string ContentType { set; get; }

    }
}