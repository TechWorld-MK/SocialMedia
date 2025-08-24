using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using ADOExample.Models;
using System.Web.Mvc;

namespace ADOExample.DAL
{
    public class ProductDAL
    {
        string constring = ConfigurationManager.ConnectionStrings["Adoconnectionstring"].ToString();
        #region GetProduct
        public List<Product> GetAllProducts()
        {
            List<Product> productlist = new List<Product>();
            try
            {

                using (SqlConnection con = new SqlConnection(constring))
                {
                    SqlCommand cmd = new SqlCommand("sp_getallproducts", con);
                    cmd.CommandType = CommandType.StoredProcedure;

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();

                    con.Open();
                    da.Fill(dt);
                    con.Close();
                    foreach (DataRow dr in dt.Rows)
                    {
                        productlist.Add(new Product
                        {
                            productID = Convert.ToInt32(dr["productID"]),
                            ProductName = dr["ProductName"].ToString(),
                            Price = Convert.ToDecimal(dr["Price"]),
                            Qty = Convert.ToInt32(dr["Qty"]),
                            Remarks = dr["Remarks"].ToString(),
                            FilePath = dr["FilePath"].ToString()
                        }); ;
                    }

                }
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
            return productlist;
        }
        #endregion

        #region InsertProduct
        public bool InsertProduct(Product Pro)
        {
            try
            {
                int id = 0;
                using (SqlConnection con = new SqlConnection(constring))
                {
                    SqlCommand cmd = new SqlCommand("sp_insertproducts", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@ProductName", Pro.ProductName);
                    cmd.Parameters.AddWithValue("@Price", Pro.Price);
                    cmd.Parameters.AddWithValue("@Qty", Pro.Qty);
                    cmd.Parameters.AddWithValue("@Remarks", Pro.Remarks);
                    cmd.Parameters.AddWithValue("@CountryID", Pro.CountryID);
                    cmd.Parameters.AddWithValue("@StateID", Pro.StateID);
                    cmd.Parameters.AddWithValue("@CityID", Pro.CityID);
                    cmd.Parameters.AddWithValue("@FilePath", Pro.FilePath ?? (object)DBNull.Value);

                    con.Open();
                    id = cmd.ExecuteNonQuery();
                    con.Close();
                }
                if (id > 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception ex)
            {

                ex.ToString();
            }
            return false;
        }

        public bool InsertLeave(LeaveForm Leave)
        {
            try
            {
                int id = 0;
                using (SqlConnection con = new SqlConnection(constring))
                {
                    SqlCommand cmd = new SqlCommand("sp_InsertLeaveForm", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Name", Leave.name);
                    cmd.Parameters.AddWithValue("@dept", Leave.dept);
                    cmd.Parameters.AddWithValue("@typeofleave", Leave.typeofleave);
                    cmd.Parameters.AddWithValue("@days", Leave.days);
                    cmd.Parameters.AddWithValue("@datefrom", Leave.datefrom);
                    cmd.Parameters.AddWithValue("@dateto", Leave.dateto);
                    cmd.Parameters.AddWithValue("@Reason", Leave.Reason);
                    

                    con.Open();
                    id = cmd.ExecuteNonQuery();
                    con.Close();
                }
                if (id > 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception ex)
            {

                ex.ToString();
            }
            return false;
        }
        #endregion

        public List<Product> GetProductsbyID(int productID)
        {
            List<Product> productlist = new List<Product>();
            try
            {

                using (SqlConnection con = new SqlConnection(constring))
                {
                    SqlCommand cmd = new SqlCommand("sp_getproductbyID", con);
                    cmd.Parameters.AddWithValue("@productID", productID);
                    cmd.CommandType = CommandType.StoredProcedure;

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();

                    con.Open();
                    da.Fill(dt);
                    con.Close();
                    foreach (DataRow dr in dt.Rows)
                    {
                        productlist.Add(new Product
                        {
                            productID = Convert.ToInt32(dr["productID"]),
                            ProductName = dr["ProductName"].ToString(),
                            Price = Convert.ToDecimal(dr["Price"]),
                            Qty = Convert.ToInt32(dr["Qty"]),
                            Remarks = dr["Remarks"].ToString(),
                            CountryID = Convert.ToInt32(dr["productID"]),
                            StateID = Convert.ToInt32(dr["StateID"]),
                            CityID = Convert.ToInt32(dr["CityID"]),
                            CountryName = dr["CountryName"].ToString(),
                            StateName = dr["StateName"].ToString(),
                            CityName = dr["CityName"].ToString(),

                            FilePath = dr["FilePath"].ToString()
                        }); ;
                    }

                }
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
            return productlist;
        }

        public bool UpdateProduct(Product Pro)
        {
            int id = 0;
            using (SqlConnection con = new SqlConnection(constring))
            {
                SqlCommand cmd = new SqlCommand("sp_UpdateProducts", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@productID", Pro.productID);
                cmd.Parameters.AddWithValue("@ProductName", Pro.ProductName);
                cmd.Parameters.AddWithValue("@Price", Pro.Price);
                cmd.Parameters.AddWithValue("@Qty", Pro.Qty);
                cmd.Parameters.AddWithValue("@Remarks", Pro.Remarks);
                con.Open();
                id = cmd.ExecuteNonQuery();
                con.Close();
            }
            if (id > 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public string DeleteProduct(int productID)
        {
            string result = "";
            try
            {
                using (SqlConnection con = new SqlConnection(constring))
                {
                    SqlCommand cmd = new SqlCommand("sp_DeleteProducts", con);
                    cmd.Parameters.AddWithValue("@productID", productID);
                    cmd.Parameters.Add("@UserMessage", SqlDbType.VarChar, 50).Direction = ParameterDirection.Output;
                    cmd.CommandType = CommandType.StoredProcedure;
                    con.Open();
                    cmd.ExecuteNonQuery();
                    result = cmd.Parameters["@UserMessage"].Value.ToString();
                    con.Close();
                }
                return result;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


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

        private JsonResult Json(List<Country> countries, JsonRequestBehavior allowGet)
        {
            throw new NotImplementedException();
        }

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

        private JsonResult Json(List<State> states, JsonRequestBehavior allowGet)
        {
            throw new NotImplementedException();
        }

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

        private JsonResult Json(List<City> cities, JsonRequestBehavior allowGet)
        {
            throw new NotImplementedException();
        }
    }

}