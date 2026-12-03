using System;
using System.Windows.Forms;
using TGMTcs;

namespace Simulator
{
    static class Program
    {
        public static string IP = "";

        [STAThread]
        private static void Main(string[] args)
        {
            TGMTini.GetInstance().LoadConfig("config.ini", "RTSPSimulator");

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(FormMain.GetInstance());
        }
    }
}
