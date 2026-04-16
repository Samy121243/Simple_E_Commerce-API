using Api_Course2.Data;
using Api_Course2.Data.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Api_Course2.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    //[Authorize]
    public class OrderController : ControllerBase
    {
        private readonly AppDnContext _context;

        public OrderController(AppDnContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult DisplayOrders()
        {
            var oredrs = _context.Orders.ToArray();
            return Ok(oredrs);
        }

        [HttpPost]
        public IActionResult InsertOrder(Order order)
        {
            _context.Orders.Add(order);
            _context.SaveChanges();
            return Ok(order);
        }
    }
}
