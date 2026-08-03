using AppProject.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace AppProject.ViewModels
{
    public class HomePagedViewModel
    {
        public List<HomeDtoApi> products { get; set; }
        public int Page { get; set; }
        public int TotalPages { get; set; }
        public string SortColumn { get; set; }
        public string IconClass { get; set; }
        public List<Product> Products { get; set; }
        public string Search { get; set; }
    }

    public class ProductPageViewModel
    {
        public int Page { get; set; }
        public int TotalPages { get; set; }
        public string SortColumn { get; set; }
        public string IconClass { get; set; }

    }
}