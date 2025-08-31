using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using siparisYonetim.Data;
using siparisYonetim.DTOs;
using siparisYonetim.Models;

namespace siparisYonetim.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrdersController : ControllerBase
    {
        private readonly SiparisYonetimContext _context;

        public OrdersController(SiparisYonetimContext context)
        {
            _context = context;
        }

        [HttpPost]
        public IActionResult CreateOrder([FromBody] OrderCreateDto request)
        {
            var order = new Order
            {
                CustomerName = request.CustomerName,
                Items = new List<OrderItem>()
            };

            foreach (var item in request.Items)
            {
                var product = _context.Products.Find(item.ProductId);
                if (product == null)
                    return NotFound("Ürün bulunamadı: " + item.ProductId);

                if (product.Stock < item.Quantity)
                    return BadRequest("Stok yetersiz: " + product.Name);

                product.Stock -= item.Quantity;

                order.Items.Add(new OrderItem
                {
                    ProductId = item.ProductId,
                    Quantity = item.Quantity
                });
            }

            _context.Orders.Add(order);
            _context.SaveChanges();

            return Ok(new { Message = "Sipariş oluşturuldu", OrderId = order.Id });
        }

        [HttpGet]
        public IActionResult GetOrders()
        {
            var orders = _context.Orders
                .Include(o => o.Items)
                .ThenInclude(i => i.Product)
                .ToList();

            return Ok(orders);
        }

        [HttpGet("{id}")]
        public IActionResult GetOrderById(int id)
        {
            var order = _context.Orders
                .Include(o => o.Items)
                .ThenInclude(i => i.Product)
                .FirstOrDefault(o => o.Id == id);

            if (order == null)
                return NotFound("Sipariş bulunamadı");

            return Ok(order);
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteOrder(int id)
        {
            var order = _context.Orders
                .Include(o => o.Items)
                .FirstOrDefault(o => o.Id == id);

            if (order == null)
                return NotFound("Sipariş bulunamadı");

            foreach (var item in order.Items)
            {
                var product = _context.Products.Find(item.ProductId);
                if (product != null)
                    product.Stock += item.Quantity;
            }

            _context.Orders.Remove(order);
            _context.SaveChanges();

            return Ok("Sipariş silindi");
        }
    }
}