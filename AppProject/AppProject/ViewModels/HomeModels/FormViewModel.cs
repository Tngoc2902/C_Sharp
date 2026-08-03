using AppProject.Models;
using System.Collections.Generic;

namespace AppProject.ViewModels
{
    public class ProductsFormViewModel
    {
        public Product Product { get; set; }
        public List<Category> Categories { get; set; }
        public List<Brand> Brands { get; set; }
    }
}
