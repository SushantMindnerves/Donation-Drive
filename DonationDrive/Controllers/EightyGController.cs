using DonationDrive.Models;
using DonationDrive.DAL;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.UI.WebControls;
using System.Text;

namespace DonationDrive.Controllers
{
    public class EightyGController : Controller
    {
        EightyGDAL objDal = new EightyGDAL();
        ErrorLog _log = new ErrorLog();
        MailConfig objmail = new MailConfig();
        // GET: EightyG
        public ActionResult EightyGUploadAllDocument()
        {
            if (TempData["ResultMessage"] != null)
            {
                ViewBag.ResultMsg = TempData["ResultMessage"];
                TempData["ResultMessage"] = null;
            }

            //List<FinancialYearModel> listFinanceYear = new List<FinancialYearModel>();
            //listFinanceYear.Add(new FinancialYearModel() { FinancialYear = "2017-2018" });
            //listFinanceYear.Add(new FinancialYearModel() { FinancialYear = "2018-2019" });
            //listFinanceYear.Add(new FinancialYearModel() { FinancialYear = "2019-2020" });
            //listFinanceYear.Add(new FinancialYearModel() { FinancialYear = "2020-2021" });
            //listFinanceYear.Add(new FinancialYearModel() { FinancialYear = "2021-2022" });
            //listFinanceYear.Add(new FinancialYearModel() { FinancialYear = "2022-2023" });
            //listFinanceYear.Add(new FinancialYearModel() { FinancialYear = "2023-2024" });
            //listFinanceYear.Add(new FinancialYearModel() { FinancialYear = "2024-2025" });

            List<FinancialYearModel> listFinanceYear = EightyGDAL.GetFinancialYearsFrom2017();
            ViewBag.LstFinanceYear = listFinanceYear;

            var lstErrorLog = objDal.Get_EightyGErrorLogList();
            return View(lstErrorLog);
        }

        public ActionResult GetEightyGLogReport()
        {

            var lstErrorLog = objDal.Get_EightyGErrorLogList();
            return PartialView("EightyGErrorLogReport", lstErrorLog);
        }

