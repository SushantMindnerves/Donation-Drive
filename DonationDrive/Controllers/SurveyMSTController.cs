using DonationDrive.App_Start;
using DonationDrive.DAL;
using DonationDrive.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace DonationDrive.Controllers
{
    [AuthFilter]
    public class SurveyMSTController : Controller
	{
		SurveyMSTDAL objDal = new SurveyMSTDAL();
		// GET: SurveyMST
		public ActionResult Index()
		{
			if (TempData["ResultMessage"] != null)
			{
				ViewBag.ResultMsg = TempData["ResultMessage"];
				TempData["ResultMessage"] = null;
			}
			var lstJob = objDal.Get_SurveyMasterList();
			return View(lstJob);
		}
		public ActionResult Create(long SurveyId = 0)
		{
			SurveyModel objJob = new SurveyModel();
			objJob.SurveyId = SurveyId;
			if (TempData["ResultMessage"] != null)
			{
				ViewBag.ResultMsg = TempData["ResultMessage"];
				TempData["ResultMessage"] = null;
			}
			if (SurveyId > 0)
				objJob = objDal.Get_SurveyMasterList(SurveyId).FirstOrDefault();
			return View(objJob);
		}
		
		[HttpPost]
		public ActionResult CreateSurvey(SurveyModel _Survey)
		{
			ClsResponse objRes = new ClsResponse();
            if (ModelState.IsValid)
            {
                try
                {
                    UserInfo usr = (UserInfo)HttpContext.Session["__DonateUser"];
                    _Survey.CreatedBy = usr.DomainID;
                    objDal = new SurveyMSTDAL();

                    var res = objDal.CreateUpdateSurveyMaster(_Survey);

                    if (res == 0)
                    {
						objRes.IsSuccess = true;
						objRes.Msg = "Record Already Exists";
                    }
                    else
                    {
                        if (res ==1)
                        {
                            objRes.IsSuccess = true;
                            objRes.Msg = "Record Saved Successfully";
                        }
                        else if (res == 2)
                        {
                            objRes.IsSuccess = true;
                            objRes.Msg = "Record Update Successfully";
                        }
                        else
                        {
                            objRes.Msg = "Error during submiting Record!!!";
                        }
                    }

                }
                catch (Exception ex)
                {
                    objRes.Msg = ex.Message;
                }
                TempData["ResultMessage"] = objRes;
            }

            string ReturnPage = string.Empty;
            if (objRes.Msg == "Record Saved Successfully")
            {
                ReturnPage = "Index";
            }
            else if(objRes.Msg == "Record Already Exists")
            {
                ReturnPage = "Create";
            }
            return RedirectToAction(ReturnPage);
        }



	}
}