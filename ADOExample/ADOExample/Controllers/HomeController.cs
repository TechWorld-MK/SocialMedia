using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using ADOExample.DAL;
using ADOExample.Models;

using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.IO;
using System.Web.Hosting;

namespace ADOExample.Controllers
{
    public class HomeController : Controller
    {

        string constring = ConfigurationManager.ConnectionStrings["Adoconnectionstring"].ToString();
        ProductDAL PD = new ProductDAL();

        public ActionResult Index()
        {
            return View();
        }

        public ActionResult Leave(Models.LeaveForm Leave)
        {
            //ViewBag.Message = "Your application description page.";

            //return View();
            try
            {
                if (ModelState.IsValid)
                {
                    // TODO: Add insert logic here
                    bool isinserted = false;
                    if (ModelState.IsValid)
                    {

                        isinserted = PD.InsertLeave(Leave);
                        if (isinserted)
                        {
                            TempData["SuccessMsg"] = "Product Saved Successfully";
                        }
                        else
                        {
                            TempData["ErrorMsg"] = "Product Not Saved !!!!";
                        }
                    }

                }
                return View();
            }
            catch (Exception ex)
            {
                TempData["ErrorMsg"] = ex.ToString();
                return View();
            }

        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Your contact page.";

            return View();
        }
    }
}