using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BusinessObjects.DATA;
using DataAccessObjects;

namespace Repositories.Repositories
{
    public class AccountRepository : IAccountRepository
    {
        public IEnumerable<SystemAccount> GetAll()
        {
            return AccountDAO.Instance.GetAll();
        }

        public SystemAccount? GetById(short id)
        {
            return AccountDAO.Instance.GetById(id);
        }

        public void Add(SystemAccount account)
        {
            AccountDAO.Instance.Add(account);
        }

        public void Update(SystemAccount account)
        {
            AccountDAO.Instance.Update(account);
        }

        public void Delete(short id)
        {
            AccountDAO.Instance.Delete(id);
        }
    }
}
