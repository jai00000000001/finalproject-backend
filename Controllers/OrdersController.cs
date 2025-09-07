using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TruYum.Api.Data;
using TruYum.Api.Models;

namespace TruYum.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrdersController : ControllerBase
    {
        private readonly AppDbContext _db;
        public OrdersController(AppDbContext db) { _db = db; }

        // 🔹 Place a new order
        [HttpPost]
        public async Task<IActionResult> PlaceOrder([FromBody] Order order)
        {
            if (order == null || order.Items == null || order.Items.Count == 0)
                return BadRequest("Order must contain at least one item");

            foreach (var item in order.Items)
            {
                if (item.Quantity <= 0) item.Quantity = 1;   // default quantity = 1
                if (item.Price <= 0) return BadRequest($"Invalid price for {item.Name}");
            }

            order.PlacedAt = DateTime.UtcNow;
            order.Status = "Confirmed";

            _db.Orders.Add(order);
            await _db.SaveChangesAsync();

            return Ok(new
            {
                message = "Order placed successfully ✅",
                orderId = order.Id,
                status = order.Status,
                placedAt = order.PlacedAt,
                eta = $"{order.EstimatedMinutes} minutes",
                deliveryPartner = new
                {
                    name = order.DeliveryPartner ?? "Ravi Kumar",
                    phone = order.DeliveryPhone ?? "+91-9876543210",
                    vehicle = order.DeliveryVehicle ?? "Bike - KA01AB1234"
                }
            });
        }

        // 🔹 Get single order by Id
        [HttpGet("{id}")]
        public async Task<IActionResult> GetOrder(int id)
        {
            var order = await _db.Orders
                .Include(o => o.Items)
                .FirstOrDefaultAsync(o => o.Id == id);

            if (order == null) return NotFound("Order not found");

            return Ok(order);
        }

        // 🔹 Get all orders (for Admin)
        [HttpGet]
        public async Task<IActionResult> GetAllOrders()
        {
            var orders = await _db.Orders
                .Include(o => o.Items)
                .OrderByDescending(o => o.PlacedAt)
                .ToListAsync();

            return Ok(orders);
        }
    }
}
