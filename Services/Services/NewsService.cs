using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BusinessObjects.DATA;
using Repositories;

namespace Services.Services
{
    public class NewsService : INewsService
    {
        private readonly INewsRepository _newsRepository;

        public NewsService(INewsRepository newsRepository)
        {
            _newsRepository = newsRepository;
        }

        public IEnumerable<NewsArticle> GetAll() => _newsRepository.GetAll();
        public NewsArticle? GetById(string id) => _newsRepository.GetById(id);
        public void Add(NewsArticle news) => _newsRepository.Add(news);
        public void Update(NewsArticle news) => _newsRepository.Update(news);
        public void Delete(short id) => _newsRepository.Delete(id);
    }
}
