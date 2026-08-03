using AppProject.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace AppProject.Controllers
{
    public class CategoryController : Controller
    {
        private managerStoreEntities db = new managerStoreEntities();
        // GET: Category
        public ActionResult Index()
        {
            {
                
                List<Category> categories = db.Categories.ToList();
                return View(categories);
            }
        }
    }
}