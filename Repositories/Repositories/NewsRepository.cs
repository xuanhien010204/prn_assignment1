using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BusinessObjects.DATA;
using DataAccessObjects;

namespace Repositories.Repositories
{
    public class NewsRepository : INewsRepository
    {
        public IEnumerable<NewsArticle> GetAll()
        {
            return NewsDAO.Instance.GetAllNews();
        }

        public NewsArticle? GetById(string id)
        {
            return NewsDAO.Instance.GetNewsById(id);
        }

        public void Add(NewsArticle news)
        {
            NewsDAO.Instance.AddNews(news);
        }

        public void Update(NewsArticle news)
        {
            NewsDAO.Instance.UpdateNews(news);
        }

        public void Delete(int id)
        {
            NewsDAO.Instance.DeleteNews(id);
        }
    }
}
