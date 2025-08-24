using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations.Schema;

namespace ADOExample.Models
{
    public class LeaveForm
    {

        [Key]
        public int id { get; set; }
        [Required]
        [DisplayName("Name")]//To Display the name Like Alias Name
        public string name { get; set; }
        [Required]
        [DisplayName("Department")]
        public string dept { get; set; }
        [Required]
        [DisplayName("Type Of Leave")]
        public string typeofleave { get; set; }
        [DisplayName("Days")]
        [Required]
        public string days { get; set; }
        [DisplayName("From Date")]
        [DataType(DataType.Date)]
        public DateTime? FromDate { get; set; }
        [DisplayName("To Date")]
        [DataType(DataType.Date)]
        public DateTime? ToDate { get; set; }
        [Required]
        public string Reason { get; set; }
   
    }
}