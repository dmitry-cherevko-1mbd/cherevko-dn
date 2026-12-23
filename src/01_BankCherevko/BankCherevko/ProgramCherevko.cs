using System;

namespace BankCherevko
{
    internal static class ProgramCherevko
    {
        public static void Main()
        {
            var account = new BankAccountCherevko("Д. Н. Черевко", 79.75);
            account.CreditCherevko(5.00);
            account.DebitCherevko(19.25);
            Console.WriteLine("Владелец счёта {0}. Остаток {1:F2}.",
                account.OwnerCherevko, account.BalanceCherevko);
        }
    }
}
