using AppProject.Models;
using AppProject.ViewModels;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using System.Web.UI;
namespace AppProject.Controllers
{
    public class ProductsController : Controller
    {
        private managerStoreEntities db = new managerStoreEntities();
        public ActionResult Index(string search = "", int page = 1, string sortColumn = "", string iconClass = "")
        {
            int pageSize = 5;

            var filteredProducts = db.Products
                .Where(p => p.ProductName.Contains(search))
                .ToList();

            int totalPages = (int)Math.Ceiling((double)filteredProducts.Count / pageSize);

            var pagedProducts = filteredProducts
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();
            var viewModel = new HomePagedViewModel
            {
                Products = pagedProducts,
                Page = page,
                TotalPages = totalPages,
                SortColumn = sortColumn,
                IconClass = iconClass,
                Search = search
            };

            return View(viewModel);
        }

        public ActionResult Create()
        {
            managerStoreEntities db = new managerStoreEntities();
            var viewModel = new ProductsFormViewModel
            {
                Product = new Product(),
                Categories = db.Categories.ToList(),
                Brands = db.Brands.ToList()
            };

            return View(viewModel);
        }

        [HttpPost]
        public ActionResult Create(Product product, HttpPostedFileBase imageFile)
        {
            if (!ModelState.IsValid)
            {
                var viewModel = new ProductsFormViewModel
                {
                    Product = product,
                    Categories = db.Categories.ToList(),
                    Brands = db.Brands.ToList()
                };
                return View(viewModel);
            }

            db.Products.Add(product);
            db.SaveChanges();

            return RedirectToAction("Index");
        }

        public ActionResult Edit(int? id)
        {
            var product = db.Products.Find(id);
            if (product == null)
                return HttpNotFound();

            var viewModel = new ProductsFormViewModel
            {
                Product = product,
                Categories = db.Categories.ToList(),
                Brands = db.Brands.ToList()
            };

            return View(viewModel);
        }

        [HttpPost]
        public ActionResult Edit(Product p, HttpPostedFileBase imageFile)
        {
            if (!ModelState.IsValid)
            {
                var viewModel = new ProductsFormViewModel
                {
                    Product = p,
                    Categories = db.Categories.ToList(),
                    Brands = db.Brands.ToList()
                };
                return View("Edit", viewModel);
            }

            var pro = db.Products.Where(row => row.ProductID == p.ProductID).FirstOrDefault();

            pro.ProductName = p.ProductName;
            pro.Price = p.Price;
            pro.DateOfPurchase = p.DateOfPurchase;
            pro.AvailabilityStatus = p.AvailabilityStatus;
            pro.Active = p.Active;
            pro.BrandID = p.BrandID;
            pro.CategoryID = p.CategoryID;

            db.SaveChanges();
            return RedirectToAction("Index");
        }

        public ActionResult Delete(int id)
        {
            var product = db.Products.Find(id);
            if (product == null) return HttpNotFound();

            db.Products.Remove(product);
            db.SaveChanges();

            return RedirectToAction("Index");
        }

    }
}