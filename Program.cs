using System;
using System.Windows.Forms;

namespace Bai3_THAIPHUNGNHI_24800600678
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new FormChinh());
        }
    }
}
