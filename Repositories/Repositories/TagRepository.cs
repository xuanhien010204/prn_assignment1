using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BusinessObjects.DATA;
using DataAccessObjects;

namespace Repositories.Repositories
{
    public class TagRepository : ITagRepository
    {
        public IEnumerable<Tag> GetAll()
        {
            return TagDAO.Instance.GetAll();
        }

        public Tag? GetById(int id)
        {
            return TagDAO.Instance.GetById(id);
        }

        public void Add(Tag tag)
        {
            TagDAO.Instance.Add(tag);
        }

        public void Update(Tag tag)
        {
            TagDAO.Instance.Update(tag);
        }

        public void Delete(int id)
        {
            TagDAO.Instance.Delete(id);
        }
    }
}
