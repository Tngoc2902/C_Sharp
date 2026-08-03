using Microsoft.AspNetCore.Mvc;
using WebApplication1.Application.DTOs;
using WebApplication1.Domain.Entities;
using WebApplication1.Domain.Services;

namespace WebApplication1.Api.Controller
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductionOrderController(ProductionOrderService service, ILogger<ProductionOrderController> logger)
        : ControllerBase
    {
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateProductOrderRequest request)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var id = await service.CreateProductOrderAsync(
                request.OrderCode,
                request.Items.Select(i => (i.ProductCode, i.ProductName, i.ContactId)).ToList()
            );

            logger.LogInformation("ProductionOrder created: {Id}", id);
            return CreatedAtAction(nameof(GetById), new { id }, new { id });
        }


        [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(long))]

        [HttpPost]
        public async Task<IActionResult> GetProductionItemResponse()
        {
            var orders = await service.GetAllAsync();
            return Ok(orders);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id, ProductionItem productionItem)
        {
            var order = await service.GetByIdAsync(id);
            if (order == null) return NotFound();

            return Ok(order);
        }

        [HttpPatch("{id}/status")]
        public async Task<IActionResult> UpdateStatus(Guid id)
        {
            var success = await service.UpdateOrderStatusAsync(id);
            return success ? NoContent() : NotFound();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var success = await service.DeleteOrderAsync(id);
            return success ? NoContent() : NotFound();
        }
    }
}
