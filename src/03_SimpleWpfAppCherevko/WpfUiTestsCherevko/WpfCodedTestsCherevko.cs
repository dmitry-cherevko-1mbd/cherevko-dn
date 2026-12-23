using System.IO;
using Microsoft.VisualStudio.TestTools.UITest.Extension;
using Microsoft.VisualStudio.TestTools.UITesting;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using WpfUiTestsCherevko.UIMapCherevkoClasses;

namespace WpfUiTestsCherevko
{
    [CodedUITest]
    public sealed class WpfCodedTestsCherevko
    {
        public TestContext TestContext { get; set; }

        [TestMethod]
        [DeploymentItem("SimpleWpfAppCherevko.exe")]
        [DeploymentItem("SimpleWpfAppCherevko.pdb")]
        public void CheckReadyStateCherevko()
        {
            var settings = Playback.PlaybackSettings;
            var wait = settings.WaitForReadyLevel;
            var matching = settings.SmartMatchOptions;
            int timeout = settings.SearchTimeout;
            try
            {
                settings.WaitForReadyLevel = WaitForReadyLevel.Disabled;
                settings.SmartMatchOptions = SmartMatchOptions.None;
                settings.SearchTimeout = 8000;
                StartAndReplayCherevko();
            }
            finally
            {
                settings.WaitForReadyLevel = wait;
                settings.SmartMatchOptions = matching;
                settings.SearchTimeout = timeout;
            }
        }

        private void StartAndReplayCherevko()
        {
            string path = Path.Combine(TestContext.DeploymentDirectory, "SimpleWpfAppCherevko.exe");
            using (var app = ApplicationUnderTest.Launch(path))
            {
                new UIMapCherevko().ReplayReadyCherevko();
            }
        }
    }
}
