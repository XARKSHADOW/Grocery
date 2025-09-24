using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GSHOPYSYTEM
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }
        string Utype = "", Atype = "", klens = "donratily@gmail.com",STATUS = "LOGGED IN", Bodyk = "", Smpt = "smtp.gmail.com", Passs = "vcqvjdbwcpsjwquk", from = "klentechs@gmail.com", Fname = "", Eid = "", utype = "", Email = "", atype = "";

        private void Btnexit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void Login_Load(object sender, EventArgs e)
        {
            
        }

        private void Login_Leave(object sender, EventArgs e)
        {

        }

        private void Lbtn_Click(object sender, EventArgs e)
        {

            //Welc.Text = "Please Wait...";

            //String dates = DateTime.UtcNow.ToString("ss");
            //Lprogress.Visible = true;
            // Pwait.Text = "Please Wait...";
            //Ltime.ResetText();
            //int kks = new Random().Next(1000, 9999);

           // alls = Ltime.Value.ToString("ss");
            //var p1 = k2.Substring(k2.Length - 2, 3);
            //all = kks + alls;
            //MessageBox.Show(kks.ToString());

            // return;
            if (Uname.Text == "")
            {
                MessageBox.Show("Please Enter Email", "Email Field Required!", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Uname.Focus();
                Vpic.Visible = false;
              //  Pwait.Text = "";
                return;
            }



            if (Pass.Text == "")
            {
                MessageBox.Show("Please Enter Password", "Password Field Required!", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Pass.Focus();
                Vpic.Visible = false;
                //Pwait.Text = "";
                return;
            }

            Vpic.Visible = true;
            new Thread(() =>
            {
                //Thread.Sleep(1000);



                // Lprogress.Visible = false;
                try
                {

                    MySqlConnection con10 = new MySqlConnection(Connect.ConnectionString());
                    //MySqlConnection con10 = new MySqlConnection("SERVER=db4free.net;PORT=3306;DATABASE=worktest1;UID=mrklen2;PWD=3e429684;old guids=true");
                    //MySqlConnection con10 = new MySqlConnection("SERVER=" + Servers.Text+ ";PORT=3306;"+ "DATABASE="+DBS.Text+ ";UID="+ServerUname.Text+ ";PWD="+Serverpass.Text+ ";old guids=true");
                    //MySqlConnection con10 = new MySqlConnection(DBS.Text);
                    // MySqlConnection con10 = new MySqlConnection("SERVER=db4free.net;PORT=3306;DATABASE=banitest1;UID=mrklen;PWD=2468101214;old guids=true");
                    // MySqlConnection con10 = new MySqlConnection("SERVER=samfreeonline.com;PORT=3306;DATABASE=samfreeo_jadels_kitchen;UID=samfreeo;PWD=A9&qTfmSoYc9;old guids=true");
                    con10.Open();
                    MySqlCommand cmd10;
                    cmd10 = con10.CreateCommand();
                    cmd10.CommandText = "SELECT * FROM staff WHERE username ='" + Uname.Text + "' and PASSWORD='" + Pass.Text + "'";


                    MySqlDataAdapter Adpt10 = new MySqlDataAdapter(cmd10);
                    DataTable tbl10 = new DataTable();
                    Adpt10.Fill(tbl10);

                    if (tbl10.Rows.Count > 0)
                    {

                        // bunifuPages1.SelectedTab = tabPage5;


                        byte[] img = (byte[])tbl10.Rows[0][0];

                        MemoryStream ms = new MemoryStream(img);
                        Lpic.Image = Image.FromStream(ms);


                        // string Utype="", Atype="", klens = "donratily@gmail.com", Bodyk="",Smpt = "smtp.gmail.com", Passs= "vcqvjdbwcpsjwquk",from = "klentechs@gmail.com", Fname = "", Eid = "", utype = "",Email= "", atype="";
                        Program.globalString = tbl10.Rows[0][2].ToString();
                        Program.gname = tbl10.Rows[0][3].ToString();
                        Fname = tbl10.Rows[0][3].ToString();
                        Eid = tbl10.Rows[0][2].ToString();
                        Program.id = tbl10.Rows[0][2].ToString();
                        Utype = tbl10.Rows[0][8].ToString();
                        Program.pass = tbl10.Rows[0][7].ToString();
                        Atype = tbl10.Rows[0][12].ToString();
                        int kk = new Random().Next(1000, 9999);
                        Bodyk = kk.ToString();
                        //MessageBox.Show(kk.ToString());

                        //........................ sending of the email....................



                        //Body1.Text = " Hi " + Fname + richTextBox1.Text + Bodyk + Bodyk1.Text;

                        //Subject2.Text = "LOGIN IN ACCESS REQUIRED! " + Fname;
                        //MailMessage mail = new MailMessage(from, Uname.Text, Subject2.Text, Body1.Text);
                        //SmtpClient client = new SmtpClient(Smpt)
                        //{
                        //    Port = 587,
                        //    Credentials = new System.Net.NetworkCredential(from, Passs),
                        //    EnableSsl = true
                        //};
                        // client.Send(mail);


                        //SmtpClient client = new SmtpClient(Smpt);
                        //client.Port = 587;
                        //client.Credentials = new System.Net.NetworkCredential(from, Passs);
                        //client.EnableSsl = true;
                        //client.Send(mail);
                       


                        

                        // MessageBox.Show("GRANTED " + Fname+ "   ", "ACCESS GRANTED", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        try
                        {

                            String date = DateTime.Now.ToString("HMss");
                            int NUM2 = new Random().Next(0001, 9999);
                            string ids = NUM2 + date;
                            Program.regid = ids;
                            

                           String dates = DateTime.UtcNow.ToString("yyyy-M-d");
                            String TIME = DateTime.UtcNow.ToString("hh:mm:ss");
                            MySqlConnection con1 = new MySqlConnection(Connect.ConnectionString());

                            con1.Open();
                            MySqlCommand cmd1;
                            cmd1 = con1.CreateCommand();
                            //INSERT INTO add_patient (PATIENT_ID, FULL_NAME, GENDER, DATE_OF_BIRTH, AGE, MARITAL_STATUS, EMAIL, CONTACT, CITY, RESIDENCIAL_ADDRESS) VALUES (, , , , , , , , , )
                            cmd1.CommandText = "INSERT INTO `register_j`(ID,`EMPLOYEE_ID`, `FULL_NAME`,`LOGIN TIME`, `LOG OUT TIME`, `STATUS`, `USER_TYPE`,  `DATE`)" +
                                " VALUES (@ID,@ab,@aa,@lt,@lot,@bb,@cc,@dd)";
                            //cmd1.Parameters.AddWithValue("@img", Lpic.Image);
                            cmd1.Parameters.AddWithValue("@ID", ids);
                            cmd1.Parameters.AddWithValue("@ab", Eid);
                            cmd1.Parameters.AddWithValue("@aa", Fname);
                            cmd1.Parameters.AddWithValue("@bb", "ONLINE");
                            cmd1.Parameters.AddWithValue("@cc", Utype);
                            cmd1.Parameters.AddWithValue("@dd", dates);
                            cmd1.Parameters.AddWithValue("@lt", TIME);
                            cmd1.Parameters.AddWithValue("@lot",  "ONLINE");


                            cmd1.ExecuteNonQuery();

                            //MessageBox.Show(Utype);
                            //return;

                            if (Utype == "ADMIN")
                            {


                                Invoke((MethodInvoker)delegate {
                                    
                                ADMIN ADM = new ADMIN();

                                ADM.Show();
                                ADM.Displayname.Text = Fname;
                                ADM.Emname.Text = Fname;
                                ADM.Displaypic.Image = Lpic.Image;
                                ADM.Displaypic1.Image = Lpic.Image;

                                    Program.pass = "ACTIVEs";

                                Hide();
                                });

                                //ADM.Eids.Text = Eid;

                                //Notification Ns = new Notification();
                                //Ns.Show();
                                //Ns.Showimg.Image = Lpic.Image;
                                //Ns.Showname.Text = Fname.Text;

                                //Upload_Data Upams = new Upload_Data();

                                //Upams.Show();
                            }
                            else if (Utype == "USER")
                            {

                                Invoke((MethodInvoker)delegate {

                                    Sales ADM = new Sales();

                                    ADM.Show();
                                  
                                    ADM.Emname.Text = Fname;
                                    ADM.Simage.Image = Lpic.Image;
                                    Program.pass = "ACTIVE";
                                    // ADM.Displaypic1.Image = Lpic.Image;
                                    Hide();
                                });

                            }
                            else
                            {
                                MessageBox.Show("Access Denied"); 
                                return;
                            }
                            Invoke((MethodInvoker)delegate {
                            Uname.Clear();
                            //Pwait.Text = "";
                            Pass.Clear();
                               
                            });

                        }

                        catch (Exception p)
                        {
                            MessageBox.Show(p.Message);
                            //Pwait1.Text = ""
                            Invoke((MethodInvoker)delegate {
                                Vpic.Visible = false; 
                                return;
                            });
                         
                           // Vdetails.Visible = false;
                        }






                        //Messagebx mks = new Messagebx();
                        //mks.ShowDialog();




                        // Changes();


                    }
                    else
                    {

                        MessageBox.Show("Incorrect Email or Password", "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        //Lprogress.Visible = false;bunifuPages1.SelectedTab = tabPage2;
                        Invoke((MethodInvoker)delegate {
                            Vpic.Visible = false; Welc.Text = "Welcome Back!"; 
                            return;
                        });
                        //Welc.Invoke((MethodInvoker)delegate { Vpic.Visible = false; });




                    }




                }
                catch (Exception s)
                {
                    MessageBox.Show(s.Message);
                    Invoke((MethodInvoker)delegate {
                        //Pwait.Text = "";

                        Vpic.Visible = false;
                    });
                    //Lprogress.Visible = false;

                }

            }).Start();
        }
    }
}
