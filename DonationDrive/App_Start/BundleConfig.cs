using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Optimization;

namespace DonationDrive.App_Start
{
    public class BundleConfig
    {
        public static void RegisterBundles(BundleCollection bundles)
        {
            string CsJS = "~/Scripts/";
            string Cscss = "~/Content/";
            string Cstoastr = "~/Content/toastr/";

            bundles.Add(new ScriptBundle("~/bundles/jquery")
                .Include(CsJS + "jquery-3.7.1.min.js")
                .Include(Cstoastr + "toastr.js"));

            bundles.Add(new ScriptBundle("~/bundles/lib")
                .Include(CsJS + "bootstrap.min.js")
                .Include(CsJS + "popper.min.js")
                .Include(CsJS + "jquery.dataTables.min.js")
                .Include(CsJS + "dataTables.responsive.min.js")
                .Include(CsJS + "jquery.validate.js")
                .Include(CsJS + "jquery.validate.unobtrusive.js")
                .Include(CsJS + "jquery-ui.js")
                .Include(CsJS + "dataTables.fixedHeader.min.js")
                .Include(CsJS + "DonationDrive.js"));


            bundles.Add(new StyleBundle("~/Content/css")
                .Include(Cscss + "bootstrap.min.css")
                .Include(Cscss + "customstyle.css")
                .Include(Cscss + "dataTables.bootstrap.min.css")
                .Include(Cscss + "font-awesome.min.css")
                //.Include(Cscss + "font-awesome.css")
                .Include(Cscss + "jquery-ui.css")
                .Include(Cscss + "jquery.dataTables.min.css")
                .Include(Cscss + "responsive.dataTables.css")
                .Include(Cscss + "fixedHeader.dataTables.min.css")
                .Include(Cstoastr + "toastr.css")
                .Include(Cscss + "DonationDrive.css"));
        }
    }
}