using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations.Schema;

namespace ADOExample.Models
{
    public class Product
    {
        [Key]
        public int productID { get; set; }
        [Required]
        [DisplayName("Product Name")]//I don't know why we using this
        public string ProductName { get; set; }
        [Required]
        public decimal Price { get; set; }
        [Required]
        public int Qty { get; set; }
        public string Remarks { get; set; }
        [Required]
        [DisplayName("Country")]
        public int CountryID { get; set; }

        [Required]
        [DisplayName("State")]
        public int StateID { get; set; }

        [Required]
        [DisplayName("City")]
        public int CityID { get; set; }

        [NotMapped] // Don't map to DB unless you store the file path separately
        public HttpPostedFileBase File { get; set; }

        public string FilePath { get; set; } // optional: to store the file path or name
        [NotMapped]
        public string CountryName { get; set; }
        [NotMapped]
        public string StateName { get; set; }
        [NotMapped]
        public string CityName { get; set; }
    }

    public class Country
    {
        public int CountryID { get; set; }
        public string CountryName { get; set; }
    }

    public class State
    {
        public int StateID { get; set; }
        public string StateName { get; set; }
        public int CountryID { get; set; }
    }

    public class City
    {
        public int CityID { get; set; }
        public string CityName { get; set; }
        public int StateID { get; set; }
    }


}