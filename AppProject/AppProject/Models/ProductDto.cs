using System;
using System.Collections.Generic;
using System.Drawing.Printing;

namespace AppProject.Models
{
    public class HomeDtoApi
    {
        public int id { get; set; }
        public string title { get; set; }
        public decimal price { get; set; }
        public string category { get; set; }
        public List<string> images { get; set; }
        public string description { get; set; }
    }

    public class HomeApiResponse
    {
        public List<HomeDtoApi> products { get; set; }
        public int Page { get; set; }
        public int PageSize { get; set; }
        public int Total { get; set; }
        public int TotalPages => (int)Math.Ceiling((double)products.Count / PageSize);
    }

}
