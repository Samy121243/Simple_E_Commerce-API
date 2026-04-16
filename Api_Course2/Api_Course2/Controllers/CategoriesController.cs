using Api_Course2.Data.Models;
using Api_Course2.Repositry;
using Azure;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.JsonPatch;
using Microsoft.AspNetCore.Mvc;

namespace Api_Course2.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]

    public class CategoriesController : ControllerBase
    {
        ICategortyRepo CategoryRepo;

        public CategoriesController(ICategortyRepo CategoryRepo)
        {
            this.CategoryRepo = CategoryRepo;
        }


        [HttpGet]
        public IActionResult DisplayCategpries()
        {
            var categories = CategoryRepo.GetAll();
            return Ok(categories);
        }



        [HttpGet("{name:alpha}")]
        public IActionResult GetByName(string name)
        {
            Category category = CategoryRepo.GetByName(name);
            return Ok(category);
        }



        [HttpGet("{id:int}")]
        public IActionResult GetById(int id)
        {
            Category category = CategoryRepo.GetById(id);
            return Ok(category);
        }

        [HttpPost]
        public IActionResult AddCategory(Category category)
        {
            CategoryRepo.Add(category);
            CategoryRepo.Save();

            return Ok(category);
        }


        [HttpPut("{id:int}")]
        public IActionResult UpdateCategory(int id,Category categoryFromRequst)
        {
            Category category1 = CategoryRepo.GetById(id);
            if (category1 == null)
            {
                return NotFound($"This Category for The Id :{id} not Found");
            }

            category1.Name = categoryFromRequst.Name;

            CategoryRepo.Update(category1);
            CategoryRepo.Save();
            return Ok(category1);
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteCategory(int id)
        {
            Category category1 = CategoryRepo.GetById(id);
            if (category1 == null)
            {
                return NotFound($"This Category for The Id :{id} not Found");
            }

            CategoryRepo.Delete(id);
            CategoryRepo.Save();
            return Ok("The category is Deleted successfully");
        }


        [HttpPatch("{id:int}")]
        public IActionResult UpdateCategoryPatch(int id,[FromBody]JsonPatchDocument<Category> category)
        {
            Category category1 = CategoryRepo.GetById(id);
            if (category1 == null)
            {
                return NotFound($"This Category for The Id :{id} not Found");
            }

            category.ApplyTo(category1);

            CategoryRepo.Update(category1);
            CategoryRepo.Save();
            return Ok(category1);
        }
    }
}
