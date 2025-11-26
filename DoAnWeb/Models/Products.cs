using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace DoAnWeb.Models
{
    public class Products
    {
        public int ProductID { get; set; }
        public string NamePro { get; set; }
        public string DecriptionPro { get; set; }
        public string IDCate { get; set; }
        public decimal Price { get; set; }
        public string ImagePro { get; set; }
    }
}