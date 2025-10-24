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
    public class NewsDAO
    {
        private static NewsDAO instance = null;
        private static readonly object instanceLock = new object();
        private NewsDAO() { }

        public static NewsDAO Instance
        {
            get
            {
                lock (instanceLock)
                {
                    if (instance == null)
                        instance = new NewsDAO();
                    return instance;
                }
            }
        }

        public IEnumerable<NewsArticle> GetAllNews()
        {
            using var context = new AppDbContext();
            return context.NewsArticles
                .Include(n => n.Category)
                .OrderByDescending(n => n.CreatedDate)
                .ToList();
        }

        public NewsArticle GetNewsById(string id)
        {
            using var context = new AppDbContext();
            return context.NewsArticles.Include(n => n.Category).FirstOrDefault(n => n.NewsArticleId == id);
        }

        public void AddNews(NewsArticle news)
        {
            using var context = new AppDbContext();
            context.NewsArticles.Add(news);
            context.SaveChanges();
        }

        public void UpdateNews(NewsArticle news)
        {
            using var context = new AppDbContext();
            context.NewsArticles.Update(news);
            context.SaveChanges();
        }

        public void DeleteNews(int id)
        {
            using var context = new AppDbContext();
            var news = context.NewsArticles.Find(id);
            if (news != null)
            {
                context.NewsArticles.Remove(news);
                context.SaveChanges();
            }
        }
    }
}
