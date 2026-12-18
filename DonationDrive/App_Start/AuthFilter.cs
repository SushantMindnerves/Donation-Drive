using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace DonationDrive.App_Start
{
    public class AuthFilter : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            var request = filterContext.HttpContext.Request;
            var response = filterContext.HttpContext.Response;

            if (HttpContext.Current.Session["__DonateUser"] != null)
            {
                base.OnActionExecuting(filterContext);
            }
            else
            {
                if (request.IsAjaxRequest())
                    response.StatusCode = 509;

                else
                    filterContext.Result = new RedirectResult(ConfigurationManager.AppSettings["redirectToHome"].ToString());
            }
        }
    }
}