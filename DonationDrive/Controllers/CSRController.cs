using DonationDrive.App_Start;
using DonationDrive.DAL;
using DonationDrive.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Data;
using System.Web;
using System.Web.Mvc;
using System.Web.UI.WebControls;

namespace DonationDrive.Controllers
{
    [AuthFilter]
    public class CSRController : Controller
    {
        CSRDAL objCSRDal = new CSRDAL();
        DonateDAL objDobnateDal = new DonateDAL();
        // GET: CSR
        //Donate Report
        public ActionResult Report(long? SurveyId = null,string DeclarationType = null)
        {
            if (TempData["ResultMessage"] != null)
            {
                ViewBag.ResultMsg = TempData["ResultMessage"];
                TempData["ResultMessage"] = null;
            }


            ViewBag.SurveyList = objDobnateDal.GetSurveyList();

			List<DeclarationTypeModel> listdeclarationType = new List<DeclarationTypeModel>();
			listdeclarationType.Add(new DeclarationTypeModel() { DeclarationType = "OneTime" });
			listdeclarationType.Add(new DeclarationTypeModel() { DeclarationType = "Regular" });
			ViewBag.DeclarationTypeList = listdeclarationType;

			var lstDonate = objCSRDal.Get_CreatedDonateSurveyWiseList(SurveyId, DeclarationType);
            return View(lstDonate);
        }
        
        public JsonResult ReportBySurveyId(long? SurveyId = null,string DeclarationType = null)
        {
            if (TempData["ResultMessage"] != null)
            {
                ViewBag.ResultMsg = TempData["ResultMessage"];
                TempData["ResultMessage"] = null;
            }
            var lstDonate = objCSRDal.Get_CreatedDonateSurveyWiseList(SurveyId, DeclarationType);
            return Json(lstDonate,JsonRequestBehavior.AllowGet);
        }
		#region Export To Excel
		public FileResult ExportDonateListReport(long? SurveyId = null, string DeclarationType = null)
        {
            string FileName = "SF_Donate List-" + DateTime.Now.ToString("dd-MMM-yyyy-HH-mm-ss") + ".xls";
            var gv = new GridView();
            gv.DataSource = objCSRDal.Get_CreatedDonateSurveyWiseList(SurveyId, DeclarationType);
            gv.DataBind();
            StringWriter objStringWriter = new StringWriter();
            System.Web.UI.HtmlTextWriter objHtmlTextWriter = new System.Web.UI.HtmlTextWriter(objStringWriter);
            gv.RenderControl(objHtmlTextWriter);

            MemoryStream stream = new MemoryStream(Encoding.UTF8.GetBytes(objStringWriter.ToString()));
            return File(stream.ToArray(), "application/vnd.ms-excel", FileName);
        }
        #endregion

        //Summary Report
        public ActionResult SummaryReport()
        {
            ViewBag.SurveyList = objDobnateDal.GetSurveyList();
            var lstDonate = objCSRDal.Get_SummaryReport();
            return View(lstDonate);
        }

        #region Export To Excel Summary
        public FileResult ExportToExcelSummaryReport()
        {
            string FileName = "SummaryReport-" + DateTime.Now.ToString("dd-MMM-yyyy-HH-mm-ss") + ".xls";
            var gv = new GridView();
            gv.DataSource = objCSRDal.Get_SummaryReport();
            gv.DataBind();
            StringWriter objStringWriter = new StringWriter();
            System.Web.UI.HtmlTextWriter objHtmlTextWriter = new System.Web.UI.HtmlTextWriter(objStringWriter);
            gv.RenderControl(objHtmlTextWriter);

            MemoryStream stream = new MemoryStream(Encoding.UTF8.GetBytes(objStringWriter.ToString()));
            return File(stream.ToArray(), "application/vnd.ms-excel", FileName);
        }
        #endregion



