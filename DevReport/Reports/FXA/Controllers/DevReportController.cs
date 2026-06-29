using DevExpress.XtraReports.UI;
using DevReport.Reports.FXA.DevReports;
using Logix.Application.Interfaces.IServices.BCM;
using Logix.Domain.BCM.Crises;
using Microsoft.AspNetCore.Mvc;


namespace Logix.DevReport.Reports.FXA.Controllers
{
   
    public class DevReportController : Controller
    {
        //private readonly IBCMCrisesServiceManager bCMCrisesServiceManager;

        public DevReportController()
        {
            //this.bCMCrisesServiceManager = bCMCrisesServiceManager;
        }


        [HttpGet]
        public async Task<IActionResult> GetCriseEventDetails(long id)
        {
            try
            {
                XtraReport myReport = new CriseEventDetails();
                List<BcmCmpCriseEventVw> testRptDS = new();

                // get data by service


                myReport.DataSource = testRptDS;

                ViewData["ReportName"] = myReport;
                return View("~/Views/_ReportViewer.cshtml");
            }
            catch (Exception exp)
            {
                ViewData["RptException"] = exp.Message;
                return View("~/Views/_ReportViewerError.cshtml");
            }

        }

        [HttpGet]
        public async Task<IActionResult> DevReport_Viewer()
        {
            try
            {
                XtraReport myReport = new CriseEventDetails();
                List<BcmCmpCriseEventVw> testRptDS = new();

                // get data by service

                
                myReport.DataSource = testRptDS;

                ViewData["ReportName"] = myReport;
                return View("~/Views/_ReportViewer.cshtml");
            }
            catch (Exception exp)
            {
                ViewData["RptException"] = exp.Message;
                return View("~/Views/_ReportViewerError.cshtml");
            }
        }

    }
}
