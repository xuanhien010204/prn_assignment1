using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BusinessObjects.DATA;

namespace Repositories
{
    public interface IAccountRepository
    {
        IEnumerable<SystemAccount> GetAll();
        SystemAccount? GetById(short id);
        void Add(SystemAccount account);
        void Update(SystemAccount account);
        void Delete(short id);
    }
}
