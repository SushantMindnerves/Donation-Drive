using DonationDrive.DAL;
using System;
using System.Configuration;
using System.Security.Principal;
using System.Web.Mvc;

namespace DonationDrive.Controllers
{
    public class AuthController : Controller
    {
        // GET: Auth
        //public ActionResult Index(string DomainId)
        public ActionResult Index(string DomainId= "")
        {
            string url = string.Empty;
            if (string.IsNullOrEmpty(DomainId))
            {
                DomainId = getUser();
            }

            if (!string.IsNullOrEmpty(DomainId))
            {
                UserDal objusr = new UserDal();
                var user = objusr.GetLoggedUserInfo(DomainId);
                if (string.IsNullOrEmpty(user.EmailId))
                {
                    url = Request.RawUrl + "/Error/accessdenied";
                }
                else
                {
                    Session["__DonateUser"] = user;
                    url = Request.RawUrl + "/Donate";
                }
            }
            else
                url = ConfigurationManager.AppSettings["redirectToHome"].ToString();
            return Content(url);
        }
          
        public ActionResult LogoutIJP()
        {
            Session["__DonateUser"] = null;
            return RedirectToAction("Index", "Donate");
        }
        public string getUser()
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