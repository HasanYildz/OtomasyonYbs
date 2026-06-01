using System;
using System.Windows.Forms;

namespace OtomasyonYbs
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new FormMusteri());
        }
    }
}
