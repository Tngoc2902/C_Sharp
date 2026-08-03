using DotFramework.Infra.Web.API.Controller;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Net.Mime;
using WebApplication4.Controllers;
using WebApplication4.Extensions;
using WebApplication4.Models.ProductionSystem;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;

namespace WebApplication4.Controllers
{
    [Route(ApiSet.ProductsSystem)]
    [Produces(MediaTypeNames.Application.Json)]
    [Authorize]
    public class ProductSystemController : ApiControllerBase
    {
        private readonly ILogger<ProductSystemController> _logger;
        private static List<Products> _products = new List<Products>();
        public ProductSystemController(ILogger<ProductSystemController> longger)
        {
            _logger = longger;
        }

        [HttpPost(Name = "ProductsSystem")]
        public async Task<ActionResult> CreateProductionItem([FromBody] CreateProductionItemRequest request)
        {
            if (request == null) return BadRequest();
            _logger.Equals(_products);
            return Ok(new { message = "Product created", _products });
        }
    }
}
