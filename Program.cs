using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GSHOPYSYTEM
{
    static class Program
    {

        public static string globalString = "";
        public static string gname = "";
        public static string pass = "";
        public static string names = "";
        public static string logout = "";
        public static string id = "";
        public static string regid = "";
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Login());
        }
    }
}
