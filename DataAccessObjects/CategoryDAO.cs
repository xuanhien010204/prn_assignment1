using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BusinessObjects;
using BusinessObjects.DATA;
using Microsoft.EntityFrameworkCore;

namespace DataAccessObjects
{
    public class CategoryDAO
    {
        private static CategoryDAO instance;
        private static readonly object instanceLock = new();

        private CategoryDAO() { }

        public static CategoryDAO Instance
        {
            get
            {
                lock (instanceLock)
                {
                    instance ??= new CategoryDAO();
                    return instance;
                }
            }
        }

        public IEnumerable<Category> GetAll()
        {
            using var context = new AppDbContext();
            return context.Categories.AsNoTracking().ToList();
        }

        public Category? GetById(int id)
        {
            using var context = new AppDbContext();
            return context.Categories.FirstOrDefault(c => c.CategoryId == id);
        }

        public void Add(Category entity)
        {
            using var context = new AppDbContext();
            context.Categories.Add(entity);
            context.SaveChanges();
        }

        public void Update(Category entity)
        {
            using var context = new AppDbContext();
            context.Categories.Update(entity);
            context.SaveChanges();
        }

        public void Delete(int id)
        {
            using var context = new AppDbContext();
            var item = context.Categories.Find(id);
            if (item != null)
            {
                context.Categories.Remove(item);
                context.SaveChanges();
            }
        }
    }
}
