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
    public class ProductController : Controller
    {
        string constring = ConfigurationManager.ConnectionStrings["Adoconnectionstring"].ToString();
        ProductDAL PD = new ProductDAL();
        // GET: Product
        public ActionResult Index()
        {
            var productlist = PD.GetAllProducts();
            if (productlist.Count == 0)
            {
                TempData["NoRecords"] = "No Records Found";
            }
            return View(productlist);
        }

        // GET: Product/Details/5
        public ActionResult Details(int id)
        {
            var products = PD.GetProductsbyID(id).FirstOrDefault();//here we write firstordefault for to achive the genericclass error fix
            if (products == null)
            {
                TempData["Infomsg"] = "product is not availble with id" + id.ToString();
                return RedirectToAction("Index");
            }
            return View(products);
        }

        // GET: Product/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Product/Create
        [HttpPost]
        public ActionResult Create(Models.Product Prod)
        {
            try
            {
                if (ModelState.IsValid)
                {
                   
                    if (Prod.File != null && Prod.File.ContentLength > 0)
                    {
                        string fileName = Path.GetFileName(Prod.File.FileName);
                        string uploadPath = HostingEnvironment.MapPath("~/Uploads/");

                        // Ensure the folder exists
                        if (!Directory.Exists(uploadPath))
                        {
                            Directory.CreateDirectory(uploadPath);
                        }

                        string fullPath = Path.Combine(uploadPath, fileName);
                        Prod.File.SaveAs(fullPath);
                        //Prod.FilePath = "~/"+ fileName;
                      Prod.FilePath = "/Uploads/" + fileName; // To save in DB
                    }

                    // TODO: Add insert logic here
                    bool isinserted = false;
                    if (ModelState.IsValid)
                    {

                        isinserted = PD.InsertProduct(Prod);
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
                return RedirectToAction("Index");
            }
            catch(Exception ex)
            {
                TempData["ErrorMsg"] = ex.ToString();
                return View();
            }
        }




        [HttpGet]
        public JsonResult GetCountries()
        {
            List<Country> countries = new List<Country>();
            using (SqlConnection con = new SqlConnection(constring))
            {
                SqlCommand cmd = new SqlCommand("sp_GetCountries", con);
                cmd.CommandType = CommandType.StoredProcedure;
                con.Open();
                SqlDataReader rdr = cmd.ExecuteReader();
                while (rdr.Read())
                {
                    countries.Add(new Country
                    {
                        CountryID = Convert.ToInt32(rdr["CountryID"]),
                        CountryName = rdr["CountryName"].ToString()
                    });
                }
            }
            return Json(countries, JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public JsonResult GetStates(int countryID)
        {
            List<State> states = new List<State>();
            using (SqlConnection con = new SqlConnection(constring))
            {
                SqlCommand cmd = new SqlCommand("sp_GetStatesByCountryID", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@CountryID", countryID);
                con.Open();
                SqlDataReader rdr = cmd.ExecuteReader();
                while (rdr.Read())
                {
                    states.Add(new State
                    {
                        StateID = Convert.ToInt32(rdr["StateID"]),
                        StateName = rdr["StateName"].ToString()
                    });
                }
            }
            return Json(states, JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public JsonResult GetCities(int stateID)
        {
            List<City> cities = new List<City>();
            using (SqlConnection con = new SqlConnection(constring))
            {
                SqlCommand cmd = new SqlCommand("sp_GetCitiesByStateID", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@StateID", stateID);
                con.Open();
                SqlDataReader rdr = cmd.ExecuteReader();
                while (rdr.Read())
                {
                    cities.Add(new City
                    {
                        CityID = Convert.ToInt32(rdr["CityID"]),
                        CityName = rdr["CityName"].ToString()
                    });
                }
            }
            return Json(cities, JsonRequestBehavior.AllowGet);
        }
        


        // GET: Product/Edit/5
        public ActionResult Edit(int id)
        {
            var products = PD.GetProductsbyID(id).FirstOrDefault();//here we write firstordefault for to achive the genericclass error fix
            if (products == null)
            {
                TempData["Infomsg"] = "product is not availble with id" + id.ToString();
                return RedirectToAction("Index");
            }
            return View(products);
        }



        // POST: Product/Edit/5
        [HttpPost]
        public ActionResult Edit(Models.Product product)
        {
            try
            {
                // TODO: Add update logic here
                if (ModelState.IsValid)
                {
                    bool isupdated = PD.UpdateProduct(product);
                    if (isupdated)
                    {
                        TempData["SuccessMsg"] = "Product Updated Successfully";
                    }
                    else
                    {
                        TempData["ErrorMsg"] = "Product Not updated !!!!";
                    }
                }
                return RedirectToAction("Index");
            }
            catch(Exception ex)
            {
                ex.ToString();
                return View();
            }
        }

        // GET: Product/Delete/5
        public ActionResult Delete(int id)
        {
            var products = PD.GetProductsbyID(id).FirstOrDefault();//here we write firstordefault for to achive the genericclass error fix
            if (products == null)
            {
                TempData["Infomsg"] = "product is not availble with id" + id.ToString();
                return RedirectToAction("Index");
            }
            return View(products);
            
        }

        // POST: Product/Delete/5
        [HttpPost,ActionName("Delete")]
        public ActionResult DeleteConfirmation(int id)
        {
            try
            {
                string result = PD.DeleteProduct(id);
                if (result.Contains("deleted"))
                {
                    TempData["SuccessMsg"] = "Product deleted Successfully";
                }
                else
                {
                    TempData["ErrorMsg"] = "Product Not deleted !!!!";
                }
                // TODO: Add delete logic here

                return RedirectToAction("Index");
            }
            catch(Exception ex)
            {
                ex.ToString();
                return View();
            }
        }
    }
}
