using System;
using System.Globalization;
using System.IO;
using Microsoft.VisualStudio.TestTools.UITesting;
using Microsoft.VisualStudio.TestTools.UITesting.WinControls;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using CalculatorUiTestsCherevko.UIMapCherevkoClasses;

namespace CalculatorUiTestsCherevko
{
    [CodedUITest]
    public sealed class CalculatorCodedTestsCherevko
    {
        public TestContext TestContext { get; set; }

        [TestMethod]
        [DeploymentItem("ClassicCalculatorCherevko", "ClassicCalculatorCherevko")]
        [DeploymentItem("AddDataCherevko.csv")]
        [DataSource("Microsoft.VisualStudio.TestTools.DataSource.CSV",
            @"|DataDirectory|\AddDataCherevko.csv", "AddDataCherevko#csv", DataAccessMethod.Sequential)]
        public void AddFromCsvCherevko()
        {
            string path = Path.Combine(TestContext.DeploymentDirectory, "ClassicCalculatorCherevko", "win32calc.exe");
            using (var app = ApplicationUnderTest.Launch(path))
            {
                var map = new UIMapCherevko();
                int a = Convert.ToInt32(TestContext.DataRow["FirstCherevko"], CultureInfo.InvariantCulture);
                int b = Convert.ToInt32(TestContext.DataRow["SecondCherevko"], CultureInfo.InvariantCulture);
                string expected = Convert.ToString(TestContext.DataRow["ExpectedCherevko"], CultureInfo.InvariantCulture);
                var firstHost = map.CalculatorWindowCherevko.FirstHostCherevko;
                var secondHost = map.CalculatorWindowCherevko.SecondHostCherevko;
                firstHost.SearchProperties[WinWindow.PropertyNames.ControlId] = (130 + a).ToString();
                secondHost.SearchProperties[WinWindow.PropertyNames.ControlId] = (130 + b).ToString();
                firstHost.FirstDigitCherevko.SearchProperties[WinButton.PropertyNames.Name] = a.ToString();
                secondHost.SecondDigitCherevko.SearchProperties[WinButton.PropertyNames.Name] = b.ToString();
                map.ValidateSumCherevkoExpectedValues.ExpectedSumCherevko = expected;
                map.AddNumbersCherevko();
                map.ValidateSumCherevko();
                TestContext.WriteLine("{0} + {1} = {2}", a, b, map.CalculatorWindowCherevko.DisplayHostCherevko.DisplayTextCherevko.DisplayText);
            }
        }
    }
}
