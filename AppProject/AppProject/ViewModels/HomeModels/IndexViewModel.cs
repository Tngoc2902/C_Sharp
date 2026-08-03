using AppProject.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace AppProject.ViewModels
{
    public class IndexViewModel
    {
        public List<Product> Products { get; set; }
        public string Search { get; set; }
    }
}