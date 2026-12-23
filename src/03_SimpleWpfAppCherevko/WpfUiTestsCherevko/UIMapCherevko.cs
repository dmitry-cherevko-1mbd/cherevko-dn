using System.Drawing;
using System.Windows.Input;
using Microsoft.VisualStudio.TestTools.UITesting;
using Microsoft.VisualStudio.TestTools.UITesting.WpfControls;
using Microsoft.VisualStudio.TestTools.UITesting.WinControls;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Mouse = Microsoft.VisualStudio.TestTools.UITesting.Mouse;
using Keyboard = Microsoft.VisualStudio.TestTools.UITesting.Keyboard;
using MouseButtons = System.Windows.Forms.MouseButtons;

namespace WpfUiTestsCherevko.UIMapCherevkoClasses
{
    public partial class UIMapCherevko
    {
        public UIMapCherevko()
        {
            var runCheckCherevko = this.SnapshotWindowCherevko.RunCheckCherevko;
            runCheckCherevko.SearchProperties[WpfButton.PropertyNames.AutomationId] = "buttonACherevko";
        }

        public void ReplayReadyCherevko()
        {
            #region Variable Declarations
            WpfButton runCheckCherevko = this.SnapshotWindowCherevko.RunCheckCherevko;
            WpfCheckBox acceptStatusCherevko = this.SnapshotWindowCherevko.AcceptStatusCherevko;
            WinButton closeFrameCherevko = this.FrameWindowCherevko.CloseFrameCherevko;
            #endregion

            // Щелкните "Собрать снимок" кнопка
            Mouse.Click(runCheckCherevko, new Point(124, 27));

            // Выбор "Подтвердить готовность снимка" флажок
            Assert.IsTrue(acceptStatusCherevko.WaitForControlEnabled(30000),
                "Флажок готовности не включился за 30 секунд.");
            acceptStatusCherevko.Checked = this.SimpleAppTestCherevkoParams.AcceptStatusCherevkoChecked;
            Assert.IsTrue(acceptStatusCherevko.Checked, "Готовность не подтверждена.");

            // Щелкните "Закрыть" кнопка
            Mouse.Click(closeFrameCherevko, new Point(34, 20));
        }
    }
}
