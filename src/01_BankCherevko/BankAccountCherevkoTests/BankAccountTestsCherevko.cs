using System;
using BankCherevko;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace BankAccountCherevkoTests
{
    [TestClass]
    public sealed class BankAccountTestsCherevko
    {
        private const double OpeningBalanceCherevko = 84.75;
        private const double ToleranceCherevko = 0.0001;

        [TestMethod]
        public void DebitUpdatesBalanceCherevko()
        {
            var account = new BankAccountCherevko("Д. Н. Черевко", OpeningBalanceCherevko);
            const double expected = 65.50;

            account.DebitCherevko(19.25);

            Assert.AreEqual(expected, account.BalanceCherevko, ToleranceCherevko,
                "Неверный остаток после списания 19,25.");
        }

        [TestMethod]
        public void DebitRejectsBelowZeroCherevko()
        {
            var account = new BankAccountCherevko("Д. Н. Черевко", OpeningBalanceCherevko);
            const double amount = -0.01;

            try
            {
                account.DebitCherevko(amount);
            }
            catch (ArgumentOutOfRangeException ex)
            {
                StringAssert.Contains(ex.Message, BankAccountCherevko.NegativeDebitCherevko);
                Assert.AreEqual("amount", ex.ParamName);
                Assert.AreEqual(amount, (double)ex.ActualValue, ToleranceCherevko);
                Assert.AreEqual(OpeningBalanceCherevko, account.BalanceCherevko, ToleranceCherevko);
                return;
            }
            Assert.Fail("Ожидался отказ при списании суммы {0}.", amount);
        }

        [TestMethod]
        public void DebitRejectsOverdraftCherevko()
        {
            var account = new BankAccountCherevko("Д. Н. Черевко", OpeningBalanceCherevko);
            const double amount = 84.76;

            try
            {
                account.DebitCherevko(amount);
            }
            catch (ArgumentOutOfRangeException ex)
            {
                StringAssert.Contains(ex.Message, BankAccountCherevko.OverdraftCherevko);
                Assert.AreEqual("amount", ex.ParamName);
                Assert.AreEqual(amount, (double)ex.ActualValue, ToleranceCherevko);
                Assert.AreEqual(OpeningBalanceCherevko, account.BalanceCherevko, ToleranceCherevko);
                return;
            }
            Assert.Fail("Ожидался отказ при списании суммы {0}.", amount);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentOutOfRangeException))]
        public void NegativeCreditCherevko()
        {
            var account = new BankAccountCherevko("Д. Н. Черевко", OpeningBalanceCherevko);
            account.CreditCherevko(-0.01);
        }

        [TestMethod]
        public void CreditAndDebitBoundaryCherevko()
        {
            var account = new BankAccountCherevko("Д. Н. Черевко", OpeningBalanceCherevko);
            account.DebitCherevko(OpeningBalanceCherevko);
            Assert.AreEqual(0.0, account.BalanceCherevko, ToleranceCherevko);
            account.CreditCherevko(19.25);
            Assert.AreEqual(19.25, account.BalanceCherevko, ToleranceCherevko);
        }
    }
}