        //Bday Report

        
        public ActionResult BdayRPT()
        {

            //List<FinancialYearModel> listFinanceYear = new List<FinancialYearModel>();
            //listFinanceYear.Add(new FinancialYearModel() { FinancialYear = "2021-2022" });
            //listFinanceYear.Add(new FinancialYearModel() { FinancialYear = "2022-2023" });
            //listFinanceYear.Add(new FinancialYearModel() { FinancialYear = "2023-2024" });
            //listFinanceYear.Add(new FinancialYearModel() { FinancialYear = "2024-2025" });

            List<FinancialYearModel> listFinanceYear = EightyGDAL.GetFinancialYearsFrom2017();
            ViewBag.ListFinanceYearBDayRpt = listFinanceYear;

            DataTable dtBday = objDobnateDal.GetBirthayCausList();
            if (dtBday.Rows.Count > 0)
            {
                List<BirthdayCause> lstBdayCauses = new List<BirthdayCause>();
                foreach (DataRow dr in dtBday.Rows)
                {
                    BirthdayCause objCause = new BirthdayCause();
                    objCause.Cause = dr["Cause"].ToString();
                    lstBdayCauses.Add(objCause);
                }
                ViewBag.BirthdayCauseList = lstBdayCauses;
            }

                //ViewBag.FinancialYearList = objDobnateDal.GetFinancialYear();

                long SurveyId =3;
                string DeclarationType = "OneTime";
                string BdayCause = "";
                string FromDate = "";
                string ToDate = "";
                string FinancialYear = "";

            if (TempData["ResultMessage"] != null)
            {
                ViewBag.ResultMsg = TempData["ResultMessage"];
                TempData["ResultMessage"] = null;
            }
            var lstDonate = objCSRDal.Get_BdayCauseRpt(SurveyId, DeclarationType, BdayCause, FromDate, ToDate, FinancialYear);
            return View(lstDonate);
        }

        public ActionResult AdaptionRPT()
        {

            //List<FinancialYearModel> listFinanceYear = new List<FinancialYearModel>();
            //listFinanceYear.Add(new FinancialYearModel() { FinancialYear = "2021-2022" });
            //listFinanceYear.Add(new FinancialYearModel() { FinancialYear = "2022-2023" });
            //listFinanceYear.Add(new FinancialYearModel() { FinancialYear = "2023-2024" });
            //listFinanceYear.Add(new FinancialYearModel() { FinancialYear = "2024-2025" });

            List<FinancialYearModel> listFinanceYear = EightyGDAL.GetFinancialYearsFrom2017();
            ViewBag.ListFinanceYearBDayRpt = listFinanceYear;

            DataTable dtBday = objDobnateDal.GetAddaptionCausList();
            if (dtBday.Rows.Count > 0)
            {
                List<AddaptionCause> lstAddaptionCauses = new List<AddaptionCause>();
                foreach (DataRow dr in dtBday.Rows)
                {
                    AddaptionCause objCause = new AddaptionCause();
                    objCause.Cause = dr["Cause"].ToString();
                    lstAddaptionCauses.Add(objCause);
                }
                ViewBag.AddaptionCauseList = lstAddaptionCauses;
            }

            //ViewBag.FinancialYearList = objDobnateDal.GetFinancialYear();

            long SurveyId = 12;
            string DeclarationType = "OneTime";
            string BdayCause = "";
            string FromDate = "";
            string ToDate = "";
            string FinancialYear = "";

            if (TempData["ResultMessage"] != null)
            {
                ViewBag.ResultMsg = TempData["ResultMessage"];
                TempData["ResultMessage"] = null;
            }
            var lstDonate = objCSRDal.Get_AdaptionCauseRpt(SurveyId, DeclarationType, BdayCause, FromDate, ToDate, FinancialYear);
            return View(lstDonate);
        }
        public ActionResult SearchByBdayCause(string BdayCause = null, string FromDate = null, string ToDate = null, string FinancialYear=null)
        {
            long SurveyId = 3;
            string DeclarationType = "OneTime";
            if (TempData["ResultMessage"] != null)
            {
                ViewBag.ResultMsg = TempData["ResultMessage"];
                TempData["ResultMessage"] = null;
            }
            var lstBdayCauseData = objCSRDal.Get_BdayCauseRpt(SurveyId, DeclarationType, BdayCause, FromDate, ToDate, FinancialYear);
            return PartialView("BdayData", lstBdayCauseData);
        }
        public ActionResult SearchByAdaptionCause(string BdayCause = null, string FromDate = null, string ToDate = null, string FinancialYear = null)
        {
            long SurveyId = 12;
            string DeclarationType = "OneTime";
            if (TempData["ResultMessage"] != null)
            {
                ViewBag.ResultMsg = TempData["ResultMessage"];
                TempData["ResultMessage"] = null;
            }
            var lstBdayCauseData = objCSRDal.Get_AdaptionCauseRpt(SurveyId, DeclarationType, BdayCause, FromDate, ToDate, FinancialYear);
            return PartialView("AdaptionData", lstBdayCauseData);
        }



    }
}