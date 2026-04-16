using Api_Course2.Data.Models;

namespace Api_Course2.Repositry
{
    public interface ICategortyRepo
    {
        public List<Category> GetAll();

        public void Delete(int id);

        public void Update(Category obj);

        public Category GetById(int id);

        public Category GetByName(string name);
        public void Add(Category obj);
        public void Save();
    }
}
