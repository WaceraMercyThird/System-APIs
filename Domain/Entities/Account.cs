namespace Banking.Domain.Entities
{
    public class Account
    {
        public Guid Id { get; private set; }
        public string OwnerName { get; private set; }
        public decimal Balance { get; private set; }

        public Account(string ownerName, decimal initialBalance)
        {
            Id = Guid.NewGuid();
            OwnerName = ownerName;
            Balance = initialBalance;
        }

        public void Deposit(decimal amount)
        {
            if (amount <= 0) throw new ArgumentException("Deposit must be greater than 0");
            Balance += amount;
        }

        public void Withdraw(decimal amount)
        {
            if (amount <= 0) throw new ArgumentException("Withdraw must be greater than 0");
            if (amount > Balance) throw new InvalidOperationException("Insufficient funds");
            Balance -= amount;
        }
    }
}
