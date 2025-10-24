using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BusinessObjects.DATA;

namespace Services
{
    public interface INewsService
    {
        IEnumerable<NewsArticle> GetAll();
        NewsArticle? GetById(string id);
        void Add(NewsArticle news);
        void Update(NewsArticle news);
        void Delete(short id);
    }
}
