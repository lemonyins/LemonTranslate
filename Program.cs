using System;
using System.Globalization;
using System.Threading;
using System.Windows.Forms;

namespace LemonTranslate
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            // Set UI culture based on system language before initializing forms
            CultureInfo currentCulture = CultureInfo.CurrentUICulture;
            Thread.CurrentThread.CurrentUICulture = currentCulture;
            
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainForm());
        }
    }
}
