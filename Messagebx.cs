using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GSHOPYSYTEM
{
    public partial class Messagebx : Form
    {
        public Messagebx()
        {
            InitializeComponent();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            Splprogress.Maximum = 100;
            Splprogress.Value += 1;
            if (Splprogress.Value == 15)
            {
                timer1.Stop();
                Splprogress.Value = 15;
                Close();
            }
        }
    }
}
