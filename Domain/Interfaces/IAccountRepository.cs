namespace Banking.Application.Interfaces
{
    using Banking.Domain.Entities;

    public interface IAccountRepository
    {
        void Add(Account account);
        Account GetById(Guid id);
        void Update(Account account);
    }
}
