using System;
using System.Collections.Generic;
using System.Linq;
using Banking.Application.Interfaces;
using Banking.Domain.Entities;

namespace Banking.Infrastructure.Repositories
{
    public class AccountRepository : IAccountRepository
    {
        private readonly List<Account> _accounts = new();

        public void Add(Account account)
        {
            _accounts.Add(account);
        }

        public Account GetById(Guid id)
        {
            return _accounts.FirstOrDefault(a => a.Id == id);
        }

        public void Update(Account account)
        {
            var existing = GetById(account.Id);
            if (existing != null)
            {
                _accounts.Remove(existing);
                _accounts.Add(account);
            }
        }

        // Optional methods for easier management:
        public IEnumerable<Account> GetAll()
        {
            return _accounts;
        }

        public void Delete(Guid id)
        {
            var account = GetById(id);
            if (account != null)
            {
                _accounts.Remove(account);
            }
        }
    }
}
