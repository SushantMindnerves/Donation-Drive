using DonationDrive.App_Start;
using DonationDrive.DAL;
using DonationDrive.Models;
using Ionic.Zip;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Security.Policy;
using System.Security.Principal;
using System.Text;
using System.Web;
using System.Web.Mvc;
using System.Web.UI.WebControls;

namespace DonationDrive.Controllers
{
   
    public class DonateController : Controller
    {
        DonateDAL objDal = new DonateDAL();
       // DBConnection objDb = new DBConnection();

        // GET: Donate
        public ActionResult Index()
        {
            string DomainID = string.Empty;
            string url = string.Empty;
            UserInfo usr = (UserInfo)HttpContext.Session["__DonateUser"];
            if (usr == null)
            {
                  DomainID = getUser1();
                //return Content("<script language='javascript' type='text/javascript'>toastr.error('" + DomainID + "','DCI');</script>");

                if (!string.IsNullOrEmpty(DomainID))
                {
                    UserDal objusr = new UserDal();
                    var user = objusr.GetLoggedUserInfo(DomainID);
                    if (string.IsNullOrEmpty(user.EmailId))
                    {
                        url = Request.RawUrl + "/Error/accessdenied";
                    }
                    else
                    {
                        Session["__DonateUser"] = user;
                    }
                }

            }
            else
            {
                DomainID = usr.DomainID;
            }

                long SurveyId = 0;
           
           
            if (TempData["ResultMessage"] != null)
            {
                ViewBag.ResultMsg = TempData["ResultMessage"];
                TempData["ResultMessage"] = null;
            }

            List<FinancialYearModel> listFinanceYear = GetFinancialYearsFrom2017();
            string FinancialYear = listFinanceYear.Last().FinancialYear;
            ViewBag.ListFinanceYear = listFinanceYear;
            

            var lstDonate = objDal.Get_CreatedDonateList(SurveyId, FinancialYear, DomainID);
            return View(lstDonate);                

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


        public ActionResult DonateListByFinancialYear( string FinancialYear = null)
        {
            string DomainID = string.Empty;
            UserInfo usr = (UserInfo)HttpContext.Session["__DonateUser"];
            if (usr == null)
            {
                DomainID = getUser1();
            }
            else
            {
                DomainID = usr.DomainID;
            }

            long SurveyId = 0;
            if (TempData["ResultMessage"] != null)
            {
                ViewBag.ResultMsg = TempData["ResultMessage"];
                TempData["ResultMessage"] = null;
            }
            var lstDonate = objDal.Get_CreatedDonateList(SurveyId, FinancialYear, DomainID);
            return PartialView("DonateData",lstDonate);
        }

        public ActionResult CreateDonate(long SurveyId = 0)
		{
            string FinancialYear = "";
            string DomainID = string.Empty;
            UserInfo usr = (UserInfo)HttpContext.Session["__DonateUser"];
            if (usr == null)
            {
                DomainID = getUser1();
            }
            else
            {
                DomainID = usr.DomainID;
            }

            DonateModel objDonateModel = new DonateModel();
			objDonateModel.SurveyId = SurveyId;
			if (TempData["ResultMessage"] != null)
			{
				ViewBag.ResultMsg = TempData["ResultMessage"];
				TempData["ResultMessage"] = null;
			}
            			
			if (SurveyId > 0)
				objDonateModel = objDal.Get_CreatedDonateList(SurveyId, FinancialYear = "", DomainID).FirstOrDefault();
			return View(objDonateModel);
		}
		public ActionResult Create(long DonateId = 0)
		{
            DonateModel objDonateModel = new DonateModel();
            try
            {
                UserInfo usr = (UserInfo)HttpContext.Session["__DonateUser"];
                if (usr == null)
                {
                    string DomainId = getUser_Donate();
                    if (string.IsNullOrEmpty(DomainId))
                    {

                        return Content(ConfigurationManager.AppSettings["redirectToHome"].ToString());
                    }
                    
                    UserDal objusr = new UserDal();
                    usr = objusr.GetLoggedUserInfo(DomainId);
                    if (string.IsNullOrEmpty(usr.EmailId))
                    {
                        return Content(Request.RawUrl + "/Error/accessdenied");
                    }

                    Session["__DonateUser"] = usr;
                }
                DataTable dt = objDal.GetDonationinfobyID(DonateId);
                
                if (dt.Rows.Count > 0)
                {
                    objDonateModel.DonateId = Convert.ToInt64(dt.Rows[0]["DonateId"].ToString());
                    objDonateModel.EmpName = dt.Rows[0]["EmpName"].ToString();
                    objDonateModel.EmpCode = dt.Rows[0]["EmpCode"].ToString();
                    objDonateModel.EmpDomain = dt.Rows[0]["EmpDomain"].ToString();
                    objDonateModel.EmpEmail = dt.Rows[0]["EmpEmail"].ToString();
                    objDonateModel.TotalDonatedAmount = dt.Rows[0]["DonateAmount"].ToString();
                    objDonateModel.SurveyId = Convert.ToInt32(dt.Rows[0]["SurveyId"].ToString());
                    objDonateModel.TargetAmount = dt.Rows[0]["TargetAmount"].ToString();
                    objDonateModel.DeclarationType = dt.Rows[0]["DeclarationType"].ToString();
                    objDonateModel.CollectedAmount = dt.Rows[0]["CollectedAmount"].ToString();
                    objDonateModel.SurveyDescription = dt.Rows[0]["SurveyDescription"].ToString();
                    objDonateModel.DonateAmount = dt.Rows[0]["DonateAmount"].ToString();
                    objDonateModel.RequestorType = dt.Rows[0]["RequestorType"].ToString() == "True" ? true : false;
                    if (objDonateModel.RequestorType == false)
                    {
                        //objDonateModel.RequestorType = true;
                    }
                    objDonateModel.BeHalfOf = dt.Rows[0]["BeHalfOf"].ToString();
                }
                else
                {
                    objDonateModel.DonateId = DonateId;
                    objDonateModel.EmpName = usr.Name;
                    objDonateModel.EmpCode = usr.EmpCode + " / " + usr.DomainID;
                    objDonateModel.EmpDomain = usr.DomainID;
                    objDonateModel.EmpEmail = usr.EmailId;
                    objDonateModel.TotalDonatedAmount = objDal.GetDonatedAmtEmployee(usr.DomainID.ToString());
                }

                //Bday Cause
                DataTable dtBday = objDal.GetBirthayCausList();
                if (dtBday.Rows.Count > 0)
                {
                    List<BirthdayCause> lstBdayCauses = new List<BirthdayCause>();
                    foreach (DataRow dr in dtBday.Rows)
                    {
                        BirthdayCause objCause = new BirthdayCause();
                        objCause.SrNo = dr["SrNo"].ToString();
                        objCause.Cause = dr["Cause"].ToString();
                        objCause.BdayDonateAmount = dr["DonateAmount"].ToString();
                        lstBdayCauses.Add(objCause);
                    }

                    objDonateModel.lstBdayCause = lstBdayCauses;
                }

                DataTable dtAddaptionBday = objDal.GetAddaptionCausList();
                if (dtAddaptionBday.Rows.Count > 0)
                {
                    List<AddaptionCause> lstAddaptionCauses = new List<AddaptionCause>();
                    foreach (DataRow dr in dtAddaptionBday.Rows)
                    {
                        AddaptionCause objCause = new AddaptionCause();
                        objCause.SrNo = dr["SrNo"].ToString();
                        objCause.Cause = dr["Cause"].ToString();
                        objCause.BdayDonateAmount = dr["DonateAmount"].ToString();
                        lstAddaptionCauses.Add(objCause);
                    }

                    objDonateModel.lstAddaptionCause = lstAddaptionCauses;
                }


                //Bind Survey List And Fin.Year
                List<MonthModel> listMonth = new List<MonthModel>();
                listMonth.Add(new MonthModel() { Month = "January" });
                listMonth.Add(new MonthModel() { Month = "February" });
                listMonth.Add(new MonthModel() { Month = "March" });
                listMonth.Add(new MonthModel() { Month = "April" });
                listMonth.Add(new MonthModel() { Month = "May" });
                listMonth.Add(new MonthModel() { Month = "June" });
                listMonth.Add(new MonthModel() { Month = "July" });
                listMonth.Add(new MonthModel() { Month = "August" });
                listMonth.Add(new MonthModel() { Month = "September" });
                listMonth.Add(new MonthModel() { Month = "October" });
                listMonth.Add(new MonthModel() { Month = "November" });
                listMonth.Add(new MonthModel() { Month = "December" });
                ViewBag.ListMonth = listMonth;

                ViewBag.SurveyList = objDal.GetSurveyList();
                ViewBag.FinancialYearList = objDal.GetFinancialYear();
                
            }
            catch (Exception e)
            {
                
            }
            return View(objDonateModel);
        }

		public JsonResult GetSurveyChange(long SurrveyId)
        {
            return new JsonResult { Data = objDal.GetSurveyWiseAmt(SurrveyId), JsonRequestBehavior = JsonRequestBehavior.AllowGet };
        }

        public long GetDonateCountSurveyAndEmpWise(long SurrveyId)
        {
            long Count = 0;
            string CreatedBy = string.Empty;
            UserInfo usr = (UserInfo)HttpContext.Session["__DonateUser"];
            CreatedBy = usr.DomainID;
            Count = objDal.Get_DonateCountSurveyAEmpWise(SurrveyId, CreatedBy);
            return Count;
        }

        [HttpPost]
        public ActionResult Create( DonateModel _Donate)
        {
            ClsResponse objRes = new ClsResponse();
            MailConfig objmail = new MailConfig();
            if (ModelState.IsValid)
            {
                try
                {
                    UserInfo usr = (UserInfo)HttpContext.Session["__DonateUser"];
                    _Donate.CreatedBy = usr.DomainID;
                    _Donate.EmpDomain = usr.DomainID;
                    _Donate.EmpEmail = usr.EmailId;
                    long res = objDal.CreateUpdateNewDonate(_Donate);
                    if (res > 0)
                    {
                        objRes.IsSuccess = true;
                        objRes.Msg = "Thank you for your donation !!";
                        objmail.SendMailsForEmployee(_Donate);
                    }
                    else
                    {
                        objRes.IsSuccess = false;
                        objRes.Msg = " Error Occured Donate. please Try Again!";
                    }
                }
                catch (Exception ex)
                {
                    objRes.IsSuccess = false;
                    objRes.Msg = ex.Message;
                }
                TempData["ResultMessage"] = objRes;
                return RedirectToAction("Index");
            }
            else
            {
                objRes.IsWarn = true;
                objRes.Msg = "Modal is not Valid";
                ViewBag.ResultMsg = objRes;
                return View();
            }
        }

        #region Export To Excel
        public FileResult ExportDonateListEmpWise(string FinancialYear = null)
        {
            long SurveyId = 0;
            string FileName = "Donate List-" + DateTime.Now.ToString("dd-MMM-yyyy-HH-mm-ss") + ".xls";
            var gv = new GridView();
            gv.DataSource = objDal.ExportToExcelDonateList(SurveyId, FinancialYear);
            gv.DataBind();
            StringWriter objStringWriter = new StringWriter();
            System.Web.UI.HtmlTextWriter objHtmlTextWriter = new System.Web.UI.HtmlTextWriter(objStringWriter);
            gv.RenderControl(objHtmlTextWriter);

            MemoryStream stream = new MemoryStream(Encoding.UTF8.GetBytes(objStringWriter.ToString()));
            return File(stream.ToArray(), "application/vnd.ms-excel", FileName);
        }
        #endregion

        //80G
        public ActionResult Get80GCertificatesEmp(string FinancialYear = null)
        {
            var Certificates = objDal.Get80GCertificates(FinancialYear);
            return PartialView("EightyGCertificate", Certificates);
        }

        public ActionResult Get80GCertificatesEmp_YearWise(string FinancialYear = null)
        {

            if (TempData["ResultMessage"] != null)
            {
                ViewBag.ResultMsg = TempData["ResultMessage"];
                TempData["ResultMessage"] = null;
            }
            var Certificates = objDal.Get80GCertificates(FinancialYear);
            return PartialView("EightyGCertificate", Certificates);
        }

        public ActionResult Download80GFile(string FilePath, string FileName)
        {
            string fullName = FilePath + '/'+ FileName;
            byte[] fileBytes = GetFile(fullName);
            return File(fileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, FileName);

        }
        byte[] GetFile(string s)
        {
            System.IO.FileStream fs = System.IO.File.OpenRead(s);
            byte[] data = new byte[fs.Length];
            int br = fs.Read(data, 0, data.Length);
            if (br != fs.Length)
                throw new System.IO.IOException(s);
            return data;
        }

        public void Download80GFile_UUID(string UUID)
        {
            //var watch = System.Diagnostics.Stopwatch.StartNew();
            FileRepository fs = new FileRepository();
            FileDetails file = fs.getFileByUUID(UUID, "EightyG");
            Response.Clear();
            Response.Buffer = true;
            Response.Charset = "";
            Response.Cache.SetCacheability(HttpCacheability.NoCache);
            Response.ContentType = file.ContentType;
            Response.AppendHeader("Content-Disposition", "attachment; filename=" + file.FileName);
            Response.BinaryWrite(file.Data);
            Response.Flush();
            Response.End();
            //watch.Stop();
            //var elapsedMs = watch.ElapsedMilliseconds;
        }

        //Download multiple file
        public ActionResult DownloadSelectedFile(Array chkdocumentIds)
        {
            string zipFileName = "80GDocuments.zip";
            _80GModel objFold = new _80GModel();
            using (ZipFile zip = new ZipFile())
            {
                int iCount = 0;
                foreach (var id in chkdocumentIds)
                {
                    var doc = objDal.ViewFiles(Convert.ToInt64(id)).FirstOrDefault();
                    string _File_Extension = Path.GetExtension(doc.FileName);
                    string _File_WithOut_Extension = Path.GetFileNameWithoutExtension(doc.FileName);
                    string filename = string.Format("{0}{1}", _File_WithOut_Extension, _File_Extension);
                    string CombinePath = string.Format("{0}{1}{2}", doc.FilePath, "\\", filename);
                    zip.AddFile(CombinePath, @"\");
                    string fileVersionName = string.Format("{0}{1}", _File_WithOut_Extension,_File_Extension);
                    zip[iCount].FileName = fileVersionName;
                    iCount++;
                }
                using (MemoryStream memoryStream = new MemoryStream())
                {
                    zip.Save(memoryStream);
                    return File(memoryStream.ToArray(), "application/zip", zipFileName);
                }
            }

        }

        public void DownloadSelectedFile_New(Array chkdocumentIds)
        {
            FileRepository fs = new FileRepository();
            using (ZipFile zip = new ZipFile())
            {
                zip.AlternateEncodingUsage = ZipOption.AsNecessary;
                foreach (var id in chkdocumentIds)
                {
                  
                        var Doc=objDal.ViewFiles(Convert.ToInt64(id)).FirstOrDefault();
                     var Data1=   fs.getFileByUUID(Doc.UUID, "EightyG");
                    byte[] bytes = Data1.Data;
                    zip.AddEntry(Doc.FileName, bytes);
                    
                }

                Response.Clear();
                Response.BufferOutput = false;
                string zipName = String.Format("80GDocuments.zip");
                Response.ContentType = "application/zip";
                Response.AddHeader("content-disposition", "attachment; filename=" + zipName);
                zip.Save(Response.OutputStream);
                Response.End();
            }

        }
        public string getUser_Donate()
        {
            string DomainID = string.Empty;

            var user = HttpContext.User.Identity as WindowsIdentity;
            if (user != null && user.Name != "")
            {
                var arr = user.Name.Split('\\');
                if (arr.Length > 0)
                {
                    DomainID = arr[1];
                }
                else
                {
                    DomainID = arr[0];
                }
            }
            return DomainID;
        }


        //10BE Documents
        public ActionResult Get10BECertificates(string FinancialYear = null)
        {
            var Certificates = objDal.Get10BECertificates(FinancialYear);
            return PartialView("TenBECertificate", Certificates);
        }

        public ActionResult Get10BECertificates_YearWise(string FinancialYear = null)
        {

            if (TempData["ResultMessage"] != null)
            {
                ViewBag.ResultMsg = TempData["ResultMessage"];
                TempData["ResultMessage"] = null;
            }
            var Certificates = objDal.Get10BECertificates(FinancialYear);
            return PartialView("TenBECertificate", Certificates);
        }

        public ActionResult Download10BEFile(string FilePath, string FileName)
        {
            string fullName = FilePath + '/' + FileName;
            byte[] fileBytes = GetFile(fullName);
            return File(fileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, FileName);

        }
        public ActionResult DownloadSelectedFile1(Array chkdocumentIds)
        {
            string zipFileName = "10BEDocuments.zip";
            TenBEModel objFold = new TenBEModel();
            using (ZipFile zip = new ZipFile())
            {
                int iCount = 0;
                foreach (var id in chkdocumentIds)
                {
                    var doc = objDal.ViewFiles10BE(Convert.ToInt64(id)).FirstOrDefault();
                    string _File_Extension = Path.GetExtension(doc.FileName);
                    string _File_WithOut_Extension = Path.GetFileNameWithoutExtension(doc.FileName);
                    string filename = string.Format("{0}{1}", _File_WithOut_Extension, _File_Extension);
                    string CombinePath = string.Format("{0}{1}{2}", doc.FilePath, "\\", filename);
                    zip.AddFile(CombinePath, @"\");
                    string fileVersionName = string.Format("{0}{1}", _File_WithOut_Extension, _File_Extension);
                    zip[iCount].FileName = fileVersionName;
                    iCount++;
                }
                using (MemoryStream memoryStream = new MemoryStream())
                {
                    zip.Save(memoryStream);
                    return File(memoryStream.ToArray(), "application/zip", zipFileName);
                }
            }

        }
        public string getUser1()
        {
            string DomainID = string.Empty;

            var user = HttpContext.User.Identity as WindowsIdentity;
            if (user != null && user.Name != "")
            {
                var arr = user.Name.Split('\\');
                if (arr.Length > 0)
                {
                    DomainID = arr[1];
                }
                else
                {
                    DomainID = arr[0];
                }
            }
            return DomainID;
        }

    }
}