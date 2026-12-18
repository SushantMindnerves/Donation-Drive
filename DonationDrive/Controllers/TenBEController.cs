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
using System.Text.RegularExpressions;
using System.Data.SqlClient;
using System.Data;
using iText.Kernel.Pdf;
using iText.Kernel.Pdf.Canvas.Parser;
using iText.Kernel.Pdf.Canvas.Parser.Listener;
using System.Threading.Tasks;

namespace DonationDrive.Controllers
{
    public class TenBEController : Controller
    {
        DBConnection conn = new DBConnection();
        ErrorLog _log = new ErrorLog();
        TenBEDal obj = new TenBEDal();
        string uploadFolder = ConfigurationManager.AppSettings["10BEUpload"].ToString();
        //private string uploadFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "10BEUploadDocuments");

        public ActionResult TenBEUploadAllDocument()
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

            var errorList = obj.Get_TenBEErrorLogList();
            return View(errorList);
        }

        [HttpPost]
        public ActionResult TenBEUploadAllDocument(List<HttpPostedFileBase> postedFiles, FormCollection form)
        {
            ClsResponse objRes = new ClsResponse();
            long UploadCount = 0;
            long RejectedCount = 0;
            long TotalCount = 0;
            long MailCount = 0;

            string createdBy = string.Empty;
            string StatusID = string.Empty;
            UserInfo usr = (UserInfo)HttpContext.Session["__DonateUser"];
            createdBy = usr.DomainID;

            List<Tuple<string, string, string, string, string>> extractedData = new List<Tuple<string, string, string, string, string>>();

            if (!Directory.Exists(uploadFolder))
            {
                Directory.CreateDirectory(uploadFolder);
            }

            HttpFileCollectionBase files = Request.Files;
            for (int i = 0; i < files.Count; i++)
            {
                TotalCount++;
                StatusID = "4";
                HttpPostedFileBase file = files[i];
                if (file != null && file.ContentLength > 0)
                {
                    string fileName = Path.GetFileName(file.FileName);
                    string filePath = Path.Combine(uploadFolder, fileName);

                    try
                    {
                        using (PdfReader pdfReader = new PdfReader(file.InputStream))
                        using (PdfDocument pdfDocument = new PdfDocument(pdfReader))
                        {
                            for (int pageNum = 1; pageNum <= pdfDocument.GetNumberOfPages(); pageNum++)
                            {
                                ITextExtractionStrategy strategy = new LocationTextExtractionStrategy();
                                string pageText = PdfTextExtractor.GetTextFromPage(pdfDocument.GetPage(pageNum), strategy);

                                int targetIndex = pageText.IndexOf("Unique Identification Number");

                                if (targetIndex != -1)
                                {
                                    int panStartIndex = targetIndex + "Unique Identification Number".Length + 1;
                                    string panNumber = ExtractPAN(pageText, panStartIndex);

                                    UserInfo userInfo = GetUserInfo(panNumber);

                                    if (string.IsNullOrEmpty(userInfo.EmailId))
                                    {
                                        userInfo = obj.Get_10BE_Certificates_Partners(panNumber);
                                        StatusID = "5";
                                    }

                                    if (string.IsNullOrEmpty(userInfo.EmailId))
                                    {
                                        ErrorLog10BE errorLog10BE = new ErrorLog10BE();
                                        errorLog10BE.FileName = fileName;
                                        errorLog10BE.Pan_Number = panNumber;
                                        errorLog10BE.FinancialYear = form["FinancialYear"];
                                        errorLog10BE.ErrorMessage = "Details Not Found";
                                        obj.AddErrorLog(errorLog10BE);

                                        string errorlogPath = Path.Combine(uploadFolder, "ErrorLogs");
                                        if (!Directory.Exists(errorlogPath))
                                        {
                                            Directory.CreateDirectory(errorlogPath);
                                        }

                                        string filePathError = Path.Combine(errorlogPath, fileName);

                                        // Check if the file already exists
                                        if (System.IO.File.Exists(filePathError))
                                        {
                                            string uniqueFileName = Path.GetFileNameWithoutExtension(fileName)
                                                                    + "_" + DateTime.Now.ToString("dd_MM_yyyy_HH_mm_ss")
                                                                    + Path.GetExtension(fileName);
                                            string filePathErrorExist = Path.Combine(errorlogPath, uniqueFileName);
                                            file.SaveAs(filePathErrorExist);
                                        }
                                        else
                                        {
                                            file.SaveAs(filePathError);
                                        }

                                        RejectedCount = RejectedCount + 1;
                                        objRes.IsSuccess = true;
                                        objRes.Msg = "Uploaded " + UploadCount + '/' + TotalCount + " Certificate !!";
                                    }
                                    else
                                    {
                                        var existData = obj.DD_Get_10BE_Documents_PAN_Year(panNumber, form["FinancialYear"]);

                                        if (existData == true)
                                        {
                                            ErrorLog10BE errorLog10BE = new ErrorLog10BE();
                                            errorLog10BE.FileName = fileName;
                                            errorLog10BE.Pan_Number = panNumber;
                                            errorLog10BE.FinancialYear = form["FinancialYear"];
                                            errorLog10BE.ErrorMessage = "Data Already exists for selected Pan Number and Financial Year";
                                            obj.AddErrorLog(errorLog10BE);
                                            RejectedCount = RejectedCount + 1;
                                            objRes.IsSuccess = true;
                                            objRes.Msg = "Uploaded " + UploadCount + '/' + TotalCount + " Certificate !!";

                                            string errorlogPath = Path.Combine(uploadFolder, "ErrorLogs");
                                            if (!Directory.Exists(errorlogPath))
                                            {
                                                Directory.CreateDirectory(errorlogPath);
                                            }

                                            string filePathError = Path.Combine(errorlogPath, fileName);

                                            // Check if the file already exists
                                            if (System.IO.File.Exists(filePathError))
                                            {
                                                string uniqueFileName = Path.GetFileNameWithoutExtension(fileName)
                                                                        + "_" + DateTime.Now.ToString("dd_MM_yyyy_HH_mm_ss")
                                                                        + Path.GetExtension(fileName);
                                                string filePathErrorExist = Path.Combine(errorlogPath, uniqueFileName);
                                                file.SaveAs(filePathErrorExist);
                                            }
                                            else
                                            {
                                                file.SaveAs(filePathError);
                                            }
                                        }
                                        else
                                        {
                                            extractedData.Add(new Tuple<string, string, string, string, string>(
                                                fileName, panNumber, userInfo.Name, userInfo.EmailId, userInfo.DomainID));

                                            string domainFolderPath = Path.Combine(uploadFolder, userInfo.DomainID);
                                            if (!Directory.Exists(domainFolderPath))
                                            {
                                                Directory.CreateDirectory(domainFolderPath);
                                            }

                                            string yearFolderPath = Path.Combine(domainFolderPath, form["FinancialYear"]);
                                            if (!Directory.Exists(yearFolderPath))
                                            {
                                                Directory.CreateDirectory(yearFolderPath);
                                            }

                                            string newfilePath = Path.Combine(yearFolderPath, fileName);

                                            file.SaveAs(newfilePath);

                                            obj.Insert10BEDocument(fileName, yearFolderPath, userInfo.DomainID, panNumber, form["FinancialYear"], createdBy);
                                            SendEmailWithAttachment(userInfo.Name, userInfo.EmailId, newfilePath, fileName, panNumber, form["FinancialYear"], StatusID);

                                            MailCount++;

                                            if (MailCount % 10 == 0)
                                            {
                                                System.Threading.Tasks.Task.Delay(5000).Wait();
                                            }

                                            UploadCount = UploadCount + 1;
                                            objRes.IsSuccess = true;
                                            objRes.Msg = "Sucessfully Uploaded " + UploadCount + '/' + TotalCount + " Certificate !!";
                                        }
                                    }
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        extractedData.Add(new Tuple<string, string, string, string, string>(
                            fileName, $"Error processing file '{fileName}': {ex.Message}", "", "", ""));

                        Console.WriteLine($"Error processing file: {ex}");
                        Console.WriteLine($"File name: {fileName}");
                        Console.WriteLine($"File size: {file.ContentLength} bytes");
                        Console.WriteLine($"File type: {file.ContentType}");

                        ErrorLog10BE errorLog10BE = new ErrorLog10BE();
                        errorLog10BE.FileName = fileName;
                        errorLog10BE.FinancialYear = form["FinancialYear"];
                        errorLog10BE.ErrorMessage = "Issue in Processing";
                        errorLog10BE.StackTrace = ex.Message;
                        obj.AddErrorLog(errorLog10BE);

                        RejectedCount = RejectedCount + 1;
                        objRes.IsSuccess = false;
                        objRes.Msg = "Uploaded " + UploadCount + '/' + TotalCount + " Certificate !!";
                    }
                }
            }

            TempData["ResultMessage"] = objRes;
            return RedirectToAction("TenBEUploadAllDocument");
        }

        private string ExtractPAN(string input, int startIndex)
        {
            Regex panRegex = new Regex(@"[A-Z]{5}[0-9]{4}[A-Z]{1}");
            Match match = panRegex.Match(input, startIndex);

            if (match.Success)
            {
                return match.Value;
            }

            return "PAN not found";
        }

        public UserInfo GetUserInfo(string PanNumber)
        {
            List<SqlParameter> lstparam = new List<SqlParameter>()
            {
                new SqlParameter { ParameterName="@pan", SqlDbType=SqlDbType.VarChar, Value=PanNumber }
            };

            UserInfo _userInfo = new UserInfo();
            var ConnStr = ConfigurationManager.ConnectionStrings["SAPConn"].ToString();
            var dt = ExecuteReader(ConnStr, "[FetchUserDataOnPan]", lstparam);
            try
            {
                if (dt.Rows.Count > 0)
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        DataRow dr = dt.Rows[i];

                        if (dr != null)
                        {
                            _userInfo.Name = dr["EmpName"].ToString();
                            _userInfo.EmailId = dr["EmailId"].ToString();
                            _userInfo.PanNumber = dr["PANNumber"].ToString();
                            _userInfo.DomainID = dr["DomainId"].ToString();
                            if (!string.IsNullOrEmpty(_userInfo.DomainID))
                            {
                                break;
                            }
                        }
                    }
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
            return _userInfo;
        }

        private DataTable ExecuteReader(string ConnStr, string SP_Name, List<SqlParameter> _param = null)
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(ConnStr))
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

        [HttpPost]
        public ActionResult SendEmailWithAttachment(string EmpName, string ToMail, string attachmentPath, string fileName, string panNumber, string FinancialYear, string StatusID)
        {
            MailConfig mailConfig = new MailConfig();
            mailConfig.SendEmailWithAttachment10BEUpload(EmpName, ToMail, " ", "", attachmentPath, fileName, panNumber, FinancialYear, StatusID);
            return Content("Email sent successfully");
        }

        #region Export To Excel LogReport
        public FileResult Export10BEErroLogReport()
        {
            string FileName = "10BE ErrorLog-" + DateTime.Now.ToString("dd-MMM-yyyy-HH-mm-ss") + ".xls";
            var gv = new GridView();
            gv.DataSource = obj.Get_TenBEErrorLogList();
            gv.DataBind();
            StringWriter objStringWriter = new StringWriter();
            System.Web.UI.HtmlTextWriter objHtmlTextWriter = new System.Web.UI.HtmlTextWriter(objStringWriter);
            gv.RenderControl(objHtmlTextWriter);

            MemoryStream stream = new MemoryStream(Encoding.UTF8.GetBytes(objStringWriter.ToString()));
            return File(stream.ToArray(), "application/vnd.ms-excel", FileName);
        }
        #endregion

    }
}