using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WeifenLuo.WinFormsUI.Docking
{
    public enum CenterTo
    {
        MainForm,
        DockPanel,
        Screen,        // màn hình chính (PrimaryScreen)
        CurrentScreen  // màn hình chứa MainForm
    }
}
