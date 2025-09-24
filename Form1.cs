using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace GSHOPYSYTEM
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            //MessageBox.Show(Program.pass);
        }

        private void Dashbtnup_Click(object sender, EventArgs e)
        {
            new Thread(() =>
            {
                //Thread.Sleep(1000);


                Invoke((MethodInvoker)delegate
                {
                    if (Application.OpenForms.OfType<Pwait>().Count() == 1)
                        Application.OpenForms.OfType<Pwait>().First().Close();
                    Pwait Up = new Pwait();
                    Up.Waitmesage.Text = "Updating...\r\nPlease Wait...";
                    Up.Show();

                    //Upinvenuprice.Text = string.Format("{0:n}", double.Parse(Upinvenuprice.Text));
                });

                try
                {




                    MySqlConnection conQQs = new MySqlConnection(Connect.ConnectionString());
                    conQQs.Open();
                    MySqlCommand cmd1;
                    cmd1 = conQQs.CreateCommand();
                    cmd1.CommandText = "UPDATE `staff` SET username=@ee  WHERE `STAFF ID` = '" + Program.globalString + "'";
                  


                        cmd1.Parameters.AddWithValue("@ee", Dashupsch.Text);
                    








                    int kks = cmd1.ExecuteNonQuery();

                    if (kks > 0)
                    {
                        string TITLE =  "CHANGE USERNAME";
                        string desc = "CHANGE USER NAME TO  \r\n '" + Dashupsch.Text + "'  ";

                        cmd1.CommandText = "INSERT INTO `tracktrace`(`TITTLE`, `DESCRIPTION`, `EMPLOYEE NAME`, `DATE`, `TIME`) VALUES" +
                            "(@ax,@ax1, @cx,@ddS,@axs)";

                        cmd1.Parameters.AddWithValue("@ax", TITLE);
                        cmd1.Parameters.AddWithValue("@ax1", desc);
                        cmd1.Parameters.AddWithValue("@cx", Program.gname);
                        cmd1.Parameters.AddWithValue("@ddS", DateTime.Now.ToString("yyyy-M-d"));
                        cmd1.Parameters.AddWithValue("@axs", DateTime.Now.ToString("hh:mm:ss"));

                        int cks = cmd1.ExecuteNonQuery();

                        if (cks > 0)
                        {


                            Invoke((MethodInvoker)delegate
                            {
                                if (Application.OpenForms.OfType<Pwait>().Count() == 1)
                                    Application.OpenForms.OfType<Pwait>().First().Close();
                               

                                //Upinvenuprice.Text = string.Format("{0:n}", double.Parse(Upinvenuprice.Text));
                            Messagebx MS = new Messagebx();
                            MS.ShowDialog();
                            });


                            Invoke((MethodInvoker)delegate
                                {
                                 // Program.gname = Dashupsch.Text;
                                Dashupsch.Clear(); 
                                   


                                });



                        }


                    }



                }
                catch (Exception p)
                {
                    Invoke((MethodInvoker)delegate {
                        if (Application.OpenForms.OfType<Pwait>().Count() == 1)
                            Application.OpenForms.OfType<Pwait>().First().Close();

                    });
                    MessageBox.Show(p.Message);
                }
            }).Start();
        }

        private void Btnpass_Click(object sender, EventArgs e)
        {
            if (Chp1.Text =="")
            {
                MessageBox.Show("Please enter new password");
                Chp1.Focus();
                return;
            }
            else if (Chp2.Text == "")
            {
                MessageBox.Show("Please re enter new password");
                Chp2.Focus();
                return;
            }

            else if (Chp2.Text != Chp1.Text)
            {
                MessageBox.Show("PASSWORDS DOES NOT MATCH");
                Chp2.Focus();
                return;
            }
            new Thread(() =>
            {
                //Thread.Sleep(1000);


                Invoke((MethodInvoker)delegate
                {
                    if (Application.OpenForms.OfType<Pwait>().Count() == 1)
                        Application.OpenForms.OfType<Pwait>().First().Close();
                    Pwait Up = new Pwait();
                    Up.Waitmesage.Text = "Updating...\r\nPlease Wait...";
                    Up.Show();

                    //Upinvenuprice.Text = string.Format("{0:n}", double.Parse(Upinvenuprice.Text));
                });

                try
                {




                    MySqlConnection conQQs = new MySqlConnection(Connect.ConnectionString());
                    conQQs.Open();
                    MySqlCommand cmd1;
                    cmd1 = conQQs.CreateCommand();
                    cmd1.CommandText = "UPDATE `staff` SET password=@ee  WHERE `STAFF ID` = '" + Program.globalString + "'";



                    cmd1.Parameters.AddWithValue("@ee", Chp1.Text);









                    int kks = cmd1.ExecuteNonQuery();

                    if (kks > 0)
                    {
                        string TITLE = "CHANGE PASSWORD";
                        string desc = "CHANGED PASSWORD  ";

                        cmd1.CommandText = "INSERT INTO `tracktrace`(`TITTLE`, `DESCRIPTION`, `EMPLOYEE NAME`, `DATE`, `TIME`) VALUES" +
                            "(@ax,@ax1, @cx,@ddS,@axs)";

                        cmd1.Parameters.AddWithValue("@ax", TITLE);
                        cmd1.Parameters.AddWithValue("@ax1", desc);
                        cmd1.Parameters.AddWithValue("@cx", Program.gname);
                        cmd1.Parameters.AddWithValue("@ddS", DateTime.Now.ToString("yyyy-M-d"));
                        cmd1.Parameters.AddWithValue("@axs", DateTime.Now.ToString("hh:mm:ss"));

                        int cks = cmd1.ExecuteNonQuery();

                        if (cks > 0)
                        {


                            Invoke((MethodInvoker)delegate
                            {
                                if (Application.OpenForms.OfType<Pwait>().Count() == 1)
                                    Application.OpenForms.OfType<Pwait>().First().Close();


                                //Upinvenuprice.Text = string.Format("{0:n}", double.Parse(Upinvenuprice.Text));
                                Messagebx MS = new Messagebx();
                                MS.ShowDialog();
                            });

                            Invoke((MethodInvoker)delegate
                            {

                               // Program.gname = Dashupsch.Text;
                                Chp1.Clear();
                                Chp2.Clear();


                            });



                        }


                    }



                }
                catch (Exception p)
                {
                    Invoke((MethodInvoker)delegate {
                        if (Application.OpenForms.OfType<Pwait>().Count() == 1)
                            Application.OpenForms.OfType<Pwait>().First().Close();

                    });
                    MessageBox.Show(p.Message);
                }
            }).Start();




        }
    }
}
