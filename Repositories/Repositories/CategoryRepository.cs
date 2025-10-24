using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BusinessObjects.DATA;
using DataAccessObjects;

namespace Repositories.Repositories
{
    public class CategoryRepository : ICategoryRepository
    {
        public IEnumerable<Category> GetAll()
        {
            return CategoryDAO.Instance.GetAll();
        }

        public Category? GetById(int id)
        {
            return CategoryDAO.Instance.GetById(id);
        }

        public void Add(Category category)
        {
            CategoryDAO.Instance.Add(category);
        }

        public void Update(Category category)
        {
            CategoryDAO.Instance.Update(category);
        }

        public void Delete(int id)
        {
            CategoryDAO.Instance.Delete(id);
        }
    }
}
