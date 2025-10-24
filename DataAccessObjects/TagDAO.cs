using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BusinessObjects;
using BusinessObjects.DATA;

namespace DataAccessObjects
{
    public class TagDAO
    {
        private static TagDAO instance;
        private static readonly object instanceLock = new();

        private TagDAO() { }

        public static TagDAO Instance
        {
            get
            {
                lock (instanceLock)
                {
                    instance ??= new TagDAO();
                    return instance;
                }
            }
        }

        public IEnumerable<Tag> GetAll()
        {
            using var context = new AppDbContext();
            return context.Tags.ToList();
        }

        public Tag? GetById(int id)
        {
            using var context = new AppDbContext();
            return context.Tags.FirstOrDefault(t => t.TagId == id);
        }

        public void Add(Tag entity)
        {
            using var context = new AppDbContext();
            context.Tags.Add(entity);
            context.SaveChanges();
        }

        public void Update(Tag entity)
        {
            using var context = new AppDbContext();
            context.Tags.Update(entity);
            context.SaveChanges();
        }

        public void Delete(int id)
        {
            using var context = new AppDbContext();
            var tag = context.Tags.Find(id);
            if (tag != null)
            {
                context.Tags.Remove(tag);
                context.SaveChanges();
            }
        }
    }
}
