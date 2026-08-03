using AppProject.Models;
using AppProject.Service;
using AppProject.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Mvc;
using ActionResult = System.Web.Mvc.ActionResult;
using HttpGetAttribute = Microsoft.AspNetCore.Mvc.HttpGetAttribute;

namespace AppProject.Controllers
{
    public class HomeController : Controller
    {
        private List<HomeDtoApi> homeAPI = new List<HomeDtoApi>();
        public async Task<ActionResult> Index(int page = 1, string sortColumn = "", string iconClass = "")
        {


            using (HttpClient client = new HttpClient())
            {
                HttpResponseMessage response = await client.GetAsync("https://dummyjson.com/products");
                if (response.IsSuccessStatusCode)
                {
                    string json = await response.Content.ReadAsStringAsync();
                    var apiResponse = JsonConvert.DeserializeObject<HomeApiResponse>(json);
                    homeAPI = apiResponse.products;
                }
            }

            int pageSize = 5;
            int totalPages = (int)Math.Ceiling((double)homeAPI.Count / pageSize);
            var pagedHome = homeAPI.Skip((page - 1) * pageSize).Take(pageSize).ToList();

            var viewModel = new HomePagedViewModel
            {
                products = pagedHome,
                Page = page,
                TotalPages = totalPages,
                SortColumn = sortColumn,
                IconClass = iconClass
            };

            return View(viewModel);
        }

        [HttpGet("{ProductId}")]
        public ActionResult<Product> GetProductApi(int id)
        {
            var pro = ProductService.Get(id);


            return pro;
        }

    }
}
