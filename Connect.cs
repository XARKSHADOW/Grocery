using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GSHOPYSYTEM
{
    class Connect
    {


        //private const string V = "SERVER=localhost;PORT=3306;DATABASE=hms;UID=root;PWD=/@h@4cFr1YXtipqa;old guids=true; convert zero datetime=True";
        private const string V = "SERVER=localhost;PORT=3306;DATABASE=gshopdb;UID=root;PWD=/@h@4cFr1YXtipqa;old guids=true; convert zero datetime=True";
        //private const string V = "SERVER=samfreeonline.com;PORT=3306;DATABASE=samfreeo_hms;UID=samfreeo;PWD=A9&qTfmSoYc9;old guids=true; convert zero datetime=True";
        //IU0tc1bB%Vm]
        public static string ConnectionString()
        {
            string constring = V;

            return constring;
        }

    }
}
