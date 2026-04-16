using Api_Course2.Data;
using Api_Course2.Data.Models;

namespace Api_Course2.Repositry
{
    public class CategoryRepo : ICategortyRepo
    {
        private readonly AppDnContext context;
        public CategoryRepo(AppDnContext context)
        {
            this.context = context;
        }

        public List<Category> GetAll()
        {
            return context.Categories.ToList();
        }

        public Category GetById(int id)
        {
            return context.Categories.FirstOrDefault(d => d.Id == id);
        }

        public void Add(Category obj)
        {
            context.Categories.Add(obj);
        }

        public void Update(Category obj)
        {
            context.Categories.Update(obj);
        }

        public void Delete(int id)
        {
            var dep = context.Categories.FirstOrDefault(d => d.Id == id);
            if (dep != null)
            {
                context.Categories.Remove(dep);
            }
        }

        public void Save()
        {
            context.SaveChanges();
        }

        public Category GetByName(string name)
        {
            return context.Categories.FirstOrDefault(d => d.Name == name);

        }
    }
}