        [HttpPost]
        public ActionResult EightyGUploadAllDocument(List<HttpPostedFileBase> postedFiles, FormCollection form)
        {
            ClsResponse objRes = new ClsResponse();
            long UploadCount = 0;
            long RejectedCount = 0;
            try
            {
                //string Res = string.Empty;
                string CurrentFinancialYear = string.Empty;
                string UploadedFolderPath = string.Empty;
                string  FileFullPath = string.Empty;
                string CreatedBy = string.Empty;
                string FileName = string.Empty;
                string FileNameWithoutExt = string.Empty;
                string FileExt = string.Empty;
                string destFile = string.Empty;
                string EmployeeMailId = string.Empty;
                string CertificateGenEmpEmail = string.Empty;
                string SelectedFinaceYear = string.Empty;

                SelectedFinaceYear = form["FinancialYear"];

                //CurrentFinancialYear = GetCurrentFinancialYear();
                CurrentFinancialYear = SelectedFinaceYear;

                string Filepath = ConfigurationManager.AppSettings["80GUploadCertificate"].ToString();
                foreach (HttpPostedFileBase postedFile in postedFiles)
                {
                    if (postedFile != null)
                    {
                        try
                        {
                            FileName = System.IO.Path.GetFileName(postedFile.FileName);

                            if (FileName.Contains("_") == true)
                            {
                                string[] EmpCode = FileName.Split('_');
                                CreatedBy = EmpCode[0].ToString();
                                CreatedBy = CreatedBy.TrimStart('0');

                                //Check Employee Is Present Or Not
                                EmployeeMailId = objDal.Get_EmployeeEmail(CreatedBy);
                                if (EmployeeMailId != "")
                                {

                                    UploadedFolderPath = Filepath.ToString() + CurrentFinancialYear + "\\" + CreatedBy;

                                    if (!Directory.Exists(UploadedFolderPath))
                                    {
                                        //Create New Folder if not exists
                                        Directory.CreateDirectory((UploadedFolderPath));

                                        FileFullPath = UploadedFolderPath + "\\" + FileName;
                                        postedFile.SaveAs(FileFullPath);
                                    }
                                    else
                                    {
                                        FileFullPath = UploadedFolderPath + "\\" + FileName;
                                        if (!System.IO.File.Exists(FileFullPath))
                                        {
                                            postedFile.SaveAs(FileFullPath);
                                        }
                                        else
                                        {
                                            FileNameWithoutExt = System.IO.Path.GetFileNameWithoutExtension(postedFile.FileName);
                                            FileExt = System.IO.Path.GetExtension(postedFile.FileName);

                                            FileName = FileNameWithoutExt + "_" + DateTime.Now.ToString("dd_MM_yyyy_HH_mm_ss") + FileExt;
                                            FileFullPath = UploadedFolderPath + "\\" + FileName;
                                            postedFile.SaveAs(FileFullPath);
                                        }
                                    }

                                    long CerticateId = objDal.Insert80GFile(FileName, UploadedFolderPath, CreatedBy, CurrentFinancialYear,"");

                                    //add email id
                                    CertificateGenEmpEmail = CertificateGenEmpEmail + EmployeeMailId + ",";

                                    UploadCount = UploadCount + 1;
                                    objRes.IsSuccess = true;
                                    objRes.Msg = "Sucessfully Uploaded " + UploadCount +'/'+RejectedCount + " Certificate !!";
                                }
                                else
                                {
                                    _log.CreatedBy = CreatedBy;
                                    _log.FileName = FileName;
                                    _log.FuntName = "No found Employee by Employee Code";
                                    _log.Message = "There is no row at position 0.";
                                    _log.StackTrace = "";
                                    objDal.AddErrorLog(_log);

                                    RejectedCount = RejectedCount + 1;
                                    objRes.IsSuccess = true;
                                    objRes.Msg = "Sucessfully Uploaded " + UploadCount + '/' + RejectedCount + " Certificate !!";
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            _log.CreatedBy = CreatedBy;
                            _log.FileName = FileName;
                            _log.FuntName = "Upload File In  - 80GUploadCertificate Folder";
                            _log.Message = ex.Message;
                            _log.StackTrace = (ex.StackTrace.Length > 500 ? ex.StackTrace.Substring(0, 500) : ex.StackTrace);
                            objDal.AddErrorLog(_log);

                            RejectedCount = RejectedCount + 1;
                            objRes.IsSuccess = true;
                            objRes.Msg = "Sucessfully Uploaded " + UploadCount + '/' + RejectedCount + " Certificate !!";
                        }
                    }
                }

                //Mail Send
                if (CertificateGenEmpEmail != "")
                {
                    objmail.EightyGCertificateAlertSend(CertificateGenEmpEmail);
                }
            }
            catch (Exception ex)
            {
                objRes.IsSuccess = false;
                objRes.Msg = ex.ToString();
            }
            TempData["ResultMessage"] = objRes;
            //ViewBag.ResultMsg = objRes;
            return RedirectToAction("EightyGUploadAllDocument");
        }

        [HttpPost]
        public ActionResult EightyGUploadAllDocument_New(List<HttpPostedFileBase> postedFiles)
        {
            ClsResponse objRes = new ClsResponse();
            long UploadCount = 0;
            long RejectedCount = 0;
            try
            {
                //string Res = string.Empty;
                string CurrentFinancialYear = string.Empty;
                string UploadedFolderPath = string.Empty;
                string FileFullPath = string.Empty;
                string CreatedBy = string.Empty;
                string FileName = string.Empty;
                string FileNameWithoutExt = string.Empty;
                string FileExt = string.Empty;
                string destFile = string.Empty;
                string EmployeeMailId = string.Empty;
                string CertificateGenEmpEmail = string.Empty;
                string UUID = string.Empty;

                CurrentFinancialYear = GetCurrentFinancialYear();

                HttpFileCollectionBase Mfiles = Request.Files;
                for (int i = 0; i < Mfiles.Count; i++)
                {
                    try
                    {

                        HttpPostedFileBase file = Mfiles[i];
                        FileName = Path.GetFileNameWithoutExtension(file.FileName);

                        if (FileName.Contains("_") == true)
                        {
                            string[] EmpCode = FileName.Split('_');
                            CreatedBy = EmpCode[0].ToString();
                            CreatedBy = CreatedBy.TrimStart('0');

                            //Check Employee Is Present Or Not
                            EmployeeMailId = objDal.Get_EmployeeEmail(CreatedBy);
                            if (EmployeeMailId != "")
                            {

                                if (FileName.Length > 110)
                                {
                                    FileName = FileName.Substring(0, 110);
                                }
                                FileName = FileName + Path.GetExtension(file.FileName);

                                FileRepository fs = new FileRepository();
                                UUID = fs.SaveFileToDB_By_Path_FileBase(file, "EightyG");

                                long CerticateId = objDal.Insert80GFile(FileName, UploadedFolderPath, CreatedBy, CurrentFinancialYear, UUID);

                                //add email id
                                CertificateGenEmpEmail = CertificateGenEmpEmail + EmployeeMailId + ",";

                                UploadCount = UploadCount + 1;
                                objRes.IsSuccess = true;
                                objRes.Msg = "Sucessfully Uploaded " + UploadCount + '/' + RejectedCount + " Certificate !!";
                            }
                            else
                            {
                                _log.CreatedBy = CreatedBy;
                                _log.FileName = FileName;
                                _log.FuntName = "No found Employee by Employee Code";
                                _log.Message = "There is no row at position 0.";
                                _log.StackTrace = "";
                                objDal.AddErrorLog(_log);

                                RejectedCount = RejectedCount + 1;
                                objRes.IsSuccess = true;
                                objRes.Msg = "Sucessfully Uploaded " + UploadCount + '/' + RejectedCount + " Certificate !!";
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        _log.CreatedBy = CreatedBy;
                        _log.FileName = FileName;
                        _log.FuntName = "Upload File In  - 80GUploadCertificate Folder";
                        _log.Message = ex.Message;
                        _log.StackTrace = (ex.StackTrace.Length > 500 ? ex.StackTrace.Substring(0, 500) : ex.StackTrace);
                        objDal.AddErrorLog(_log);

                        RejectedCount = RejectedCount + 1;
                        objRes.IsSuccess = true;
                        objRes.Msg = "Sucessfully Uploaded " + UploadCount + '/' + RejectedCount + " Certificate !!";
                    }

                }

                //Mail Send
                if (CertificateGenEmpEmail != "")
                {
                    objmail.EightyGCertificateAlertSend(CertificateGenEmpEmail);
                }
            }
            catch (Exception ex)
            {
                objRes.IsSuccess = false;
                objRes.Msg = ex.ToString();
            }
            TempData["ResultMessage"] = objRes;
            //ViewBag.ResultMsg = objRes;
            return RedirectToAction("EightyGUploadAllDocument");
        }

        public string GetCurrentFinancialYear()
        {
            int CurrentYear = DateTime.Today.Year;
            int PreviousYear = DateTime.Today.Year - 1;
            int NextYear = DateTime.Today.Year + 1;
            string PreYear = PreviousYear.ToString();
            string NexYear = NextYear.ToString();
            string CurYear = CurrentYear.ToString();
            string FinYear = null;

            if (DateTime.Today.Month > 3)
                FinYear = CurYear + "-" + NexYear;
            else
                FinYear = PreYear + "-" + CurYear;
            return FinYear.Trim();
        }

        #region Export To Excel LogReport
        public FileResult Export80GErroLogReport()
        {
            string FileName = "80G ErrorLog-" + DateTime.Now.ToString("dd-MMM-yyyy-HH-mm-ss") + ".xls";
            var gv = new GridView();
            gv.DataSource =objDal.Get_EightyGErrorLogList();
            gv.DataBind();
            StringWriter objStringWriter = new StringWriter();
            System.Web.UI.HtmlTextWriter objHtmlTextWriter = new System.Web.UI.HtmlTextWriter(objStringWriter);
            gv.RenderControl(objHtmlTextWriter);

            MemoryStream stream = new MemoryStream(Encoding.UTF8.GetBytes(objStringWriter.ToString()));
            return File(stream.ToArray(), "application/vnd.ms-excel", FileName);
        }
        #endregion

        public long ResolvedError(string EmpCode)
        {
            long Res = 0;
            UserInfo usr = (UserInfo)HttpContext.Session["__DonateUser"];
            Res = objDal.ResolvedErrorLog(EmpCode, usr.DomainID);
            return Res;
        }

        }
}