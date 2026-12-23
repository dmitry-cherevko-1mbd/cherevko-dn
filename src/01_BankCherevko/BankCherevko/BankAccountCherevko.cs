using System;

namespace BankCherevko
{
    public sealed class BankAccountCherevko
    {
        public const string OverdraftCherevko = "На счёте недостаточно средств.";
        public const string NegativeDebitCherevko = "Списывать отрицательную сумму нельзя.";

        public string OwnerCherevko { get; }
        public double BalanceCherevko { get; private set; }

        public BankAccountCherevko(string owner, double openingBalance)
        {
            OwnerCherevko = owner;
            BalanceCherevko = openingBalance;
        }

        public void DebitCherevko(double amount)
        {
            if (amount > BalanceCherevko)
                throw new ArgumentOutOfRangeException(nameof(amount), amount, OverdraftCherevko);
            if (amount < 0)
                throw new ArgumentOutOfRangeException(nameof(amount), amount, NegativeDebitCherevko);

            BalanceCherevko -= amount;
        }

        public void CreditCherevko(double amount)
        {
            if (amount < 0)
                throw new ArgumentOutOfRangeException(nameof(amount));

            BalanceCherevko += amount;
        }
    }
}
