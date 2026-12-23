using System;
using ArithmeticCherevko;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace MyBankCherevkoTests
{
    [TestClass]
    public sealed class MathsTestsCherevko
    {
        public TestContext TestContext { get; set; }

        [TestMethod]
        [DeploymentItem("AddIntegersDataCherevko.csv")]
        [DataSource("Microsoft.VisualStudio.TestTools.DataSource.CSV",
            @"|DataDirectory|\AddIntegersDataCherevko.csv",
            "AddIntegersDataCherevko#csv", DataAccessMethod.Sequential)]
        public void AdditionFromCsvCherevko()
        {
            var row = TestContext.DataRow;
            int first = Convert.ToInt32(row["FirstCherevko"]);
            int second = Convert.ToInt32(row["SecondCherevko"]);
            int expected = Convert.ToInt32(row["ExpectedCherevko"]);

            int actual = MathsCherevko.AddIntegersCherevko(first, second);

            TestContext.WriteLine("Числа {0} и {1}. Сумма {2}, ожидалось {3}.",
                first, second, actual, expected);
            Assert.AreEqual(expected, actual, "Сложение чисел {0} и {1}.", first, second);
        }
    }
}
