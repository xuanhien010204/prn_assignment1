using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BusinessObjects.DATA;
using Repositories;

namespace Services.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly ICategoryRepository _categoryRepository;

        public CategoryService(ICategoryRepository categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }

        public IEnumerable<Category> GetAll() => _categoryRepository.GetAll();
        public Category? GetById(int id) => _categoryRepository.GetById(id);
        public void Add(Category category) => _categoryRepository.Add(category);
        public void Update(Category category) => _categoryRepository.Update(category);
        public void Delete(int id) => _categoryRepository.Delete(id);
    }
}
