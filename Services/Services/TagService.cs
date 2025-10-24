using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BusinessObjects.DATA;
using Repositories;

namespace Services.Services
{
    public class TagService : ITagService
    {
        private readonly ITagRepository _tagRepository;

        public TagService(ITagRepository tagRepository)
        {
            _tagRepository = tagRepository;
        }

        public IEnumerable<Tag> GetAll() => _tagRepository.GetAll();
        public Tag? GetById(int id) => _tagRepository.GetById(id);
        public void Add(Tag tag) => _tagRepository.Add(tag);
        public void Update(Tag tag) => _tagRepository.Update(tag);
        public void Delete(int id) => _tagRepository.Delete(id);
    }
}
