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
    public class AccountDAO
    {
        private static AccountDAO instance;
        private static readonly object instanceLock = new();

        private AccountDAO() { }

        public static AccountDAO Instance
        {
            get
            {
                lock (instanceLock)
                {
                    instance ??= new AccountDAO();
                    return instance;
                }
            }
        }

        public IEnumerable<SystemAccount> GetAll()
        {
            using var context = new AppDbContext();
            return context.SystemAccounts.AsNoTracking().ToList();
        }

        public SystemAccount? GetById(short id)
        {
            using var context = new AppDbContext();
            return context.SystemAccounts.FirstOrDefault(a => a.AccountId == id);
        }

        public void Add(SystemAccount account)
        {
            using var context = new AppDbContext();
            context.SystemAccounts.Add(account);
            context.SaveChanges();
        }

        public void Update(SystemAccount account)
        {
            using var context = new AppDbContext();
            context.SystemAccounts.Update(account);
            context.SaveChanges();
        }

        public void Delete(short id)
        {
            using var context = new AppDbContext();
            var item = context.SystemAccounts.Find(id);
            if (item != null)
            {
                context.SystemAccounts.Remove(item);
                context.SaveChanges();
            }
        }
    }
}
