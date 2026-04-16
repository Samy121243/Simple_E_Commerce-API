using Api_Course2.Data;
using Api_Course2.Data.Models;
using Api_Course2.DTO;
using Api_Course2.Repositry;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Api_Course2.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ItemsController : ControllerBase
    {
        private readonly AppDnContext _Context;

        public ItemsController(AppDnContext context)
        {
            _Context = context;
        }


        [HttpGet]
        public async Task<IActionResult> Displayitems()
        {
            var Items = await _Context.Items.ToListAsync();
            return Ok(Items);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Displayitems(int id)
        {
           var Item = await _Context.Items.SingleOrDefaultAsync(x => x.Id == id);
            if (Item == null)
            {
                return NotFound($"Item The Id {id} Not Found ");
            }
            return Ok(Item);
        }

        [HttpGet("itemsAndCategory/{CategoryId}")]
        public async Task<IActionResult> DisplayitemsAndCategory(int CategoryId)
        {
            var Item = await _Context.Items.Where(x => x.CategoryId == CategoryId).ToListAsync();
            if (Item == null)
            {
                return NotFound($"Category Id {CategoryId} Not Items ");
            }
            return Ok(Item);
        }

        [HttpPost]
        public async Task<IActionResult> CreateItem([FromForm]itemDTO itemDTO)
        {
            using var Stream = new MemoryStream();
            await itemDTO.Image.CopyToAsync(Stream);
            var item = new Item
            {
                Name = itemDTO.Name,
                Price = itemDTO.Price,
                Notes = itemDTO.Notes,
                CategoryId = itemDTO.CategoryId,
                Image = Stream.ToArray()
            };

            await _Context.Items.AddAsync(item);
            await _Context.SaveChangesAsync();

            return Ok(item);
        }

        [HttpGet("image/{id}")]
        public IActionResult GetImage(int id)
        {
            var item = _Context.Items.Find(id);

            if (item == null || item.Image == null)
                return NotFound();

            return File(item.Image, "image/jpeg");
        }


        [HttpDelete("{id}")]
        public  async Task<IActionResult> DeleteItem(int id)
        {
            var Item = await _Context.Items.SingleOrDefaultAsync(x => x.Id == id);
            if (Item == null)
            {
                return NotFound($"Item The Id {id} Not Found ");
            }
            _Context.Items.Remove(Item);
            _Context.SaveChanges();
            return Ok("The Item is Deleted successfully");
        }


        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateItem(int id, [FromForm] itemDTO ItemDTO)
        {
            var Item = await _Context.Items.FindAsync(id);
            if (Item == null)
            {
                return NotFound($"Item The Id {id} Not Found ");
            }

            var IsCategory = await _Context.Categories.AnyAsync(x => x.Id == ItemDTO.CategoryId);
            if (!IsCategory)
            {
                return NotFound($"The Category With Id {ItemDTO.CategoryId} Not Found");
            }

            if (ItemDTO.Image != null)
            {
                using var Stream = new MemoryStream();
                await ItemDTO.Image.CopyToAsync(Stream);
                Item.Image = Stream.ToArray();
            }

            Item.Name = ItemDTO.Name;
            Item.Price = ItemDTO.Price;
            Item.Notes = ItemDTO.Notes;
            Item.CategoryId = ItemDTO.CategoryId;

            await _Context.SaveChangesAsync();
            return Ok(Item);
        }

    }
}
