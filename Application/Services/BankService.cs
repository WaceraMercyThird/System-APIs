using Banking.Application.Interfaces;
using Banking.Domain.Entities;

namespace Banking.Application.Services
{
    public class AccountService
    {
        private readonly IAccountRepository _repository;

        public AccountService(IAccountRepository repository)
        {
            _repository = repository;
        }

        public Account CreateAccount(string ownerName, decimal initialBalance)
        {
            var account = new Account(ownerName, initialBalance);
            _repository.Add(account);
            return account;
        }


        public void Deposit(Guid accountId, decimal amount)
        {
            var account = _repository.GetById(accountId);

            if (account == null)
                throw new Exception($"Account with Id {accountId} not found.");

            account.Deposit(amount);
            _repository.Update(account);
        }


        public void Withdraw(Guid accountId, decimal amount)
        {
            var account = _repository.GetById(accountId);
            account.Withdraw(amount);
            _repository.Update(account);
        }
    }
}
