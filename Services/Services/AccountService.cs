using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BusinessObjects.DATA;
using Repositories;

namespace Services.Services
{
    public class AccountService : IAccountService
    {
        private readonly IAccountRepository _accountRepository;

        public AccountService(IAccountRepository accountRepository)
        {
            _accountRepository = accountRepository;
        }

        public IEnumerable<SystemAccount> GetAll() => _accountRepository.GetAll();
        public SystemAccount? GetById(short id) => _accountRepository.GetById(id);
        public void Add(SystemAccount account) => _accountRepository.Add(account);
        public void Update(SystemAccount account) => _accountRepository.Update(account);
        public void Delete(short id) => _accountRepository.Delete(id);
    }
}
