//using Bunifu.Dataviz.WinForms;
////using MySqlConnector;
//using System;
//using System.Collections.Generic;
//using System.ComponentModel;
//using System.Data;
//using System.Drawing;
//using System.Globalization;
//using System.Linq;
//using System.Net;
//using System.Text;
//using System.Threading;
//using System.Threading.Tasks;
//using System.Windows.Forms;
////using Bunifu.UI.WinForms.BunifuAnimatorNS;
//using MySql.Data.MySqlClient;

//namespace GSHOPYSYTEM
//{
//    public partial class PROCUREMENT : Form
//    {
//        public PROCUREMENT()
//        {
//            InitializeComponent();
//        }



//void RenderChart1()
//{
//    try
//    {

//        //Bunifu.Dataviz.WinForms.BunifuDatavizAdvanced.Canvas canvas = new Bunifu.Dataviz.Canvas();
//        //Bunifu.Dataviz.WinForms.BunifuDatavizAdvanced.Canvas;
//        BunifuDatavizAdvanced.Canvas canvas = new BunifuDatavizAdvanced.Canvas();
//        BunifuDatavizAdvanced.DataPoint dataPoint = new BunifuDatavizAdvanced.DataPoint(BunifuDatavizAdvanced._type.Bunifu_pie);

//        dataPoint.addLabely("sa", 545);
//        dataPoint.addLabely("sfa", 98);
//        dataPoint.addLabely("adsasdas", 552);
//        dataPoint.addLabely("fasfa", 55);
//        dataPoint.addLabely("asfasf", 196);
//        dataPoint.addLabely("sdsads", 255);
//        dataPoint.addLabely("asdasd", 255);
//        dataPoint.addLabely("asdasdas", 98);
//        dataPoint.addLabely("dsadda", 55);
//        dataPoint.addLabely("asfasf", 525);
//        dataPoint.addLabely("sdasdada", 196);
//        dataPoint.addLabely("asdasd", 525);
//        canvas.addData(dataPoint);
//        Chart1.Render(canvas);
//        timer1.Stop();
//    }
//    catch (Exception p)
//    {
//        MessageBox.Show(p.Message);
//    }


//}



//        private void PROCUREMENT_Load(object sender, EventArgs e)
//        {

//        }

//        private void Ivrefcat_Click(object sender, EventArgs e)
//        {

//        }



//        private void BtnUpinvenrf_Click(object sender, EventArgs e)
//        {

//            // Sheload.Visible = true;

//            new Thread(() =>
//            {
//                //Thread.Sleep(1000);


//                Invoke((MethodInvoker)delegate
//                {
//                    if (Application.OpenForms.OfType<Pwait>().Count() == 1)
//                        Application.OpenForms.OfType<Pwait>().First().Close();
//                    Pwait Up = new Pwait();
//                    Up.Waitmesage.Text = "Refreshing...\r\nPlease Wait...";
//                    Up.Show();

//                });


//                try
//                {
//                    MySqlConnection copas = new MySqlConnection(Connect.ConnectionString());
//                    copas.Open();
//                    MySqlCommand cmd11;
//                    cmd11 = copas.CreateCommand();
//                    cmd11.CommandText = "SELECT  * FROM `inventory`";
//                    MySqlDataAdapter Adptot1 = new MySqlDataAdapter(cmd11);
//                    DataTable tbq1 = new DataTable();
//                    Adptot1.Fill(tbq1);
//                    Invoke((MethodInvoker)delegate {
//                        Gridinvent.DataSource = tbq1;

//                        Invoke((MethodInvoker)delegate {
//                            if (Application.OpenForms.OfType<Pwait>().Count() == 1)
//                                Application.OpenForms.OfType<Pwait>().First().Close();

//                        });
//                        //Sheload.Visible = false;
//                    });
//                    //Bkgrid1.DataSource = tbq;
//                    // MessageBox.Show("Refresh successfully");
//                }
//                catch (Exception p)
//                {
//                    Invoke((MethodInvoker)delegate {
//                        if (Application.OpenForms.OfType<Pwait>().Count() == 1)
//                            Application.OpenForms.OfType<Pwait>().First().Close();

//                    });
//                    //Sheload.Visible = false;
//                    MessageBox.Show(p.Message);
//                }
//            }).Start();
//        }



//        private void tabPage1_Click(object sender, EventArgs e)
//        {

//        }

//        private void Prodash_Click(object sender, EventArgs e)
//        {
//            bunifuPages1.SelectedTab = tabPage1;
//            Dashinfo.Text = "DASHBOARD";
//            //Referesh();
//        }

//        public void Invengen()
//        {
//            String dates = DateTime.Now.ToString("hhmmss");
//            dates = dates.Substring(dates.Length - 3, 3);
//            //MessageBox.Show(dates);

//            int NUM2 = new Random().Next(0001, 99999);
//            //int NUM3 = new Random().Next(0001, 9999);

//            Txtivenpcode.Text = "INVENT" + NUM2 + "0" + dates;
//            //MessageBox.Show(CIDS);
//        }
//        private void Proinvent_Click(object sender, EventArgs e)
//        {
//            Dashinfo.Text = "INVENTORY";
//            bunifuPages1.SelectedTab = tabPage3;
//            Invengen();
//        }

//        private void Prosettings_Click(object sender, EventArgs e)
//        {
//            Dashinfo.Text = "SETTINGS";
//            bunifuPages1.SelectedTab = tabPage2;
//           // Invengen();
//        }

//        private void Invadnew_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
//        {
//            Inventorytitle.Text = "ADD NEW INVENTORY";
//            bunifuPages7.SelectedTab = tabPage27;
//            Invengen();
//        }

//        private void Ivrefcat_Click_1(object sender, EventArgs e)
//        {

//            Catload.Visible = true;
//            new Thread(() =>
//            {
//                //Thread.Sleep(1000);

//                Invoke((MethodInvoker)delegate
//                {


//                });

//                try
//                {
//                    MySqlConnection copas = new MySqlConnection(Connect.ConnectionString());
//                    copas.Open();
//                    MySqlCommand cmd11;
//                    cmd11 = copas.CreateCommand();
//                    cmd11.CommandText = "SELECT  `category` FROM `inventorycat`";
//                    MySqlDataAdapter Adptot1 = new MySqlDataAdapter(cmd11);
//                    DataTable tbq1 = new DataTable();
//                    Adptot1.Fill(tbq1);
//                    Invoke((MethodInvoker)delegate
//                    {
//                        if (Application.OpenForms.OfType<Pwait>().Count() == 1)
//                            Application.OpenForms.OfType<Pwait>().First().Close();
//                        Txtivencats.DataSource = tbq1;
//                        Txtivencats.DisplayMember = "category";
//                        Txtivencats.Text = "";
//                        Catload.Visible = false;
//                    });
//                    //Bkgrid1.DataSource = tbq;
//                    //MessageBox.Show("Refresh successfully");
//                }
//                catch (Exception p)
//                {
//                    Catload.Visible = true;

//                    MessageBox.Show(p.Message);
//                }
//            }).Start();
//        }

//        private void Btnvenlocrf_Click_1(object sender, EventArgs e)
//        {
//            Locload.Visible = true;
//            new Thread(() =>
//            {
//                //Thread.Sleep(1000);




//                try
//                {
//                    MySqlConnection copas = new MySqlConnection(Connect.ConnectionString());
//                    copas.Open();
//                    MySqlCommand cmd11;
//                    cmd11 = copas.CreateCommand();
//                    cmd11.CommandText = "SELECT  `location` FROM `inventoryloc`";
//                    MySqlDataAdapter Adptot1 = new MySqlDataAdapter(cmd11);
//                    DataTable tbq1 = new DataTable();
//                    Adptot1.Fill(tbq1);
//                    Invoke((MethodInvoker)delegate {
//                        if (Application.OpenForms.OfType<Pwait>().Count() == 1)
//                            Application.OpenForms.OfType<Pwait>().First().Close();

//                        Txtvenloc.DataSource = tbq1;
//                        Txtvenloc.DisplayMember = "location";
//                        Txtvenloc.Text = "";
//                        Locload.Visible = false;
//                    });
//                    //Bkgrid1.DataSource = tbq;
//                    //  MessageBox.Show("Refresh successfully");
//                }
//                catch (Exception p)
//                {

//                    Locload.Visible = false;

//                    MessageBox.Show(p.Message);
//                }
//            }).Start();
//        }

//        private void Btnvenbinrf_Click_1(object sender, EventArgs e)
//        {


//            Sheload.Visible = true;

//            new Thread(() =>
//            {
//                //Thread.Sleep(1000);


//                //Invoke((MethodInvoker)delegate
//                //{
//                //    if (Application.OpenForms.OfType<Pwait>().Count() == 1)
//                //        Application.OpenForms.OfType<Pwait>().First().Close();
//                //    Pwait Up = new Pwait();
//                //    Up.Waitmesage.Text = "Updating...\r\nPlease Wait...";
//                //    Up.Show();

//                //});


//                try
//                {
//                    MySqlConnection copas = new MySqlConnection(Connect.ConnectionString());
//                    copas.Open();
//                    MySqlCommand cmd11;
//                    cmd11 = copas.CreateCommand();
//                    cmd11.CommandText = "SELECT  `SHELVE/BIN` FROM `inventorybin`";
//                    MySqlDataAdapter Adptot1 = new MySqlDataAdapter(cmd11);
//                    DataTable tbq1 = new DataTable();
//                    Adptot1.Fill(tbq1);
//                    Invoke((MethodInvoker)delegate {
//                        Txtivenbins.DataSource = tbq1;
//                        Txtivenbins.DisplayMember = "SHELVE/BIN";
//                        Txtivenbins.Text = "";

//                        Sheload.Visible = false;
//                    });
//                    //Bkgrid1.DataSource = tbq;
//                    // MessageBox.Show("Refresh successfully");
//                }
//                catch (Exception p)
//                {
//                    Sheload.Visible = false;
//                    MessageBox.Show(p.Message);
//                }
//            }).Start();
//        }

//        private void Btninventsave_Click_1(object sender, EventArgs e)
//        {
//            if (Txtivenpname.Text == "")
//            {
//                MessageBox.Show("please enter product name", "Empty field required", MessageBoxButtons.OK, MessageBoxIcon.Information);
//                Txtivenpname.Focus();
//                return;
//            }

//            if (Txtivenpcode.Text == "")
//            {
//                MessageBox.Show("please enter product code", "Empty field required", MessageBoxButtons.OK, MessageBoxIcon.Information);
//                // Emstid.Focus();
//                return;
//            }
//            else if (Txteventiquan.Text == "" || Txteventiquan.Text == "0")
//            {
//                MessageBox.Show("please enter initial quantity", "Empty field required", MessageBoxButtons.OK, MessageBoxIcon.Information);
//                Txteventiquan.Focus();
//                return;
//            }
//            try
//            {
//                int.Parse(Txteventiquan.Text);
//                Double.Parse(Txtivenamount.Text);
//            }
//            catch (Exception p)
//            {
//                MessageBox.Show(p.Message);
//                return;
//            }
//            if (Txtivenamount.Text == "")
//            {
//                MessageBox.Show("please enter unit price ", "Empty field required", MessageBoxButtons.OK, MessageBoxIcon.Information);
//                Txtivenamount.Focus();
//                return;
//            }
//            if (Txtivencats.Text == null || Txtivencats.Text == "")
//            {
//                MessageBox.Show("please select product category", "Empty field required", MessageBoxButtons.OK, MessageBoxIcon.Information);
//                Txtivencats.Focus();
//                return;
//            }
//            if (Txtvenloc.Text == null || Txtvenloc.Text == "")
//            {
//                MessageBox.Show("please select product location", "Empty field required", MessageBoxButtons.OK, MessageBoxIcon.Information);
//                Txtvenloc.Focus();
//                return;
//            }
//            if (Txtivenbins.Text == null || Txtivenbins.Text == "")
//            {
//                MessageBox.Show("please select product selve number", "Empty field required", MessageBoxButtons.OK, MessageBoxIcon.Information);
//                Txtivenbins.Focus();
//                return;
//            }
//            if (TxtIvenrfrom.Text == "")
//            {
//                MessageBox.Show("please enter recieved from", "Empty field required", MessageBoxButtons.OK, MessageBoxIcon.Information);
//                TxtIvenrfrom.Focus();
//                return;
//            }


//            Txtivenamount.Text = string.Format("{0:n}", double.Parse(Txtivenamount.Text));

//            Double uprice = 0, quan = 0, cal = 0;
//            string price = "";

//            quan = double.Parse(Txteventiquan.Text);
//            uprice = double.Parse(Txtivenamount.Text);
//            //int.Parse(Attnofdays.Text);

//            cal = quan * uprice;
//            price = cal.ToString();
//            price = string.Format("{0:n}", double.Parse(price));
//            MessageBox.Show(price);

//            // return;
//            Edate.ResetText();
//            //Txtdate.ResetText();


//            new Thread(() =>
//            {
//                //Thread.Sleep(1000);


//                Invoke((MethodInvoker)delegate
//                {
//                    if (Application.OpenForms.OfType<Pwait>().Count() == 1)
//                        Application.OpenForms.OfType<Pwait>().First().Close();
//                    Pwait Up = new Pwait();
//                    Up.Waitmesage.Text = "Saving...\r\nPlease Wait...";
//                    Up.Show();

//                });

//                try
//                {



//                    MySqlConnection copa = new MySqlConnection(Connect.ConnectionString());
//                    copa.Open();
//                    MySqlCommand cmd1;
//                    cmd1 = copa.CreateCommand();
//                    cmd1.CommandText = "INSERT INTO `inventory`(`PRODUCT NAME`, `PRODUCT CODE`," +
//                        " `INITIAL QUANTITY`, `UNIT PRICE`,`TOTAL`, `CATEGORY`, `LOCATION`, `SHILVE/BIN`," +
//                        " `RECIEVED FROM`, `EMPLOYEE NAME`, `DATE`, `TIME`) VALUES" +
//                        "(@ax, @axl,@bxS,  @bx,@TOTAL, @cx,@dd,@axs, @ab,  @abc, @abd,@abe)";

//                    cmd1.Parameters.AddWithValue("@ax", Txtivenpname.Text);
//                    cmd1.Parameters.AddWithValue("@axl", Txtivenpcode.Text);
//                    cmd1.Parameters.AddWithValue("@bxS", Txteventiquan.Text);
//                    cmd1.Parameters.AddWithValue("@bx", Txtivenamount.Text);
//                    cmd1.Parameters.AddWithValue("@TOTAL", price);
//                    Invoke((MethodInvoker)delegate {

//                        cmd1.Parameters.AddWithValue("@cx", Txtivencats.Text);
//                        cmd1.Parameters.AddWithValue("@dd", Txtvenloc.Text);
//                        cmd1.Parameters.AddWithValue("@axs", Txtivenbins.Text);//

//                    });

//                    cmd1.Parameters.AddWithValue("@ab", TxtIvenrfrom.Text);
//                    cmd1.Parameters.AddWithValue("@abc", Emname.Text);
//                    cmd1.Parameters.AddWithValue("@abd", Edate.Value.ToString("yyyy-MM-dd"));
//                    cmd1.Parameters.AddWithValue("@abe", DateTime.UtcNow.ToString("hh:mm:ss"));
//                    //cmd1.Parameters.AddWithValue("@abf", Emaddress.Text);
//                    //cmd1.Parameters.AddWithValue("@abg", EmaccessL.Text); //
//                    //cmd1.Parameters.AddWithValue("@abh", Txttownship.Text);
//                    //cmd1.Parameters.AddWithValue("@abi", Txthousenumber.Text);
//                    //cmd1.Parameters.AddWithValue("@abj", Txtpersonalc1.Text);
//                    //cmd1.Parameters.AddWithValue("@abk", Txtpersonalc2.Text);
//                    //cmd1.Parameters.AddWithValue("@abl", Txttemail.Text);
//                    //cmd1.Parameters.AddWithValue("@abm", Txtnkname.Text);//
//                    //cmd1.Parameters.AddWithValue("@abn", Txtnkaddress.Text);
//                    //cmd1.Parameters.AddWithValue("@abo", Txtnkemail.Text);
//                    //cmd1.Parameters.AddWithValue("@abp", Txtnkcontact.Text);
//                    //cmd1.Parameters.AddWithValue("@abq", Txtnkplacework.Text);
//                    //cmd1.Parameters.AddWithValue("@abs", Doctorid.Text);
//                    //cmd1.Parameters.AddWithValue("@abr", Txtdate.Value);


//                   int klen = cmd1.ExecuteNonQuery();


//                    if(klen > 0)
//                    {
//                        string TITLE = Dashinfo.Text +" / "+ Inventorytitle.Text;
//                        string desc = "ADDED NEW INVENTORY NAMED  \r\n '" + Txtivenpname.Text + "' WITH PRODUCT CODE \r\n '" + Txtivenpcode.Text + "'  ";
//                        // MessageBox.Show("dones");
//                        //MySqlConnection copa = new MySqlConnection(Connect.ConnectionString());
//                        //copa.Open();
//                        //MySqlCommand cmd1;
//                        // cmd1 = copa.CreateCommand();
//                        cmd1.CommandText = "INSERT INTO `tracktrace`(`TITTLE`, `DESCRIPTION`, `EMPLOYEE NAME`, `DATE`, `TIME`) VALUES" +
//                            "(@ax2,@ax1, @cx1,@ddS,@axs1)";

//                        cmd1.Parameters.AddWithValue("@ax2", TITLE);
//                        cmd1.Parameters.AddWithValue("@ax1", desc);
//                        cmd1.Parameters.AddWithValue("@cx1", Emname.Text);
//                        cmd1.Parameters.AddWithValue("@ddS", Edate.Value.ToString("yyyy-M-d"));
//                        cmd1.Parameters.AddWithValue("@axs1", Edate.Value.ToString("hh:mm:ss"));

//                        int cks = cmd1.ExecuteNonQuery();



//                        if (cks > 0)
//                        {

//                                cmd1.CommandText = "SELECT * FROM inventory ";
//                                ////    // cmds.CommandText = "SELECT * FROM employee WHERE CONCAT(Employee_ID, FULL_NAME) LIKE '%" + valuess + "%'";


//                                MySqlDataAdapter Adptot = new MySqlDataAdapter(cmd1);
//                                DataTable tbq = new DataTable();
//                                Adptot.Fill(tbq);

//                                Invoke((MethodInvoker)delegate {
//                                    if (Application.OpenForms.OfType<Pwait>().Count() == 1)
//                                        Application.OpenForms.OfType<Pwait>().First().Close();

//                                    Inventgrid.DataSource = tbq;

//                                    Messagebx kk = new Messagebx();
//                                    kk.ShowDialog();
//                                    Txtivenpname.Clear();
//                                    Txtivenpcode.Clear();
//                                    Txteventiquan.Clear();
//                                    Txtivenamount.Clear();
//                                    Txtivencats.Text = null;
//                                    Txtvenloc.Text = null;
//                                    Txtivenbins.Text = null;

//                                    TxtIvenrfrom.Clear();
//                                    Invengen();
//                                });
//                                price = "";
//                        }


//                    }



//                    // MessageBox.Show("Saved Successfully", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);




//                    //Txttitle.Text = null;
//                    //Txttfname.Clear();
//                    //TxttMname.Clear();






//                    //Txtnkemail.Clear();
//                    //Txtnkname.Clear();
//                    //Txtnkplacework.Clear();

//                    //Txtdate.ResetText();

//                    //Autogen();

//                }
//                catch (Exception S)
//                {
//                    Invoke((MethodInvoker)delegate
//                    {
//                        if (Application.OpenForms.OfType<Pwait>().Count() == 1)
//                            Application.OpenForms.OfType<Pwait>().First().Close();
//                    });
//                    MessageBox.Show(S.Message);
//                    //MessageBox.Show(S.StackTrace);
//                    //MessageBox.Show(S.Source);
//                    // return;
//                }
//            }).Start();
//        }

//        private void Btnivenvrf_Click_1(object sender, EventArgs e)
//        {


//            new Thread(() =>
//            {
//                //Thread.Sleep(1000);


//                Invoke((MethodInvoker)delegate
//                {
//                    if (Application.OpenForms.OfType<Pwait>().Count() == 1)
//                        Application.OpenForms.OfType<Pwait>().First().Close();
//                    Pwait Up = new Pwait();
//                    Up.Waitmesage.Text = "Refreshing...\r\nPlease Wait...";
//                    Up.Show();

//                });


//                try
//                {
//                    MySqlConnection copas = new MySqlConnection(Connect.ConnectionString());
//                    copas.Open();
//                    MySqlCommand cmd11;
//                    cmd11 = copas.CreateCommand();
//                    cmd11.CommandText = "SELECT  * FROM `inventory`";
//                    MySqlDataAdapter Adptot1 = new MySqlDataAdapter(cmd11);
//                    DataTable tbq1 = new DataTable();
//                    Adptot1.Fill(tbq1);
//                    Invoke((MethodInvoker)delegate {
//                        if (Application.OpenForms.OfType<Pwait>().Count() == 1)
//                            Application.OpenForms.OfType<Pwait>().First().Close();

//                        Inventgrid.DataSource = tbq1;
//                    });
//                    //Bkgrid1.DataSource = tbq;
//                    //Txtivenbins.DisplayMember = "SHELVE/BIN";
//                    //Txtivenbins.Text = "";
//                    //MessageBox.Show("Refresh successfully");
//                }
//                catch (Exception p)

//                {

//                    Invoke((MethodInvoker)delegate {
//                        if (Application.OpenForms.OfType<Pwait>().Count() == 1)
//                            Application.OpenForms.OfType<Pwait>().First().Close();

//                    });
//                    MessageBox.Show(p.Message);
//                }

//            }).Start();
//        }

//        private void Txtivensearchs_TextChanged_1(object sender, EventArgs e)
//        {
//            try
//            {
//                if (Inventgrid.DataSource == null)
//                {
//                    MessageBox.Show("Please Load Items");
//                    //Btnuplcud.Visible = true;
//                    return;
//                }
//                //`ID TYPE`, `ID NUMBER`
//                (Inventgrid.DataSource as DataTable).DefaultView.RowFilter = String.Format(" `EMPLOYEE NAME` LIKE '%" + Txtivensearchs.Text + "%' or `PRODUCT NAME` LIKE '%" + Txtivensearchs.Text + "%' or `PRODUCT CODE` LIKE '%" + Txtivensearchs.Text + "%' or `CATEGORY` LIKE '%" + Txtivensearchs.Text + "%' or `LOCATION` LIKE '%" + Txtivensearchs.Text + "%' or  `SHILVE/BIN` LIKE '%" + Txtivensearchs.Text + "%' or `RECIEVED FROM` LIKE '%" + Txtivensearchs.Text + "%' ");
//                //    (Gridcus.DataSource as DataTable).DefaultView.RowFilter =
//            }
//            catch (Exception p)
//            {
//                MessageBox.Show(p.Message);
//            }
//        }
//        string Upexpide = "";
//        private void Gridinvent_Click(object sender, EventArgs e)
//        {
//            try
//            {
//                Upexpide = Gridinvent.CurrentRow.Cells[0].Value.ToString();

//                Upinvenpname.Text = Gridinvent.CurrentRow.Cells[1].Value.ToString();
//                Upinvenpcode.Text = Gridinvent.CurrentRow.Cells[2].Value.ToString();
//                Upinveninquan.Text = Gridinvent.CurrentRow.Cells[3].Value.ToString();
//                Upinvenuprice.Text = Gridinvent.CurrentRow.Cells[4].Value.ToString();
//                Upinvencat.Text = Gridinvent.CurrentRow.Cells[6].Value.ToString();
//                Upinvenloc.Text = Gridinvent.CurrentRow.Cells[7].Value.ToString();
//                Upinvenshielve.Text = Gridinvent.CurrentRow.Cells[8].Value.ToString();
//                UpinvenRECIEVE.Text = Gridinvent.CurrentRow.Cells[9].Value.ToString();
//                //Expuprecieve.Text = Expupgrid.CurrentRow.Cells[9].Value.ToString();
//                //Expupissby.Text = Expupgrid.CurrentRow.Cells[10].Value.ToString();
//                //Expupdate.Text = Expupgrid.CurrentRow.Cells[11].Value.ToString();
//                //idssss = Expupgrid.CurrentRow.Cells[0].Value.ToString();
//                //idssss = Expupgrid.CurrentRow.Cells[0].Value.ToString();
//                //idssss = Expupgrid.CurrentRow.Cells[0].Value.ToString();
//                //idssss = Expupgrid.CurrentRow.Cells[0].Value.ToString();
//                //idssss = Expupgrid.CurrentRow.Cells[0].Value.ToString();
//                //idssss = Expupgrid.CurrentRow.Cells[0].Value.ToString();
//                //idssss = Expupgrid.CurrentRow.Cells[0].Value.ToString();
//                //idssss = Expupgrid.CurrentRow.Cells[0].Value.ToString();
//                //idssss = Expupgrid.CurrentRow.Cells[0].Value.ToString();
//                //idssss = Expupgrid.CurrentRow.Cells[0].Value.ToString();


//            }
//            catch (Exception P)
//            {
//                MessageBox.Show(P.Message);
//            }
//        }

//        private void Upinvencarrf_Click(object sender, EventArgs e)
//        {

//            Upcload.Visible = true;

//            new Thread(() =>
//            {
//                //Thread.Sleep(1000);


//                //Invoke((MethodInvoker)delegate
//                //{
//                //    if (Application.OpenForms.OfType<Pwait>().Count() == 1)
//                //        Application.OpenForms.OfType<Pwait>().First().Close();
//                //    Pwait Up = new Pwait();
//                //    Up.Waitmesage.Text = "Updating...\r\nPlease Wait...";
//                //    Up.Show();

//                //});


//                try
//                {
//                    MySqlConnection copas = new MySqlConnection(Connect.ConnectionString());
//                    copas.Open();
//                    MySqlCommand cmd11;
//                    cmd11 = copas.CreateCommand();
//                    cmd11.CommandText = "SELECT  `category` FROM `inventorycat`";
//                    MySqlDataAdapter Adptot1 = new MySqlDataAdapter(cmd11);
//                    DataTable tbq1 = new DataTable();
//                    Adptot1.Fill(tbq1);
//                    Invoke((MethodInvoker)delegate {
//                        Upinvencat.DataSource = tbq1;
//                        Upinvencat.DisplayMember = "category";
//                        //Upinvencat.Text = "";

//                        Upcload.Visible = false;
//                    });
//                    //Bkgrid1.DataSource = tbq;
//                    // MessageBox.Show("Refresh successfully");
//                }
//                catch (Exception p)
//                {
//                    Upcload.Visible = false;
//                    MessageBox.Show(p.Message);
//                }
//            }).Start();
//        }

//        private void Upinvenlocrf_Click(object sender, EventArgs e)
//        {

//            Uplload.Visible = true;

//            new Thread(() =>
//            {
//                //Thread.Sleep(1000);


//                //Invoke((MethodInvoker)delegate
//                //{
//                //    if (Application.OpenForms.OfType<Pwait>().Count() == 1)
//                //        Application.OpenForms.OfType<Pwait>().First().Close();
//                //    Pwait Up = new Pwait();
//                //    Up.Waitmesage.Text = "Updating...\r\nPlease Wait...";
//                //    Up.Show();

//                //});


//                try
//                {
//                    MySqlConnection copas = new MySqlConnection(Connect.ConnectionString());
//                    copas.Open();
//                    MySqlCommand cmd11;
//                    cmd11 = copas.CreateCommand();
//                    cmd11.CommandText = "SELECT  `location` FROM `inventoryloc`";
//                    MySqlDataAdapter Adptot1 = new MySqlDataAdapter(cmd11);
//                    DataTable tbq1 = new DataTable();
//                    Adptot1.Fill(tbq1);
//                    Invoke((MethodInvoker)delegate {
//                        Upinvenloc.DataSource = tbq1;
//                        Upinvenloc.DisplayMember = "location";
//                        // Upinvenloc.Text = "";

//                        Uplload.Visible = false;
//                    });
//                    //Bkgrid1.DataSource = tbq;
//                    // MessageBox.Show("Refresh successfully");
//                }
//                catch (Exception p)
//                {
//                    Uplload.Visible = false;
//                    MessageBox.Show(p.Message);
//                }
//            }).Start();
//        }

//        private void Upinvenrf_Click(object sender, EventArgs e)
//        {

//            Upsload.Visible = true;

//            new Thread(() =>
//            {
//                //Thread.Sleep(1000);


//                //Invoke((MethodInvoker)delegate
//                //{
//                //    if (Application.OpenForms.OfType<Pwait>().Count() == 1)
//                //        Application.OpenForms.OfType<Pwait>().First().Close();
//                //    Pwait Up = new Pwait();
//                //    Up.Waitmesage.Text = "Updating...\r\nPlease Wait...";
//                //    Up.Show();

//                //});


//                try
//                {
//                    MySqlConnection copas = new MySqlConnection(Connect.ConnectionString());
//                    copas.Open();
//                    MySqlCommand cmd11;
//                    cmd11 = copas.CreateCommand();
//                    cmd11.CommandText = "SELECT  `SHELVE/BIN` FROM `inventorybin`";
//                    MySqlDataAdapter Adptot1 = new MySqlDataAdapter(cmd11);
//                    DataTable tbq1 = new DataTable();
//                    Adptot1.Fill(tbq1);
//                    Invoke((MethodInvoker)delegate {
//                        Upinvenshielve.DataSource = tbq1;
//                        Upinvenshielve.DisplayMember = "SHELVE/BIN";
//                        // Upinvenshielve.Text = "";

//                        Upsload.Visible = false;
//                    });
//                    //Bkgrid1.DataSource = tbq;
//                    // MessageBox.Show("Refresh successfully");
//                }
//                catch (Exception p)
//                {
//                    Upsload.Visible = false;
//                    MessageBox.Show(p.Message);
//                }
//            }).Start();
//        }

//        private void Updateinven_Click(object sender, EventArgs e)
//        {

//            if (Upexpide == "")
//            {
//                MessageBox.Show("Please select items to edit");
//                //  Expupcat.Focus();
//                return;
//            }

//            if (Upinvenpname.Text == "")
//            {
//                MessageBox.Show("please enter product name", "Empty field required", MessageBoxButtons.OK, MessageBoxIcon.Information);
//                Upinvenpname.Focus();
//                return;
//            }

//            if (Upinvenpcode.Text == "")
//            {
//                MessageBox.Show("please enter product code", "Empty field required", MessageBoxButtons.OK, MessageBoxIcon.Information);
//                // Emstid.Focus();
//                return;
//            }
//            else if (Upinveninquan.Text == "" || Txteventiquan.Text == "0")
//            {
//                MessageBox.Show("please enter initial quantity", "Empty field required", MessageBoxButtons.OK, MessageBoxIcon.Information);
//                Upinveninquan.Focus();
//                return;
//            }
//            try
//            {
//                int.Parse(Upinveninquan.Text);
//                Double.Parse(Upinvenuprice.Text);
//            }
//            catch (Exception p)
//            {
//                MessageBox.Show("Please enter a valid figure", "numbers only");
//                return;
//            }
//            if (Upinvenuprice.Text == "")
//            {
//                MessageBox.Show("please enter unit price ", "Empty field required", MessageBoxButtons.OK, MessageBoxIcon.Information);
//                Upinvenuprice.Focus();
//                return;
//            }
//            if (Upinvencat.Text == null || Upinvencat.Text == "")
//            {
//                MessageBox.Show("please select product category", "Empty field required", MessageBoxButtons.OK, MessageBoxIcon.Information);
//                Upinvencat.Focus();
//                return;
//            }
//            if (Upinvenloc.Text == null || Txtvenloc.Text == "")
//            {
//                MessageBox.Show("please select product location", "Empty field required", MessageBoxButtons.OK, MessageBoxIcon.Information);
//                Upinvenloc.Focus();
//                return;
//            }
//            if (Upinvenshielve.Text == null || Txtivenbins.Text == "")
//            {
//                MessageBox.Show("please select product selve number", "Empty field required", MessageBoxButtons.OK, MessageBoxIcon.Information);
//                Upinvenshielve.Focus();
//                return;
//            }
//            if (UpinvenRECIEVE.Text == "")
//            {
//                MessageBox.Show("please enter recieved from", "Empty field required", MessageBoxButtons.OK, MessageBoxIcon.Information);
//                UpinvenRECIEVE.Focus();
//                return;
//            }


//            Upinvenuprice.Text = string.Format("{0:n}", double.Parse(Upinvenuprice.Text));

//            Double uprice = 0, quan = 0, cal = 0;
//            string price = "";

//            quan = double.Parse(Upinveninquan.Text);
//            uprice = double.Parse(Upinvenuprice.Text);
//            //int.Parse(Attnofdays.Text);

//            cal = quan * uprice;
//            price = cal.ToString();
//            price = string.Format("{0:n}", double.Parse(price));
//            // MessageBox.Show(price);


//            // return;
//            Edate.ResetText();
//            //Txtdate.ResetText();


//            //try
//            //{
//            //    double.Parse(Expupamount.Text);
//            //}
//            //catch
//            //{
//            //    MessageBox.Show("invalid character numbers only", "Amount", MessageBoxButtons.OK, MessageBoxIcon.Information);
//            //    Expupamount.Focus();
//            //    return;
//            //}




//            new Thread(() =>
//            {
//                //Thread.Sleep(1000);


//                Invoke((MethodInvoker)delegate
//                {
//                    if (Application.OpenForms.OfType<Pwait>().Count() == 1)
//                        Application.OpenForms.OfType<Pwait>().First().Close();
//                    Pwait Up = new Pwait();
//                    Up.Waitmesage.Text = "Updating...\r\nPlease Wait...";
//                    Up.Show();

//                    Upinvenuprice.Text = string.Format("{0:n}", double.Parse(Upinvenuprice.Text));
//                });

//                try
//                {




//                    MySqlConnection conQQs = new MySqlConnection(Connect.ConnectionString());
//                    conQQs.Open();
//                    MySqlCommand cmd1;
//                    cmd1 = conQQs.CreateCommand();
//                    cmd1.CommandText = "UPDATE `inventory` SET `PRODUCT NAME`=@img, `PRODUCT CODE`=@aa" +
//                    ",`INITIAL QUANTITY`=@bb,`UNIT PRICE`=@cc,`TOTAL`=@total,`CATEGORY`=@dd,`LOCATION`=@ee,`SHILVE/BIN`=@ff," +
//                    "`RECIEVED FROM`=@gg WHERE ID    ='" + Upexpide + "'";
//                    //SET IMAGE=-1,EMPLOYEE_ID=-2,FULL_NAME=-3,GENDER=-4,DATE_OF_BIRTH=-5,POSITION=-6,CONTACT=-7,ADDRESS=-8,EMAIL=-9,NEXT_OF_KIN_NAME=-10,NEXT_OF_KIN_NUMERBR=-11,USERNAME=-12,PASSWORD=-13 WHERE 1

//                    //`IMAGE`, `EMPLOYEE ID`, `FULLNAME`, `SEX`, `AGE`, `EMAIL`, `PERSONAL TELEPHONE`, `OFFICE TELEPHONE`, `EMERGENCY CONTACT`, `NATIONALITY`, `ID TYPE`, `NATIONAL ID`, `CURRENT PLAC OF WORK`, `YEARS OF EXPERIENCE`, `PIN`, `USERNAME`, `PASSWORD`, `ACCESS TYPE`, `OCCUPATIONAL ROLE`
//                    Invoke((MethodInvoker)delegate {


//                        cmd1.Parameters.AddWithValue("@ee", Upinvenloc.Text);
//                        cmd1.Parameters.AddWithValue("@ff", Upinvenshielve.Text);
//                        cmd1.Parameters.AddWithValue("@dd", Upinvencat.Text);
//                    });
//                    cmd1.Parameters.AddWithValue("@total", price);
//                    cmd1.Parameters.AddWithValue("@img", Upinvenpname.Text);
//                    cmd1.Parameters.AddWithValue("@aa", Upinvenpcode.Text);
//                    cmd1.Parameters.AddWithValue("@bb", Upinveninquan.Text);
//                    cmd1.Parameters.AddWithValue("@cc", Upinvenuprice.Text);
//                    cmd1.Parameters.AddWithValue("@gg", UpinvenRECIEVE.Text);








//                   int kks =  cmd1.ExecuteNonQuery();

//                    if (kks > 0)
//                    {
//                        string TITLE = Dashinfo.Text + " / " + "UPDATE INVENTORY";
//                        string desc = "UPDATED INVENTORY WITH INVENTORY CODE  \r\n '" + Upinvenpcode.Text + "'  ";
//                        // MessageBox.Show("dones");
//                        //MySqlConnection copa = new MySqlConnection(Connect.ConnectionString());
//                        //copa.Open();
//                        //MySqlCommand cmd1;
//                        // cmd1 = copa.CreateCommand();
//                        cmd1.CommandText = "INSERT INTO `tracktrace`(`TITTLE`, `DESCRIPTION`, `EMPLOYEE NAME`, `DATE`, `TIME`) VALUES" +
//                            "(@ax,@ax1, @cx,@ddS,@axs)";

//                        cmd1.Parameters.AddWithValue("@ax", TITLE);
//                        cmd1.Parameters.AddWithValue("@ax1", desc);
//                        cmd1.Parameters.AddWithValue("@cx", Emname.Text);
//                        cmd1.Parameters.AddWithValue("@ddS", Edate.Value.ToString("yyyy-M-d"));
//                        cmd1.Parameters.AddWithValue("@axs", Edate.Value.ToString("hh:mm:ss"));

//                        int cks = cmd1.ExecuteNonQuery();

//                        if (cks > 0)
//                        {

//                            cmd1.CommandText = "SELECT  * FROM `inventory`";
//                            MySqlDataAdapter Adptot1 = new MySqlDataAdapter(cmd1);
//                            DataTable tbq1 = new DataTable();
//                            Adptot1.Fill(tbq1);

//                            //MessageBox.Show("Updated Successfully", "UPDATED", MessageBoxButtons.OK, MessageBoxIcon.Information);
//                            Invoke((MethodInvoker)delegate {
//                                if (Application.OpenForms.OfType<Pwait>().Count() == 1)
//                                    Application.OpenForms.OfType<Pwait>().First().Close();
//                                Gridinvent.DataSource = tbq1;
//                                Messagebx MS = new Messagebx();
//                                MS.ShowDialog();

//                                // Expupcat.itClear();

//                                Upexpide = "";
//                                Upinvenshielve.Text = null;
//                                Upinvencat.Text = null;
//                                Upinvenloc.Text = null;
//                                Upinvenpname.Clear();
//                                Upinvenpcode.Clear();
//                                Upinveninquan.Clear();
//                                Upinvenuprice.Clear();
//                                UpinvenRECIEVE.Clear();


//                            });
//                        }


//                    }



//                }
//                catch (Exception p)
//                {
//                    Invoke((MethodInvoker)delegate {
//                        if (Application.OpenForms.OfType<Pwait>().Count() == 1)
//                            Application.OpenForms.OfType<Pwait>().First().Close();

//                    });
//                    MessageBox.Show(p.Message);
//                }
//            }).Start();
//        }

//        private void Adstrf_Click(object sender, EventArgs e)
//        {









//            new Thread(() =>
//            {
//                //Thread.Sleep(1000);


//                Invoke((MethodInvoker)delegate
//                {
//                    if (Application.OpenForms.OfType<Pwait>().Count() == 1)
//                        Application.OpenForms.OfType<Pwait>().First().Close();
//                    Pwait Up = new Pwait();
//                    Up.Waitmesage.Text = "Refreshing...\r\nPlease Wait...";
//                    Up.Show();

//                });


//                try
//                {
//                    MySqlConnection copas = new MySqlConnection(Connect.ConnectionString());
//                    copas.Open();
//                    MySqlCommand cmd11;
//                    cmd11 = copas.CreateCommand();
//                    cmd11.CommandText = "SELECT  `ID`,`PRODUCT CODE`, `PRODUCT NAME`,`INITIAL QUANTITY`,`UNIT PRICE`,TOTAL FROM `inventory`";
//                    MySqlDataAdapter Adptot1 = new MySqlDataAdapter(cmd11);
//                    DataTable tbq1 = new DataTable();
//                    Adptot1.Fill(tbq1);
//                    Invoke((MethodInvoker)delegate {

//                        Invoke((MethodInvoker)delegate {
//                            if (Application.OpenForms.OfType<Pwait>().Count() == 1)
//                                Application.OpenForms.OfType<Pwait>().First().Close();

//                        });
//                        Adstgrid.DataSource = tbq1;
//                        //Sheload.Visible = false;
//                    });
//                    //Bkgrid1.DataSource = tbq;
//                    // MessageBox.Show("Refresh successfully");
//                }
//                catch (Exception p)
//                {
//                    Invoke((MethodInvoker)delegate {
//                        if (Application.OpenForms.OfType<Pwait>().Count() == 1)
//                            Application.OpenForms.OfType<Pwait>().First().Close();

//                    });
//                    //Sheload.Visible = false;
//                    MessageBox.Show(p.Message);
//                }
//            }).Start();
//        }
//        string stid ="";    
//        private void Adstgrid_Click(object sender, EventArgs e)
//        {
//            try
//            {


//                //invencat = Adstgrid.CurrentRow.Cells[0].Value.ToString();

//                //  MessageBox.Show("you have selected inventory item name" + Adstpname.Text + " ");
//                //Lnodays.Focus();
//                //return;

//                stid = Adstgrid.CurrentRow.Cells[0].Value.ToString();
//                Adstpcode.Text = Adstgrid.CurrentRow.Cells[1].Value.ToString();
//                Adstpname.Text = Adstgrid.CurrentRow.Cells[2].Value.ToString();
//                Adstpquan.Text = Adstgrid.CurrentRow.Cells[3].Value.ToString();
//                Adstuprice.Text = Adstgrid.CurrentRow.Cells[4].Value.ToString();
//                ////MessageBox.Show(reference);
//               // Txtupinvenname.Focus();
//               // Txtupinvenname.SelectAll();
//            }
//            catch (Exception P)
//            {
//                MessageBox.Show("Please refresh items first ", "" + P.Message, MessageBoxButtons.OK, MessageBoxIcon.Warning);
//            }
//        }

//        private void Adstsave_Click(object sender, EventArgs e)
//        {
//            Edate.ResetText();
//            if (Adstnquan.Text == "")
//            {
//                MessageBox.Show("PLEASE ADD AT LEAST 1 QUANTITY", "NUMBER EXCEPTION ", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
//                return;
//            }
//            if (Adstpquan.Text == "")
//            {
//                MessageBox.Show("PLEASE SELECT AN ITEM FIRST", "NO INVENTORY PRODUCT SELECTED ", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
//                return;
//            }
//            if (Adstrecieve.Text == "")
//            {
//                MessageBox.Show("PLEASE ENTER RECIEVED FROM ", "EMPTY FIELD REQUIRED ", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
//                return;
//            }

//            double uprice = double.Parse(Adstnquan.Text);
//            if (uprice < 1)
//            {
//                MessageBox.Show("PLEASE ADD AT LEAST 1 QUANTITY", "NUMBER EXCEPTION ", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
//                return;
//            }
//            try
//            {
//                double prev = double.Parse(Adstpquan.Text);
//                double stock = double.Parse(Adstnquan.Text);
//                double CALS = double.Parse(Adstuprice.Text);
//                double Cal = 0;
//                double Cala = 0;
//                double tocal = 0;

//                Cal = prev + stock;
//                Cala = stock * CALS;
//                tocal = Cal * CALS;
//                string cls = tocal.ToString();
//                Adsttotal.Text = Cala.ToString();
//                Adsttotal.Text = string.Format("{0:n}", double.Parse(Adsttotal.Text));
//                cls = string.Format("{0:n}", double.Parse(cls));
//               // MessageBox.Show(cls);
//               // return;

//                // MessageBox.Show(Cal.ToString());

//            }
//            catch (Exception P)
//            {
//                MessageBox.Show(P.Message);
//            }

//            //  SDF
//            // return;
//            new Thread(() =>
//            {
//                Invoke((MethodInvoker)delegate
//                {
//                    if (Application.OpenForms.OfType<Pwait>().Count() == 1)
//                        Application.OpenForms.OfType<Pwait>().First().Close();
//                    Pwait Up = new Pwait();
//                    Up.Waitmesage.Text = "Updating...\r\nPlease Wait...";
//                    Up.Show();

//                });
//                //`inventory` WHERE `PRODUCT NAME``INITIAL QUANTITY``ID`
//                try
//                {

//                    //double prev = double.Parse(Adstpquan.Text);
//                    //double stock = double.Parse(Adstnquan.Text);
//                    //double Cal = 0;
//                    //Cal = prev + stock;


//                    double prev = double.Parse(Adstpquan.Text);
//                    double stock = double.Parse(Adstnquan.Text);
//                    double CALS = double.Parse(Adstuprice.Text);
//                    double Cal = 0;
//                    double Cala = 0;
//                    double tocal = 0;

//                    Cal = prev + stock;
//                    Cala = stock * CALS;
//                    tocal = Cal * CALS;
//                    string cls = tocal.ToString();
//                    Invoke((MethodInvoker)delegate
//                    {


//                        //Messagebx kk = new Messagebx();
//                        //kk.ShowDialog();

//                    Adsttotal.Text = Cala.ToString();
//                    Adsttotal.Text = string.Format("{0:n}", double.Parse(Adsttotal.Text));
//                    });
//                    cls = string.Format("{0:n}", double.Parse(cls));
//                   // MessageBox.Show(cls);

//                    //return;

//                    // MessageBox.Show(Cal.ToString());


//                    MySqlConnection copa = new MySqlConnection(Connect.ConnectionString());
//                    copa.Open();
//                    MySqlCommand cmd1;
//                    cmd1 = copa.CreateCommand();
//                    cmd1.CommandText = "UPDATE inventory SET `INITIAL QUANTITY`=@SS,`TOTAL`=@SP WHERE  `ID`  = '" + stid + "'";
//                    cmd1.Parameters.AddWithValue("@SS", Cal);
//                    cmd1.Parameters.AddWithValue("@SP", cls);

//                    int klen = cmd1.ExecuteNonQuery();
//                    if (klen > 0)
//                    {



//                        cmd1.CommandText = "INSERT INTO  `invrecievd`(`PRODUCT CODE`, `PRODUCT NAME`," +
//                        " `QUANTITY`, `UNIT PRICE`, `TOTAL PRICE`, `RECIEVED FROM`,`EMPLOYEE NAME`, `DATE`) VALUES " +
//                         "(@i1,@i2,@i3,@i4,@i5,@i6,@EMS,@i7)";

//                        cmd1.Parameters.AddWithValue("@i1", Adstpcode.Text);
//                        cmd1.Parameters.AddWithValue("@i2", Adstpname.Text);
//                        cmd1.Parameters.AddWithValue("@i3", Adstnquan.Text);
//                        cmd1.Parameters.AddWithValue("@i4", Adstuprice.Text);
//                        cmd1.Parameters.AddWithValue("@i5", Adsttotal.Text);
//                        cmd1.Parameters.AddWithValue("@i6", Adstrecieve.Text);
//                        cmd1.Parameters.AddWithValue("@EMS", Emname.Text);
//                        cmd1.Parameters.AddWithValue("@i7", Edate.Value.ToString("yyyy-M-d"));


//                        int cks = cmd1.ExecuteNonQuery();


//                        if (cks > 0)
//                        {
//                        string TITLE = Inventorytitle.Text;
//                        // Edate.ResetText();
//                        string desc = "UDPATED AN EXISTNG INVENTORY NAMED ' '" + Adstpname.Text + "'' WITH QUANTITY OF \r\n '" + Adstnquan.Text + "'AND RECIEVED FROM \r\n '" + Adstrecieve.Text + "' ";
//                        // MessageBox.Show("dones");
//                        cmd1.CommandText = "INSERT INTO `tracktrace`(`TITTLE`, `DESCRIPTION`, `EMPLOYEE NAME`, `DATE`, `TIME`) VALUES" +
//                            "(@ax,@ax1, @cx,@dd,@axs)";

//                        cmd1.Parameters.AddWithValue("@ax", TITLE);
//                        cmd1.Parameters.AddWithValue("@ax1", desc);
//                        cmd1.Parameters.AddWithValue("@cx", Emname.Text);
//                        cmd1.Parameters.AddWithValue("@dd", Edate.Value.ToString("yyyy-M-d"));
//                        cmd1.Parameters.AddWithValue("@axs", Edate.Value.ToString("hh:mm:ss"));
//                         cmd1.ExecuteNonQuery();





//                            cmd1.CommandText = "SELECT  `ID`,`PRODUCT CODE`, `PRODUCT NAME`,`INITIAL QUANTITY`,`UNIT PRICE`,TOTAL FROM inventory ";
//                            ////    // cmds.CommandText = "SELECT * FROM employee WHERE CONCAT(Employee_ID, FULL_NAME) LIKE '%" + valuess + "%'";


//                            MySqlDataAdapter Adptot = new MySqlDataAdapter(cmd1);
//                            DataTable tbq = new DataTable();
//                            Adptot.Fill(tbq);
//                            //var locks = "INVENTORY / UPDATE INVENTORY STOCK";
//                            //cmd1.CommandText = "SELECT `ID`, `TITTLE`, `DESCRIPTION`, `EMPLOYEE NAME`, `DATE`, `TIME` FROM `tracktrace` WHERE `TITTLE` = '" + TITLE + "'";
//                            //MySqlDataAdapter Adptot = new MySqlDataAdapter(cmd1);
//                            //DataTable tbq = new DataTable();
//                            //Adptot.Fill(tbq);





//                            //Invoke((MethodInvoker)delegate
//                            //{



//                            //    Reasdtgrid.DataSource = tbq;





//                            //});


//                            //cmd1.CommandText = "SELECT  `ID`, `PRODUCT NAME`,`INITIAL QUANTITY` FROM `inventory`";
//                            //MySqlDataAdapter Adptot1 = new MySqlDataAdapter(cmd1);
//                            //DataTable tbq1 = new DataTable();
//                            //Adptot1.Fill(tbq1);





//                            Invoke((MethodInvoker)delegate
//                            {
//                                if (Application.OpenForms.OfType<Pwait>().Count() == 1)
//                                    Application.OpenForms.OfType<Pwait>().First().Close();

//                                Messagebx kk = new Messagebx();
//                                kk.ShowDialog();
//                                Adstgrid.DataSource = tbq;

//                                Adstpname.Clear();
//                                Adstpquan.Clear();
//                                Adstnquan.Clear();
//                                Adstpcode.Clear();
//                                Adstrecieve.Clear();
//                                Adsttotal.Clear();
//                                Adstuprice.Clear();

//                            });



//                            //SELECT `ID`, `TITTLE`, `DESCRIPTION`, `EMPLOYEE NAME`, `DATE`, `TIME` FROM `tracktrace` WHERE `TITTLE` = "INVENTORY / UPDATE INVENTORY STOCK"
//                        }
//                        else
//                        {
//                            Invoke((MethodInvoker)delegate
//                            {
//                                if (Application.OpenForms.OfType<Pwait>().Count() == 1)
//                                    Application.OpenForms.OfType<Pwait>().First().Close();

//                                //Messagebx kk = new Messagebx();
//                                //kk.ShowDialog();

//                            });
//                            MessageBox.Show("error adding track trace");
//                            //return;
//                        }
//                    }

//                    //String dates = DateTime.Now.ToString("hhmmss");

//                }
//                catch(Exception p)
//                {
//                    Invoke((MethodInvoker)delegate
//                    {
//                        if (Application.OpenForms.OfType<Pwait>().Count() == 1)
//                            Application.OpenForms.OfType<Pwait>().First().Close();

//                        //Messagebx kk = new Messagebx();
//                        //kk.ShowDialog();

//                    });
//                    MessageBox.Show(p.Message);
//                }
//            }).Start();
//        }

//        private void linkLabel2_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
//        {
//            Inventorytitle.Text = " RECIEVE ITEM";
//            bunifuPages7.SelectedTab = tabPage57;
//           // Invengen();
//        }

//        private void linkLabel3_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
//        {
//            Inventorytitle.Text = "UPDATE  INVENTORY";
//            bunifuPages7.SelectedTab = tabPage28;
//           // Invengen();
//        }

//        private void Reupdsta_Click(object sender, EventArgs e)
//        {
//            //        this.Reasdtgrid.DefaultCellStyle.WrapMode =
//            //DataGridViewTriState.True;
//            string TITLE = Inventorytitle.Text;
//            if (Application.OpenForms.OfType<Pwait>().Count() == 1)
//                Application.OpenForms.OfType<Pwait>().First().Close();
//            Pwait mk = new Pwait();
//            mk.Waitmesage.Text = "Refreshing\r\nPlease Wait...";
//            mk.Show();
//            new Thread(() =>
//            {

//                try
//                {
//                    MySqlConnection copa = new MySqlConnection(Connect.ConnectionString());
//                    copa.Open();
//                    MySqlCommand cmd1;
//                    cmd1 = copa.CreateCommand();
//                    cmd1.CommandText = "SELECT *FROM `invrecievd`";
//                    MySqlDataAdapter Adptot = new MySqlDataAdapter(cmd1);
//                    DataTable tbq = new DataTable();
//                    Adptot.Fill(tbq);





//                    Invoke((MethodInvoker)delegate
//                    {

//                        if (Application.OpenForms.OfType<Pwait>().Count() == 1)
//                            Application.OpenForms.OfType<Pwait>().First().Close();

//                        Reasdtgrid.DataSource = tbq;





//                    });

//                }
//                catch (Exception p)
//                {
//                    Invoke((MethodInvoker)delegate
//                    {

//                        if (Application.OpenForms.OfType<Pwait>().Count() == 1)
//                            Application.OpenForms.OfType<Pwait>().First().Close();

//                    });
//                    MessageBox.Show(p.Message);
//                }

//            }).Start();
//        }

//        private void Recendate_ValueChanged(object sender, EventArgs e)
//        {
//            try
//            {
//                if (Reasdtgrid.DataSource == null)
//                {
//                    MessageBox.Show("Please Refresh Items");
//                    //Btnuplcud.Visible = true;
//                    return;
//                }
//            //`ID TYPE`, `ID NUMBER`  `EVENT NAME`, `COMPANY NAME`, `INVOICE NUMBER`, `PAYMENT TYPE`, `TOTAL AMOUNT`, `AMOUNT PAID`, `BALANCE`, `DATE CREATED`
//            //`CATEGORY`, `PV NUMBER`, `CHEQUE OR RECIEPT`, `PURPOSE`, `AMOUNT`, `COMPANY NAME`, `ADDRESS`, `NUMBER`, `RECIEVED BY`, `ISSUED BY`, `ISSUE DATE
//            (Reasdtgrid.DataSource as DataTable).DefaultView.RowFilter = String.Format(" DATE= '" + Recendate.Text + "'  ");
//                //    (Gridcus.DataSource as DataTable).DefaultView.RowFilter =
//            }
//            catch (Exception p)
//            {
//                MessageBox.Show(p.Message);
//            }
//        }

//        private void timer1_Tick(object sender, EventArgs e)
//        {
//            RenderChart1();
//        }

//        private void Upinvensearch_TextChanged(object sender, EventArgs e)
//        {
//            try
//            {
//                if (Gridinvent.DataSource == null)
//                {
//                    MessageBox.Show("Please Load Items");
//                    //Btnuplcud.Visible = true;
//                    return;
//                }
//               //`ID TYPE`, `ID NUMBER`
//               (Gridinvent.DataSource as DataTable).DefaultView.RowFilter = String.Format(" `EMPLOYEE NAME` LIKE '%" + Upinvensearch.Text + "%' or `PRODUCT NAME` LIKE '%" + Upinvensearch.Text + "%' or `PRODUCT CODE` LIKE '%" + Upinvensearch.Text + "%' or `CATEGORY` LIKE '%" + Upinvensearch.Text + "%' or `LOCATION` LIKE '%" + Upinvensearch.Text + "%' or  `SHILVE/BIN` LIKE '%" + Upinvensearch.Text + "%' or `RECIEVED FROM` LIKE '%" + Upinvensearch.Text + "%' ");
//                //    (Gridcus.DataSource as DataTable).DefaultView.RowFilter =
//            }
//            catch (Exception p)
//            {
//                MessageBox.Show(p.Message);
//            }
//        }

//        private void Btnivcatadd_Click(object sender, EventArgs e)
//        {
//            Edate.ResetText();
//            if (Txtivcatcname.Text == "")
//            {
//                MessageBox.Show("Please enter category for inventory");
//                Txtivcatcname.Focus();
//                return;
//            }

//            //Uroomview.Visible = true;
//            if (Application.OpenForms.OfType<Pwait>().Count() == 1)
//                Application.OpenForms.OfType<Pwait>().First().Close();
//            Pwait mk = new Pwait();
//            mk.Waitmesage.Text = "Saving\r\nPlease Wait...";
//            mk.Show();
//            new Thread(() =>
//            {
//                ///Thr

//                try
//                {

//                    MySqlConnection copa = new MySqlConnection(Connect.ConnectionString());
//                    copa.Open();
//                    MySqlCommand cmd1;
//                    cmd1 = copa.CreateCommand();
//                    cmd1.CommandText = "INSERT INTO `inventorycat`(CATEGORY) VALUES" +
//                        "(@ax)";

//                    cmd1.Parameters.AddWithValue("@ax", Txtivcatcname.Text);

//                    int kks = cmd1.ExecuteNonQuery();
//                    if (kks > 0)
//                    {
//                        //Edate.ResetText();
//                        string TITLE = Dashinfo.Text + " / " + "  ADD INVENTORY CATEGORY";
//                        string desc = "ADDED NEW INVENTORY CATEGORY NAMED : \r\n '" + Txtivcatcname.Text + "' ";
//                        // MessageBox.Show("dones");
//                        //MySqlConnection copa = new MySqlConnection(Connect.ConnectionString());
//                        //copa.Open();
//                        //MySqlCommand cmd1;
//                        //cmd1 = copa.CreateCommand();
//                        cmd1.CommandText = "INSERT INTO `tracktrace`(`TITTLE`, `DESCRIPTION`, `EMPLOYEE NAME`, `DATE`, `TIME`) VALUES" +
//                            "(@axL,@ax1, @cxA,@ddA,@axsA)";

//                        cmd1.Parameters.AddWithValue("@axL", TITLE);
//                        cmd1.Parameters.AddWithValue("@ax1", desc);
//                        cmd1.Parameters.AddWithValue("@cxA", Emname.Text);
//                        cmd1.Parameters.AddWithValue("@ddA", Edate.Value.ToString("yyyy-M-d"));
//                        cmd1.Parameters.AddWithValue("@axsA", Edate.Value.ToString("hh:mm:ss"));
//                        int cks = cmd1.ExecuteNonQuery();
//                        if (cks > 0)
//                        {


//                            Invoke((MethodInvoker)delegate
//                            {
//                                if (Application.OpenForms.OfType<Pwait>().Count() == 1)
//                                    Application.OpenForms.OfType<Pwait>().First().Close();

//                                Txtivcatcname.Clear();
//                            });
//                            Messagebx MS = new Messagebx();
//                            MS.ShowDialog();
//                        }
//                    }


//                }
//                catch (Exception p)
//                {
//                    Invoke((MethodInvoker)delegate
//                    {
//                        if (Application.OpenForms.OfType<Pwait>().Count() == 1)
//                            Application.OpenForms.OfType<Pwait>().First().Close();

//                    });
//                    MessageBox.Show(p.Message);
//                }

//            }).Start();
//        }

//        private void Btnivlocadd_Click(object sender, EventArgs e)
//        {
//            Edate.ResetText();
//            if (Txtivloiname.Text == "")
//            {
//                MessageBox.Show("Please enter location for inventory");
//                Txtivloiname.Focus();
//                return;
//            }

//            //Uroomview.Visible = true;
//            if (Application.OpenForms.OfType<Pwait>().Count() == 1)
//                Application.OpenForms.OfType<Pwait>().First().Close();
//            Pwait mk = new Pwait();
//            mk.Waitmesage.Text = "Saving\r\nPlease Wait...";
//            mk.Show();
//            new Thread(() =>
//            {
//                ///Thr

//                try
//                {

//                    MySqlConnection copa = new MySqlConnection(Connect.ConnectionString());
//                    copa.Open();
//                    MySqlCommand cmd1;
//                    cmd1 = copa.CreateCommand();
//                    cmd1.CommandText = "INSERT INTO `inventoryloc`(LOCATION) VALUES" +
//                        "(@ax)";

//                    cmd1.Parameters.AddWithValue("@ax", Txtivloiname.Text);

//                    int kks = cmd1.ExecuteNonQuery();

//                    if (kks > 0)
//                    {
//                        // Edate.ResetText();
//                        string TITLE = Dashinfo.Text + " / " + "  ADD INVENTORY LOCATION";
//                        string desc = "ADDED NEW INVENTORY LOCATION NAMED \r\n '" + Txtivloiname.Text + "' ";
//                        // MessageBox.Show("dones");
//                        //MySqlConnection copa = new MySqlConnection(Connect.ConnectionString());
//                        //copa.Open();
//                        //MySqlCommand cmd1;
//                        //cmd1 = copa.CreateCommand();
//                        cmd1.CommandText = "INSERT INTO `tracktrace`(`TITTLE`, `DESCRIPTION`, `EMPLOYEE NAME`, `DATE`, `TIME`) VALUES" +
//                            "(@axA,@ax1, @cxA,@ddA,@axsA)";

//                        cmd1.Parameters.AddWithValue("@axA", TITLE);
//                        cmd1.Parameters.AddWithValue("@ax1", desc);
//                        cmd1.Parameters.AddWithValue("@cxA", Emname.Text);
//                        cmd1.Parameters.AddWithValue("@ddA", Edate.Value.ToString("yyyy-M-d"));
//                        cmd1.Parameters.AddWithValue("@axsA", Edate.Value.ToString("hh:mm:ss"));
//                        int cks = cmd1.ExecuteNonQuery();

//                        if (kks > 0)
//                        {

//                            Invoke((MethodInvoker)delegate
//                            {
//                                if (Application.OpenForms.OfType<Pwait>().Count() == 1)
//                                    Application.OpenForms.OfType<Pwait>().First().Close();

//                                Txtivloiname.Clear();
//                            });
//                            Messagebx MS = new Messagebx();
//                            MS.ShowDialog();


//                        }

//                    }
//                }
//                catch (Exception p)
//                {
//                    Invoke((MethodInvoker)delegate
//                    {
//                        if (Application.OpenForms.OfType<Pwait>().Count() == 1)
//                            Application.OpenForms.OfType<Pwait>().First().Close();

//                    });
//                    MessageBox.Show(p.Message);
//                }

//            }).Start();
//        }

//        private void Btnivlorf_Click(object sender, EventArgs e)
//        {
//            if (Application.OpenForms.OfType<Pwait>().Count() == 1)
//                Application.OpenForms.OfType<Pwait>().First().Close();
//            Pwait mk = new Pwait();
//            mk.Waitmesage.Text = "Refreshing\r\nPlease Wait...";
//            mk.Show();
//            new Thread(() =>
//            {


//                try
//                {

//                    //Dashupgrid.Visible = true;
//                    MySqlConnection copa = new MySqlConnection(Connect.ConnectionString());
//                    copa.Open();
//                    MySqlCommand cmd1;
//                    cmd1 = copa.CreateCommand();
//                    cmd1.CommandText = "SELECT  LOCATION FROM inventoryloc ";
//                    ////    // cmds.CommandText = "SELECT * FROM employee WHERE CONCAT(Employee_ID, FULL_NAME) LIKE '%" + valuess + "%'";


//                    MySqlDataAdapter Adptot = new MySqlDataAdapter(cmd1);
//                    DataTable tbq = new DataTable();
//                    Adptot.Fill(tbq);
//                    Invoke((MethodInvoker)delegate
//                    {
//                        if (Application.OpenForms.OfType<Pwait>().Count() == 1)
//                            Application.OpenForms.OfType<Pwait>().First().Close();

//                        ivlogrid.DataSource = tbq;
//                    });
//                }
//                catch (Exception p)
//                {
//                    Invoke((MethodInvoker)delegate
//                    {
//                        if (Application.OpenForms.OfType<Pwait>().Count() == 1)
//                            Application.OpenForms.OfType<Pwait>().First().Close();

//                    });

//                    MessageBox.Show(p.Message);
//                }

//            }).Start();
//        }

//        private void Btnivcatrf_Click(object sender, EventArgs e)
//        {

//            if (Application.OpenForms.OfType<Pwait>().Count() == 1)
//                Application.OpenForms.OfType<Pwait>().First().Close();
//            Pwait mk = new Pwait();
//            mk.Waitmesage.Text = "Refreshing\r\nPlease Wait...";
//            mk.Show();
//            new Thread(() =>
//            {


//                try
//                {

//                    //Dashupgrid.Visible = true;
//                    MySqlConnection copa = new MySqlConnection(Connect.ConnectionString());
//                    copa.Open();
//                    MySqlCommand cmd1;
//                    cmd1 = copa.CreateCommand();
//                    cmd1.CommandText = "SELECT  CATEGORY FROM inventorycat ";
//                    ////    // cmds.CommandText = "SELECT * FROM employee WHERE CONCAT(Employee_ID, FULL_NAME) LIKE '%" + valuess + "%'";


//                    MySqlDataAdapter Adptot = new MySqlDataAdapter(cmd1);
//                    DataTable tbq = new DataTable();
//                    Adptot.Fill(tbq);
//                    Invoke((MethodInvoker)delegate
//                    {
//                        if (Application.OpenForms.OfType<Pwait>().Count() == 1)
//                            Application.OpenForms.OfType<Pwait>().First().Close();

//                        ivcatgrid.DataSource = tbq;
//                    });
//                }
//                catch (Exception p)
//                {

//                    Invoke((MethodInvoker)delegate
//                    {
//                        if (Application.OpenForms.OfType<Pwait>().Count() == 1)
//                            Application.OpenForms.OfType<Pwait>().First().Close();

//                    });
//                    MessageBox.Show(p.Message);
//                }
//            }).Start();
//        }

//        private void Btnivlobinadd_Click(object sender, EventArgs e)
//        {
//            Edate.ResetText();
//            if (Txtivlobinname.Text == "")
//            {
//                MessageBox.Show("Please enter selve/bin name for inventory");
//                Txtivlobinname.Focus();
//                return;
//            }

//            if (Application.OpenForms.OfType<Pwait>().Count() == 1)
//                Application.OpenForms.OfType<Pwait>().First().Close();
//            Pwait mk = new Pwait();
//            mk.Waitmesage.Text = "Saving\r\nPlease Wait...";
//            mk.Show();
//            new Thread(() =>
//            {

//                try
//                {

//                    MySqlConnection copa = new MySqlConnection(Connect.ConnectionString());
//                    copa.Open();
//                    MySqlCommand cmd1;
//                    cmd1 = copa.CreateCommand();
//                    cmd1.CommandText = "INSERT INTO `inventorybin`(`SHELVE/BIN`) VALUES" +
//                        "(@ax)";

//                    cmd1.Parameters.AddWithValue("@ax", Txtivlobinname.Text);

//                    int kks = cmd1.ExecuteNonQuery();
//                    if (kks > 0)
//                    {
//                        // Edate.ResetText();
//                        string TITLE = Dashinfo.Text + " / " + "  ADD INTENTORY SHELVE/BIN";
//                        string desc = "ADDED INVENTORY SHELVE/BIN NAMED \r\n '" + Txtivlobinname.Text + "' ";
//                        // MessageBox.Show("dones");
//                        //MySqlConnection copa = new MySqlConnection(Connect.ConnectionString());
//                        //copa.Open();
//                        //MySqlCommand cmd1;
//                        //cmd1 = copa.CreateCommand();
//                        cmd1.CommandText = "INSERT INTO `tracktrace`(`TITTLE`, `DESCRIPTION`, `EMPLOYEE NAME`, `DATE`, `TIME`) VALUES" +
//                            "(@axA,@ax1, @cxA,@ddA,@axsA)";

//                        cmd1.Parameters.AddWithValue("@axA", TITLE);
//                        cmd1.Parameters.AddWithValue("@ax1", desc);
//                        cmd1.Parameters.AddWithValue("@cxA", Emname.Text);
//                        cmd1.Parameters.AddWithValue("@ddA", Edate.Value.ToString("yyyy-M-d"));
//                        cmd1.Parameters.AddWithValue("@axsA", Edate.Value.ToString("hh:mm:ss"));
//                        int cks = cmd1.ExecuteNonQuery();

//                        if (cks > 0)
//                        {

//                            Invoke((MethodInvoker)delegate
//                            {
//                                if (Application.OpenForms.OfType<Pwait>().Count() == 1)
//                                    Application.OpenForms.OfType<Pwait>().First().Close();

//                                Messagebx MS = new Messagebx();
//                                MS.ShowDialog();
//                                Txtivlobinname.Clear();
//                            });


//                        }
//                    }


//                }
//                catch (Exception p)
//                {
//                    Invoke((MethodInvoker)delegate
//                    {
//                        if (Application.OpenForms.OfType<Pwait>().Count() == 1)
//                            Application.OpenForms.OfType<Pwait>().First().Close();

//                    });
//                    MessageBox.Show(p.Message);
//                }
//            }).Start();
//        }

//        private void Txtivlobinname_TextChanged(object sender, EventArgs e)
//        {

//        }

//        private void Btnivlobinrf_Click(object sender, EventArgs e)
//        {

//            if (Application.OpenForms.OfType<Pwait>().Count() == 1)
//                Application.OpenForms.OfType<Pwait>().First().Close();
//            Pwait mk = new Pwait();
//            mk.Waitmesage.Text = "Refreshing\r\nPlease Wait...";
//            mk.Show();
//            new Thread(() =>
//            {

//                try
//                {

//                    // Dashupgrid.Visible = true;
//                    MySqlConnection copa = new MySqlConnection(Connect.ConnectionString());
//                    copa.Open();
//                    MySqlCommand cmd1;
//                    cmd1 = copa.CreateCommand();
//                    cmd1.CommandText = "SELECT  `SHELVE/BIN` FROM inventorybin ";
//                    ////    // cmds.CommandText = "SELECT * FROM employee WHERE CONCAT(Employee_ID, FULL_NAME) LIKE '%" + valuess + "%'";


//                    MySqlDataAdapter Adptot = new MySqlDataAdapter(cmd1);
//                    DataTable tbq = new DataTable();
//                    Adptot.Fill(tbq);
//                    Invoke((MethodInvoker)delegate
//                    {
//                        if (Application.OpenForms.OfType<Pwait>().Count() == 1)
//                            Application.OpenForms.OfType<Pwait>().First().Close();

//                        ivlobingrid.DataSource = tbq;
//                    });
//                }
//                catch (Exception p)
//                {
//                    MessageBox.Show(p.Message);
//                }
//            }).Start();
//        }

//        private void Txtivlobinsearch_TextChanged(object sender, EventArgs e)
//        {
//            try
//            {
//                if (ivlobingrid.DataSource == null)
//                {
//                    MessageBox.Show("Please Load Items");
//                    //Btnuplcud.Visible = true;
//                    return;
//                }
//              //`ID TYPE`, `ID NUMBER`
//              (ivlobingrid.DataSource as DataTable).DefaultView.RowFilter = String.Format(" `SHELVE/BIN` LIKE '%" + Txtivlobinsearch.Text + "%' ");
//                //    (Gridcus.DataSource as DataTable).DefaultView.RowFilter =
//            }
//            catch (Exception p)
//            {
//                MessageBox.Show(p.Message);
//            }
//        }

//        private void Txtivlosearch_TextChanged(object sender, EventArgs e)
//        {
//            try
//            {
//                if (ivlogrid.DataSource == null)
//                {
//                    MessageBox.Show("Please Load Items");
//                    //Btnuplcud.Visible = true;
//                    return;
//                }
//              //`ID TYPE`, `ID NUMBER`
//              (ivlogrid.DataSource as DataTable).DefaultView.RowFilter = String.Format(" `LOCATION` LIKE '%" + Txtivlosearch.Text + "%'  ");
//                //    (Gridcus.DataSource as DataTable).DefaultView.RowFilter =
//            }
//            catch (Exception p)
//            {
//                MessageBox.Show(p.Message);
//            }
//        }

//        private void Txtivcatsearch_TextChanged(object sender, EventArgs e)
//        {
//            try
//            {
//                if (ivcatgrid.DataSource == null)
//                {
//                    MessageBox.Show("Please Load Items");
//                    //Btnuplcud.Visible = true;
//                    return;
//                }
//             //`ID TYPE`, `ID NUMBER`
//             (ivcatgrid.DataSource as DataTable).DefaultView.RowFilter = String.Format(" `CATEGORY` LIKE '%" + Txtivcatsearch.Text + "%' ");
//                //    (Gridcus.DataSource as DataTable).DefaultView.RowFilter =
//            }
//            catch (Exception p)
//            {
//                MessageBox.Show(p.Message);
//            }
//        }

//        private void Btnupinvencrf_Click(object sender, EventArgs e)
//        {
//            if (Application.OpenForms.OfType<Pwait>().Count() == 1)
//                Application.OpenForms.OfType<Pwait>().First().Close();
//            Pwait mk = new Pwait();
//            mk.Waitmesage.Text = "Refreshing\r\nPlease Wait...";
//            mk.Show();
//            new Thread(() =>
//            {


//                try
//                {

//                    //Dashupgrid.Visible = true;
//                    MySqlConnection copa = new MySqlConnection(Connect.ConnectionString());
//                    copa.Open();
//                    MySqlCommand cmd1;
//                    cmd1 = copa.CreateCommand();
//                    cmd1.CommandText = "SELECT  CATEGORY FROM inventorycat ";
//                    ////    // cmds.CommandText = "SELECT * FROM employee WHERE CONCAT(Employee_ID, FULL_NAME) LIKE '%" + valuess + "%'";


//                    MySqlDataAdapter Adptot = new MySqlDataAdapter(cmd1);
//                    DataTable tbq = new DataTable();
//                    Adptot.Fill(tbq);

//                    Invoke((MethodInvoker)delegate
//                    {
//                        if (Application.OpenForms.OfType<Pwait>().Count() == 1)
//                            Application.OpenForms.OfType<Pwait>().First().Close();

//                        Upinvengrid.DataSource = tbq;
//                    });
//                }
//                catch (Exception p)
//                {
//                    Invoke((MethodInvoker)delegate
//                    {
//                        if (Application.OpenForms.OfType<Pwait>().Count() == 1)
//                            Application.OpenForms.OfType<Pwait>().First().Close();

//                    });
//                    MessageBox.Show(p.Message);
//                }
//            }).Start();
//        }

//        private void Txtupinvensch_TextChanged(object sender, EventArgs e)
//        {
//            try
//            {
//                if (Upinvengrid.DataSource == null)
//                {
//                    MessageBox.Show("Please Load Items");
//                    //Btnuplcud.Visible = true;
//                    return;
//                }
//              //`ID TYPE`, `ID NUMBER`
//              (Upinvengrid.DataSource as DataTable).DefaultView.RowFilter = String.Format(" CATEGORY LIKE '%" + Txtupinvensch.Text + "%' ");
//                //    (Gridcus.DataSource as DataTable).DefaultView.RowFilter =
//            }
//            catch (Exception p)
//            {
//                MessageBox.Show(p.Message);
//            }
//        }

//        private void Upinvengrid_CellContentClick(object sender, DataGridViewCellEventArgs e)
//        {

//        }

//        private void Upinvengrid_Click(object sender, EventArgs e)
//        {
//try
//{


//    invencat = Upinvengrid.CurrentRow.Cells[0].Value.ToString();

//    MessageBox.Show("you have selected " + invencat + " ");
//    //Lnodays.Focus();
//    //return;

//    Txtupinvenname.Text = Upinvengrid.CurrentRow.Cells[0].Value.ToString();
//    recname = Upinvengrid.CurrentRow.Cells[0].Value.ToString();
//    ////MessageBox.Show(reference);
//    Txtupinvenname.Focus();
//    Txtupinvenname.SelectAll();
//}
//catch (Exception P)
//{
//    MessageBox.Show(P.Message);
//}
//        }

//        private void Btnupinvensave_Click(object sender, EventArgs e)
//        {
//Edate.ResetText();
//if (Txtupinvenname.Text == "")
//{
//    MessageBox.Show("please search data to update");
//    Txtupinvenname.Focus();
//    return;
//}
//if (invencat == "")
//{
//    MessageBox.Show("please search data to update");
//    //Txtupinvenname.Focus();
//    return;
//}

//if (Application.OpenForms.OfType<Pwait>().Count() == 1)
//    Application.OpenForms.OfType<Pwait>().First().Close();
//Pwait mk = new Pwait();
//mk.Waitmesage.Text = "Updating\r\nPlease Wait...";
//mk.Show();
//new Thread(() =>
//{



//    try
//    {
//        MySqlConnection conQQs = new MySqlConnection(Connect.ConnectionString());
//        conQQs.Open();
//        MySqlCommand cmd2;
//        cmd2 = conQQs.CreateCommand();
//        cmd2.CommandText = "UPDATE inventorycat SET `CATEGORY`=@SSL WHERE  `CATEGORY`  = '" + invencat + "'";




//                    // cmd1.Parameters.AddWithValue("@bb", NEWQUANT);
//                    cmd2.Parameters.AddWithValue("@SSL", Txtupinvenname.Text);




//        int kks = cmd2.ExecuteNonQuery();

//        if (kks > 0)
//        {
//                        // Edate.ResetText();
//                        string TITLE = Dashinfo.Text + " / " + "  UPDATE INVENTORY CATEGORY";
//            string desc = "CHANGED INVENTORY CATEGORY '" + recname + "' \r\n  TO '" + Txtupinvenname.Text + "' ";
//                        // MessageBox.Show("dones");
//                        //MySqlConnection copa = new MySqlConnection(Connect.ConnectionString());
//                        //copa.Open();
//                        //MySqlCommand cmd1;
//                        //cmd1 = copa.CreateCommand();
//                        cmd2.CommandText = "INSERT INTO `tracktrace`(`TITTLE`, `DESCRIPTION`, `EMPLOYEE NAME`, `DATE`, `TIME`) VALUES" +
//                "(@axD,@ax1, @cxA,@ddA,@axsA)";

//            cmd2.Parameters.AddWithValue("@axD", TITLE);
//            cmd2.Parameters.AddWithValue("@ax1", desc);
//            cmd2.Parameters.AddWithValue("@cxA", Emname.Text);
//            cmd2.Parameters.AddWithValue("@ddA", Edate.Value.ToString("yyyy-M-d"));
//            cmd2.Parameters.AddWithValue("@axsA", Edate.Value.ToString("hh:mm:ss"));
//            int cks = cmd2.ExecuteNonQuery();

//            if (cks > 0)
//            {

//                cmd2.CommandText = "select category from inventorycat ";
//                MySqlDataAdapter Adptot = new MySqlDataAdapter(cmd2);
//                DataTable tbq = new DataTable();
//                Adptot.Fill(tbq);



//                Invoke((MethodInvoker)delegate
//                {
//                    if (Application.OpenForms.OfType<Pwait>().Count() == 1)
//                        Application.OpenForms.OfType<Pwait>().First().Close();
//                    Messagebx MS = new Messagebx();
//                    MS.ShowDialog();
//                    Upinvengrid.DataSource = tbq;
//                    Txtupinvenname.Clear();
//                    invencat = "";

//                });


//            }

//        }


//    }
//    catch (Exception p)
//    {
//        Invoke((MethodInvoker)delegate
//        {
//            if (Application.OpenForms.OfType<Pwait>().Count() == 1)
//                Application.OpenForms.OfType<Pwait>().First().Close();

//        });
//        MessageBox.Show(p.Message);
//    }
//}).Start();
//        }

//        private void Txtupivlocsch_TextChanged(object sender, EventArgs e)
//        {
//            try
//            {
//                if (upivlocgrid.DataSource == null)
//                {
//                    MessageBox.Show("Please Load Items");
//                    //Btnuplcud.Visible = true;
//                    return;
//                }
//             //`ID TYPE`, `ID NUMBER`
//             (upivlocgrid.DataSource as DataTable).DefaultView.RowFilter = String.Format(" `LOCATION` LIKE '%" + Txtupivlocsch.Text + "%' ");
//                //    (Gridcus.DataSource as DataTable).DefaultView.RowFilter =
//            }
//            catch (Exception p)
//            {
//                MessageBox.Show(p.Message);
//            }
//        }

//        private void Btnupivlocrf_Click(object sender, EventArgs e)
//        {
//if (Application.OpenForms.OfType<Pwait>().Count() == 1)
//    Application.OpenForms.OfType<Pwait>().First().Close();
//Pwait mk = new Pwait();
//mk.Waitmesage.Text = "Refreshing\r\nPlease Wait...";
//mk.Show();
//new Thread(() =>
//{


//    try
//    {

//                    //Dashupgrid.Visible = true;
//                    MySqlConnection copa = new MySqlConnection(Connect.ConnectionString());
//        copa.Open();
//        MySqlCommand cmd1;
//        cmd1 = copa.CreateCommand();
//        cmd1.CommandText = "SELECT  LOCATION FROM inventoryloc ";
//                    ////    // cmds.CommandText = "SELECT * FROM employee WHERE CONCAT(Employee_ID, FULL_NAME) LIKE '%" + valuess + "%'";


//                    MySqlDataAdapter Adptot = new MySqlDataAdapter(cmd1);
//        DataTable tbq = new DataTable();
//        Adptot.Fill(tbq);
//        Invoke((MethodInvoker)delegate
//        {
//            if (Application.OpenForms.OfType<Pwait>().Count() == 1)
//                Application.OpenForms.OfType<Pwait>().First().Close();

//            upivlocgrid.DataSource = tbq;
//        });
//    }
//    catch (Exception p)
//    {
//        Invoke((MethodInvoker)delegate
//        {
//            if (Application.OpenForms.OfType<Pwait>().Count() == 1)
//                Application.OpenForms.OfType<Pwait>().First().Close();

//        });
//        MessageBox.Show(p.Message);
//    }
//}).Start();
//        }

//        private void Txtupivlocname_Click(object sender, EventArgs e)
//        {

//        }

//        private void Btnupivlocsave_Click(object sender, EventArgs e)
//        {
//Edate.ResetText();

//if (Txtupivlocname.Text == "")
//{
//    MessageBox.Show("please search data to update");
//    Txtupinvenname.Focus();
//    return;
//}
//if (invenloc == "")
//{
//    MessageBox.Show("please search data to update");
//    //Txtupinvenname.Focus();
//    return;
//}

//if (Application.OpenForms.OfType<Pwait>().Count() == 1)
//    Application.OpenForms.OfType<Pwait>().First().Close();
//Pwait mk = new Pwait();
//mk.Waitmesage.Text = "Updating\r\nPlease Wait...";
//mk.Show();
//new Thread(() =>
//{


//    try
//    {
//        MySqlConnection conQQs = new MySqlConnection(Connect.ConnectionString());
//        conQQs.Open();
//        MySqlCommand cmd2;
//        cmd2 = conQQs.CreateCommand();
//        cmd2.CommandText = "UPDATE inventoryloc SET `location`=@SSL WHERE  `location`  = '" + invenloc + "'";




//                    // cmd1.Parameters.AddWithValue("@bb", NEWQUANT);
//                    cmd2.Parameters.AddWithValue("@SSL", Txtupivlocname.Text);




//        int kks = cmd2.ExecuteNonQuery();

//        if (kks > 0)
//        {
//                        //Edate.ResetText();
//                        string TITLE = Dashinfo.Text + " / " + "UPDATE INVENTORY LOCATION";
//            string desc = "CHANGED INVENTORY LOCATION NAME '" + recname + "'  \r\n  TO '" + Txtupivlocname.Text + "' ";
//                        // MessageBox.Show("dones");
//                        //MySqlConnection copa = new MySqlConnection(Connect.ConnectionString());
//                        //copa.Open();
//                        //MySqlCommand cmd1;
//                        //cmd1 = copa.CreateCommand();
//                        cmd2.CommandText = "INSERT INTO `tracktrace`(`TITTLE`, `DESCRIPTION`, `EMPLOYEE NAME`, `DATE`, `TIME`) VALUES" +
//                "(@ax,@ax1, @cxA,@ddA,@axsA)";

//            cmd2.Parameters.AddWithValue("@ax", TITLE);
//            cmd2.Parameters.AddWithValue("@ax1", desc);
//            cmd2.Parameters.AddWithValue("@cxA", Emname.Text);
//            cmd2.Parameters.AddWithValue("@ddA", Edate.Value.ToString("yyyy-M-d"));
//            cmd2.Parameters.AddWithValue("@axsA", Edate.Value.ToString("hh:mm:ss"));
//            int cks = cmd2.ExecuteNonQuery();
//            if (cks > 0)
//            {

//                cmd2.CommandText = "select location from inventoryloc ";
//                MySqlDataAdapter Adptot = new MySqlDataAdapter(cmd2);
//                DataTable tbq = new DataTable();
//                Adptot.Fill(tbq);


//                Invoke((MethodInvoker)delegate
//                {
//                    if (Application.OpenForms.OfType<Pwait>().Count() == 1)
//                        Application.OpenForms.OfType<Pwait>().First().Close();

//                    Messagebx MS = new Messagebx();
//                    MS.ShowDialog();
//                    upivlocgrid.DataSource = tbq;
//                    Txtupivlocname.Clear();
//                    invenloc = "";
//                });

//            }
//        }

//    }
//    catch (Exception p)
//    {
//        Invoke((MethodInvoker)delegate
//        {
//            if (Application.OpenForms.OfType<Pwait>().Count() == 1)
//                Application.OpenForms.OfType<Pwait>().First().Close();

//        });

//        MessageBox.Show(p.Message);
//    }
//}).Start();
//        }

//        private void Txtupivenbinsch_TextChanged(object sender, EventArgs e)
//        {
//try
//{
//    if (upivenbingrid.DataSource == null)
//    {
//        MessageBox.Show("Please Load Items");
//        //Btnuplcud.Visible = true;
//        return;
//    }
//  //`ID TYPE`, `ID NUMBER`
//  (upivenbingrid.DataSource as DataTable).DefaultView.RowFilter = String.Format(" `SHELVE/BIN` LIKE '%" + Txtupivenbinsch.Text + "%' ");
//    //    (Gridcus.DataSource as DataTable).DefaultView.RowFilter =
//}
//catch (Exception p)
//{
//    MessageBox.Show(p.Message);
//}
//        }

//        private void Btnupivenbinrf_Click(object sender, EventArgs e)
//{
//if (Application.OpenForms.OfType<Pwait>().Count() == 1)
//    Application.OpenForms.OfType<Pwait>().First().Close();
//Pwait mk = new Pwait();
//mk.Waitmesage.Text = "Refreshing\r\nPlease Wait...";
//mk.Show();
//new Thread(() =>
//{


//    try
//    {

//            //Dashupgrid.Visible = true;
//            MySqlConnection copa = new MySqlConnection(Connect.ConnectionString());
//        copa.Open();
//        MySqlCommand cmd1;
//        cmd1 = copa.CreateCommand();
//        cmd1.CommandText = "SELECT  `SHELVE/BIN` FROM inventorybin ";
//            ////    // cmds.CommandText = "SELECT * FROM employee WHERE CONCAT(Employee_ID, FULL_NAME) LIKE '%" + valuess + "%'";


//            MySqlDataAdapter Adptot = new MySqlDataAdapter(cmd1);
//        DataTable tbq = new DataTable();
//        Adptot.Fill(tbq);
//        Invoke((MethodInvoker)delegate
//        {
//            if (Application.OpenForms.OfType<Pwait>().Count() == 1)
//                Application.OpenForms.OfType<Pwait>().First().Close();

//            upivenbingrid.DataSource = tbq;
//        });
//    }
//    catch (Exception p)
//    {
//        Invoke((MethodInvoker)delegate
//        {
//            if (Application.OpenForms.OfType<Pwait>().Count() == 1)
//                Application.OpenForms.OfType<Pwait>().First().Close();

//        });
//        MessageBox.Show(p.Message);
//    }

//}).Start();
//        }

//        private void upivenbingrid_Click(object sender, EventArgs e)
//        {
//            try
//            {


//                invenbin = upivenbingrid.CurrentRow.Cells[0].Value.ToString();
//                recname = upivenbingrid.CurrentRow.Cells[0].Value.ToString();
//                MessageBox.Show("you have selected " + invenbin + " ");
//                //Lnodays.Focus();
//                //return;

//                Txtupivenbinname.Text = upivenbingrid.CurrentRow.Cells[0].Value.ToString();
//                ////MessageBox.Show(reference);
//                Txtupivenbinname.Focus();
//                Txtupivenbinname.SelectAll();
//            }
//            catch (Exception P)
//            {
//                MessageBox.Show(P.Message);
//            }
//        }
//        string invencat = "", invenloc = "", invenbin = "", recname = "";

//        private void upivlocgrid_Click(object sender, EventArgs e)
//        {
//            try
//            {


//                invenloc = upivlocgrid.CurrentRow.Cells[0].Value.ToString();
//                recname = upivlocgrid.CurrentRow.Cells[0].Value.ToString();
//                MessageBox.Show("you have selected " + invenloc + " ");
//                //Lnodays.Focus();
//                //return;

//                Txtupivlocname.Text = upivlocgrid.CurrentRow.Cells[0].Value.ToString();
//                ////MessageBox.Show(reference);
//                Txtupivlocname.Focus();
//                Txtupivlocname.SelectAll();
//            }
//            catch (Exception P)
//            {
//                MessageBox.Show(P.Message);
//            }
//        }

//        private void Deleteinv_Click(object sender, EventArgs e)
//        {
//            if (Upexpide == "")
//            {
//                MessageBox.Show("Please select items to edit");
//                //  Expupcat.Focus();
//                return;
//            }

//            if (Upinvenpname.Text == "")
//            {
//                MessageBox.Show("please enter product name", "Empty field required", MessageBoxButtons.OK, MessageBoxIcon.Information);
//                Upinvenpname.Focus();
//                return;
//            }

//            if (Upinvenpcode.Text == "")
//            {
//                MessageBox.Show("please enter product code", "Empty field required", MessageBoxButtons.OK, MessageBoxIcon.Information);
//                // Emstid.Focus();
//                return;
//            }
//            else if (Upinveninquan.Text == "" || Txteventiquan.Text == "0")
//            {
//                MessageBox.Show("please enter initial quantity", "Empty field required", MessageBoxButtons.OK, MessageBoxIcon.Information);
//                Upinveninquan.Focus();
//                return;
//            }
//            try
//            {
//                int.Parse(Upinveninquan.Text);
//                Double.Parse(Upinvenuprice.Text);
//            }
//            catch (Exception p)
//            {
//                MessageBox.Show("Please enter a valid figure", "numbers only");
//                return;
//            }
//            if (Upinvenuprice.Text == "")
//            {
//                MessageBox.Show("please enter unit price ", "Empty field required", MessageBoxButtons.OK, MessageBoxIcon.Information);
//                Upinvenuprice.Focus();
//                return;
//            }
//            if (Upinvencat.Text == null || Upinvencat.Text == "")
//            {
//                MessageBox.Show("please select product category", "Empty field required", MessageBoxButtons.OK, MessageBoxIcon.Information);
//                Upinvencat.Focus();
//                return;
//            }
//            if (Upinvenloc.Text == null || Txtvenloc.Text == "")
//            {
//                MessageBox.Show("please select product location", "Empty field required", MessageBoxButtons.OK, MessageBoxIcon.Information);
//                Upinvenloc.Focus();
//                return;
//            }
//            if (Upinvenshielve.Text == null || Txtivenbins.Text == "")
//            {
//                MessageBox.Show("please select product selve number", "Empty field required", MessageBoxButtons.OK, MessageBoxIcon.Information);
//                Upinvenshielve.Focus();
//                return;
//            }
//            if (UpinvenRECIEVE.Text == "")
//            {
//                MessageBox.Show("please enter recieved from", "Empty field required", MessageBoxButtons.OK, MessageBoxIcon.Information);
//                UpinvenRECIEVE.Focus();
//                return;
//            }


//            Upinvenuprice.Text = string.Format("{0:n}", double.Parse(Upinvenuprice.Text));

//            Double uprice = 0, quan = 0, cal = 0;
//            string price = "";

//            quan = double.Parse(Upinveninquan.Text);
//            uprice = double.Parse(Upinvenuprice.Text);
//            //int.Parse(Attnofdays.Text);

//            cal = quan * uprice;
//            price = cal.ToString();
//            price = string.Format("{0:n}", double.Parse(price));
//            // MessageBox.Show(price);


//            // return;
//            Edate.ResetText();
//            //Txtdate.ResetText();


//            //try
//            //{
//            //    double.Parse(Expupamount.Text);
//            //}
//            //catch
//            //{
//            //    MessageBox.Show("invalid character numbers only", "Amount", MessageBoxButtons.OK, MessageBoxIcon.Information);
//            //    Expupamount.Focus();
//            //    return;
//            //}




//            new Thread(() =>
//            {
//                //Thread.Sleep(1000);


//                Invoke((MethodInvoker)delegate
//                {
//                    if (Application.OpenForms.OfType<Pwait>().Count() == 1)
//                        Application.OpenForms.OfType<Pwait>().First().Close();
//                    Pwait Up = new Pwait();
//                    Up.Waitmesage.Text = "Updating...\r\nPlease Wait...";
//                    Up.Show();

//                    Upinvenuprice.Text = string.Format("{0:n}", double.Parse(Upinvenuprice.Text));
//                });

//                try
//                {




//                    MySqlConnection conQQs = new MySqlConnection(Connect.ConnectionString());
//                    conQQs.Open();
//                    MySqlCommand cmd1;
//                    cmd1 = conQQs.CreateCommand();
//                    cmd1.CommandText = "UPDATE `inventory` SET `PRODUCT NAME`=@img, `PRODUCT CODE`=@aa" +
//                    ",`INITIAL QUANTITY`=@bb,`UNIT PRICE`=@cc,`TOTAL`=@total,`CATEGORY`=@dd,`LOCATION`=@ee,`SHILVE/BIN`=@ff," +
//                    "`RECIEVED FROM`=@gg WHERE ID    ='" + Upexpide + "'";
//                    //SET IMAGE=-1,EMPLOYEE_ID=-2,FULL_NAME=-3,GENDER=-4,DATE_OF_BIRTH=-5,POSITION=-6,CONTACT=-7,ADDRESS=-8,EMAIL=-9,NEXT_OF_KIN_NAME=-10,NEXT_OF_KIN_NUMERBR=-11,USERNAME=-12,PASSWORD=-13 WHERE 1

//                    //`IMAGE`, `EMPLOYEE ID`, `FULLNAME`, `SEX`, `AGE`, `EMAIL`, `PERSONAL TELEPHONE`, `OFFICE TELEPHONE`, `EMERGENCY CONTACT`, `NATIONALITY`, `ID TYPE`, `NATIONAL ID`, `CURRENT PLAC OF WORK`, `YEARS OF EXPERIENCE`, `PIN`, `USERNAME`, `PASSWORD`, `ACCESS TYPE`, `OCCUPATIONAL ROLE`
//                    Invoke((MethodInvoker)delegate {


//                        cmd1.Parameters.AddWithValue("@ee", Upinvenloc.Text);
//                        cmd1.Parameters.AddWithValue("@ff", Upinvenshielve.Text);
//                        cmd1.Parameters.AddWithValue("@dd", Upinvencat.Text);
//                    });
//                    cmd1.Parameters.AddWithValue("@total", price);
//                    cmd1.Parameters.AddWithValue("@img", Upinvenpname.Text);
//                    cmd1.Parameters.AddWithValue("@aa", Upinvenpcode.Text);
//                    cmd1.Parameters.AddWithValue("@bb", Upinveninquan.Text);
//                    cmd1.Parameters.AddWithValue("@cc", Upinvenuprice.Text);
//                    cmd1.Parameters.AddWithValue("@gg", UpinvenRECIEVE.Text);








//                    int kks = cmd1.ExecuteNonQuery();

//                    if (kks > 0)
//                    {
//                        string TITLE = Dashinfo.Text + " / " + "UPDATE INVENTORY";
//                        string desc = "UPDATED INVENTORY WITH INVENTORY CODE  \r\n '" + Upinvenpcode.Text + "'  ";
//                        // MessageBox.Show("dones");
//                        //MySqlConnection copa = new MySqlConnection(Connect.ConnectionString());
//                        //copa.Open();
//                        //MySqlCommand cmd1;
//                        // cmd1 = copa.CreateCommand();
//                        cmd1.CommandText = "INSERT INTO `tracktrace`(`TITTLE`, `DESCRIPTION`, `EMPLOYEE NAME`, `DATE`, `TIME`) VALUES" +
//                            "(@ax,@ax1, @cx,@ddS,@axs)";

//                        cmd1.Parameters.AddWithValue("@ax", TITLE);
//                        cmd1.Parameters.AddWithValue("@ax1", desc);
//                        cmd1.Parameters.AddWithValue("@cx", Emname.Text);
//                        cmd1.Parameters.AddWithValue("@ddS", Edate.Value.ToString("yyyy-M-d"));
//                        cmd1.Parameters.AddWithValue("@axs", Edate.Value.ToString("hh:mm:ss"));

//                        int cks = cmd1.ExecuteNonQuery();

//                        if (cks > 0)
//                        {

//                            cmd1.CommandText = "SELECT  * FROM `inventory`";
//                            MySqlDataAdapter Adptot1 = new MySqlDataAdapter(cmd1);
//                            DataTable tbq1 = new DataTable();
//                            Adptot1.Fill(tbq1);

//                            //MessageBox.Show("Updated Successfully", "UPDATED", MessageBoxButtons.OK, MessageBoxIcon.Information);
//                            Invoke((MethodInvoker)delegate {
//                                if (Application.OpenForms.OfType<Pwait>().Count() == 1)
//                                    Application.OpenForms.OfType<Pwait>().First().Close();
//                                Gridinvent.DataSource = tbq1;
//                                Messagebx MS = new Messagebx();
//                                MS.ShowDialog();

//                                // Expupcat.itClear();

//                                Upexpide = "";
//                                Upinvenshielve.Text = null;
//                                Upinvencat.Text = null;
//                                Upinvenloc.Text = null;
//                                Upinvenpname.Clear();
//                                Upinvenpcode.Clear();
//                                Upinveninquan.Clear();
//                                Upinvenuprice.Clear();
//                                UpinvenRECIEVE.Clear();


//                            });
//                        }


//                    }



//                }
//                catch (Exception p)
//                {
//                    Invoke((MethodInvoker)delegate {
//                        if (Application.OpenForms.OfType<Pwait>().Count() == 1)
//                            Application.OpenForms.OfType<Pwait>().First().Close();

//                    });
//                    MessageBox.Show(p.Message);
//                }
//            }).Start();
//        }

//        private void Adstsch_TextChanged(object sender, EventArgs e)
//        {
//            try
//            {
//                if (Adstgrid.DataSource == null)
//                {
//                    MessageBox.Show("Please Load Items");
//                    //Btnuplcud.Visible = true;
//                    return;
//                }
//               //`PRODUCT NAME``INITIAL QUANTITY``ID`

//               (Adstgrid.DataSource as DataTable).DefaultView.RowFilter = String.Format(" `PRODUCT NAME` LIKE '%" + Adstsch.Text + "%' or `INITIAL QUANTITY` LIKE '%" + Adstsch.Text + "%'");
//                //    (Gridcus.DataSource as DataTable).DefaultView.RowFilter =
//            }
//            catch (Exception p)
//            {
//                MessageBox.Show(p.Message);
//            }
//        }

//        private void Reastdsch_TextChanged(object sender, EventArgs e)
//        {
//            try
//            {
//                if (Reasdtgrid.DataSource == null)
//                {
//                    MessageBox.Show("Please Refresh Items");
//                    //Btnuplcud.Visible = true;
//                    return;
//                }
//            //`ID TYPE`, `ID NUMBER`  `EVENT NAME`, `COMPANY NAME`, `INVOICE NUMBER`, `PAYMENT TYPE`, `TOTAL AMOUNT`, `AMOUNT PAID`, `BALANCE`, `DATE CREATED`
//            //`CATEGORY`, `PV NUMBER`, `CHEQUE OR RECIEPT`, `PURPOSE`, `AMOUNT`, `COMPANY NAME`, `ADDRESS`, `NUMBER`, `RECIEVED BY`, `ISSUED BY`, `ISSUE DATE
//            (Reasdtgrid.DataSource as DataTable).DefaultView.RowFilter = String.Format(" `RECIEVED FROM` LIKE '%" + Reastdsch.Text + "%'  or `PRODUCT NAME` LIKE '%" + Reastdsch.Text + "%'  ");
//                //   `PRODUCT NAME`, `QUANTITY`, `UNIT PRICE`, `TOTAL PRICE`, `RECIEVED FROM`
//            }
//            catch (Exception p)
//            {
//                MessageBox.Show(p.Message);
//            }
//        }

//        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
//        {
//            Inventorytitle.Text = " ISSUE ITEMS";
//            bunifuPages7.SelectedTab = tabPage5;
//        }

//        private void Issrf_Click(object sender, EventArgs e)
//        {




//            new Thread(() =>
//            {
//                //Thread.Sleep(1000);


//                Invoke((MethodInvoker)delegate
//                {
//                    if (Application.OpenForms.OfType<Pwait>().Count() == 1)
//                        Application.OpenForms.OfType<Pwait>().First().Close();
//                    Pwait Up = new Pwait();
//                    Up.Waitmesage.Text = "Refreshing...\r\nPlease Wait...";
//                    Up.Show();

//                });


//                try
//                {
//                    MySqlConnection copas = new MySqlConnection(Connect.ConnectionString());
//                    copas.Open();
//                    MySqlCommand cmd11;
//                    cmd11 = copas.CreateCommand();
//                    cmd11.CommandText = "SELECT  `ID`,`PRODUCT CODE`, `PRODUCT NAME`,`INITIAL QUANTITY`,`UNIT PRICE`,TOTAL FROM `inventory`";
//                    MySqlDataAdapter Adptot1 = new MySqlDataAdapter(cmd11);
//                    DataTable tbq1 = new DataTable();
//                    Adptot1.Fill(tbq1);
//                    Invoke((MethodInvoker)delegate {

//                        Invoke((MethodInvoker)delegate {
//                            if (Application.OpenForms.OfType<Pwait>().Count() == 1)
//                                Application.OpenForms.OfType<Pwait>().First().Close();

//                        });
//                        Issgrid.DataSource = tbq1;
//                        //Sheload.Visible = false;
//                    });
//                    //Bkgrid1.DataSource = tbq;
//                    // MessageBox.Show("Refresh successfully");
//                }
//                catch (Exception p)
//                {
//                    Invoke((MethodInvoker)delegate {
//                        if (Application.OpenForms.OfType<Pwait>().Count() == 1)
//                            Application.OpenForms.OfType<Pwait>().First().Close();

//                    });
//                    //Sheload.Visible = false;
//                    MessageBox.Show(p.Message);
//                }
//            }).Start();
//        }

//        private void Isssearch_TextChanged(object sender, EventArgs e)
//        {
//            try
//            {
//                if (Issgrid.DataSource == null)
//                {
//                    MessageBox.Show("Please Load Items");
//                    //Btnuplcud.Visible = true;
//                    return;
//                }
//               //`PRODUCT NAME``INITIAL QUANTITY``ID`

//               (Issgrid.DataSource as DataTable).DefaultView.RowFilter = String.Format(" `PRODUCT NAME` LIKE '%" + Isssearch.Text + "%' or `INITIAL QUANTITY` LIKE '%" + Isssearch.Text + "%'");
//                //    (Gridcus.DataSource as DataTable).DefaultView.RowFilter =
//            }
//            catch (Exception p)
//            {
//                MessageBox.Show(p.Message);
//            }
//        }
//        string tid = "";
//        private void Issgrid_Click(object sender, EventArgs e)
//        {
//            try
//            {


//                //invencat = Adstgrid.CurrentRow.Cells[0].Value.ToString();

//                //  MessageBox.Show("you have selected inventory item name" + Adstpname.Text + " ");
//                //Lnodays.Focus();
//                //return;

//                tid = Issgrid.CurrentRow.Cells[0].Value.ToString();
//                Isspcode.Text = Issgrid.CurrentRow.Cells[1].Value.ToString();
//                Isspname.Text = Issgrid.CurrentRow.Cells[2].Value.ToString();
//                Isspquantity.Text = Issgrid.CurrentRow.Cells[3].Value.ToString();
//                Issunit.Text = Issgrid.CurrentRow.Cells[4].Value.ToString();
//                ////MessageBox.Show(reference);
//                // Txtupinvenname.Focus();
//                // Txtupinvenname.SelectAll();
//            }
//            catch (Exception P)
//            {
//                MessageBox.Show("Please refresh items first ", "" + P.Message, MessageBoxButtons.OK, MessageBoxIcon.Warning);
//            }
//        }
//        string cls = "";
//        private void Isssave_Click(object sender, EventArgs e)
//        {
//            Edate.ResetText();
//            if (Issquanity.Text == "")
//            {
//                MessageBox.Show("PLEASE ADD AT LEAST 1 QUANTITY", "NUMBER EXCEPTION ", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
//                Issquanity.Focus();
//                return;
//            }
//            if (Isspquantity.Text == "")
//            {
//                MessageBox.Show("PLEASE SELECT AN ITEM FIRST", "NO INVENTORY PRODUCT SELECTED ", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
//                return;
//            }
//            if (Isspname.Text == "")
//            {
//                MessageBox.Show("PLEASE SELECT AN ITEM FIRST", "NO INVENTORY PRODUCT SELECTED ", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
//                return;
//            }
//            if (Ississued.Text == "")
//            {
//                MessageBox.Show("PLEASE ENTER iISUED TO ", "EMPTY FIELD REQUIRED ", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
//                Ississued.Focus();
//                return;
//            }

//            try
//            {
//                //double uprice = double.Parse(Adstnquan.Text);
//                //if (uprice < 1)
//                //{
//                //    MessageBox.Show("PLEASE ADD AT LEAST 1 QUANTITY", "NUMBER EXCEPTION ", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
//                //    return;
//                //}
//                //double prevquan = double.Parse(Isspquantity.Text);
//                //double quan = double.Parse(Issquanity.Text);
//                //double unit = double.Parse(Issunit.Text);
//                //double Cal = 0;
//                //double TOTAL = 0;
//                //double tocal = 0;


//                //if (prevquan < quan)
//                //{
//                //    MessageBox.Show("Sorry you do not have enough stock to continue","QUANTITY REQUEST IS MORE THAN PREVIOUS QUANTITY!",MessageBoxButtons.OK,MessageBoxIcon.Information);
//                //    return;
//                //}
//                //else
//                //{

//                //Cal = prevquan - quan;
//                //TOTAL = quan * unit;
//                ////tocal = Cal * CALS;
//                ////string cls = tocal.ToString();

//                //MessageBox.Show(Cal.ToString());
//                ////return;
//                //Isstotal.Text = TOTAL.ToString();
//                //Isstotal.Text = string.Format("{0:n}", double.Parse(Isstotal.Text));
//                //    return;
//                //}

//                //cls = string.Format("{0:n}", double.Parse(cls));
//                // return;

//                // MessageBox.Show(Cal.ToString());

//            }
//            catch (Exception P)
//            {
//                MessageBox.Show(P.Message);
//            }

//            //  SDF
//            // return;
//            new Thread(() =>
//            {
//                Invoke((MethodInvoker)delegate
//                {
//                    if (Application.OpenForms.OfType<Pwait>().Count() == 1)
//                        Application.OpenForms.OfType<Pwait>().First().Close();
//                    Pwait Up = new Pwait();
//                    Up.Waitmesage.Text = "Updating...\r\nPlease Wait...";
//                    Up.Show();

//                });
//                //`inventory` WHERE `PRODUCT NAME``INITIAL QUANTITY``ID`
//                try
//                {

//                    //double prev = double.Parse(Adstpquan.Text);
//                    //double stock = double.Parse(Adstnquan.Text);
//                    //double Cal = 0;
//                    //Cal = prev + stock;


//                    double prevquan = double.Parse(Isspquantity.Text);
//                    double quan = double.Parse(Issquanity.Text);
//                    double unit = double.Parse(Issunit.Text);
//                    double Cal = 0;
//                    double TOTAL = 0;
//                    double tocal = 0;


//                    if (prevquan < quan)
//                    {
//                        MessageBox.Show("Sorry you do not have enough stock to continue", "QUANTITY REQUEST IS MORE THAN PREVIOUS QUANTITY!", MessageBoxButtons.OK, MessageBoxIcon.Information);
//                        return;
//                    }
//                    else
//                    {

//                        Cal = prevquan - quan;
//                        TOTAL = quan * unit;
//                        tocal = Cal*unit;
//                        //tocal = Cal * CALS;
//                         cls = tocal.ToString();
//                        cls= string.Format("{0:n}", double.Parse(cls));
//                        //MessageBox.Show(Cal.ToString());
//                        //return;
//                        Invoke((MethodInvoker)delegate
//                        {







//                        Isstotal.Text = TOTAL.ToString();
//                        Isstotal.Text = string.Format("{0:n}", double.Parse(Isstotal.Text));
//                        });

//                       // return;
//                    }
//                        // MessageBox.Show(cls);

//                        //return;

//                        // MessageBox.Show(Cal.ToString());

//                        //INSERT INTO `invissue`(`ID`, `PRODUCT CODE`, `PRODUCT NAME`, `QUANTITY`, `UNIT PRICE`, `TOTAL PRICE`, `ISSUED TO`, `EMPLOYEE NAME`, `DATE`)
//                    MySqlConnection copa = new MySqlConnection(Connect.ConnectionString());
//                    copa.Open();
//                    MySqlCommand cmd1;
//                    cmd1 = copa.CreateCommand();
//                    cmd1.CommandText = "UPDATE inventory SET `INITIAL QUANTITY`=@SS,`TOTAL`=@SP WHERE  `ID`  = '" + tid + "'";
//                    cmd1.Parameters.AddWithValue("@SS", Cal);
//                    cmd1.Parameters.AddWithValue("@SP", cls);

//                    int klen = cmd1.ExecuteNonQuery();
//                    if (klen > 0)
//                    {

//                       // MessageBox.Show(cls);

//                        cmd1.CommandText = "INSERT INTO `invissue`(`PRODUCT CODE`, `PRODUCT NAME`, `QUANTITY`," +
//                        " `UNIT PRICE`, `TOTAL PRICE`, `ISSUED TO`, `EMPLOYEE NAME`, `DATE`) VALUES " +
//                         "(@i1,@i2,@i3,@i4,@i5,@i6,@i7,@i8)";

//                        cmd1.Parameters.AddWithValue("@i1", Isspcode.Text);
//                        cmd1.Parameters.AddWithValue("@i2", Isspname.Text);
//                        cmd1.Parameters.AddWithValue("@i3", Issquanity.Text);
//                        cmd1.Parameters.AddWithValue("@i4", Issunit.Text);
//                        cmd1.Parameters.AddWithValue("@i5", Isstotal.Text);
//                        cmd1.Parameters.AddWithValue("@i6", Ississued.Text);
//                        cmd1.Parameters.AddWithValue("@i7", Emname.Text);
//                        cmd1.Parameters.AddWithValue("@i8", Edate.Value.ToString("yyyy-M-d"));


//                        int cks = cmd1.ExecuteNonQuery();


//                        if (cks > 0)
//                        {
//                            string TITLE = Inventorytitle.Text;
//                            // Edate.ResetText();
//                            string desc = "ISSUED AN  INVENTORY NAMED ' '" + Isspname.Text + "'' WITH QUANTITY OF \r\n '" + Issquanity.Text + "'AND ISSUED TO \r\n '" + Ississued.Text + "' ";
//                            // MessageBox.Show("dones");
//                            cmd1.CommandText = "INSERT INTO `tracktrace`(`TITTLE`, `DESCRIPTION`, `EMPLOYEE NAME`, `DATE`, `TIME`) VALUES" +
//                                "(@ax,@ax1, @cx,@dd,@axs)";

//                            cmd1.Parameters.AddWithValue("@ax", TITLE);
//                            cmd1.Parameters.AddWithValue("@ax1", desc);
//                            cmd1.Parameters.AddWithValue("@cx", Emname.Text);
//                            cmd1.Parameters.AddWithValue("@dd", Edate.Value.ToString("yyyy-M-d"));
//                            cmd1.Parameters.AddWithValue("@axs", Edate.Value.ToString("hh:mm:ss"));
//                            cmd1.ExecuteNonQuery();





//                            cmd1.CommandText = " SELECT `ID`,`PRODUCT CODE`, `PRODUCT NAME`,`INITIAL QUANTITY`,`UNIT PRICE`,TOTAL FROM inventory  ";
//                            //`ID`,`PRODUCT CODE`, `PRODUCT NAME`,`INITIAL QUANTITY`,`UNIT PRICE`,TOTAL FROM inventory 
//                            ////    // cmds.CommandText = "SELECT * FROM employee WHERE CONCAT(Employee_ID, FULL_NAME) LIKE '%" + valuess + "%'";


//                            MySqlDataAdapter Adptot = new MySqlDataAdapter(cmd1);
//                            DataTable tbq = new DataTable();
//                            Adptot.Fill(tbq);
//                            //var locks = "INVENTORY / UPDATE INVENTORY STOCK";
//                            //cmd1.CommandText = "SELECT `ID`, `TITTLE`, `DESCRIPTION`, `EMPLOYEE NAME`, `DATE`, `TIME` FROM `tracktrace` WHERE `TITTLE` = '" + TITLE + "'";
//                            //MySqlDataAdapter Adptot = new MySqlDataAdapter(cmd1);
//                            //DataTable tbq = new DataTable();
//                            //Adptot.Fill(tbq);





//                            //Invoke((MethodInvoker)delegate
//                            //{



//                            //    Reasdtgrid.DataSource = tbq;





//                            //});


//                            //cmd1.CommandText = "SELECT  `ID`, `PRODUCT NAME`,`INITIAL QUANTITY` FROM `inventory`";
//                            //MySqlDataAdapter Adptot1 = new MySqlDataAdapter(cmd1);
//                            //DataTable tbq1 = new DataTable();
//                            //Adptot1.Fill(tbq1);





//                            Invoke((MethodInvoker)delegate
//                            {
//                                if (Application.OpenForms.OfType<Pwait>().Count() == 1)
//                                    Application.OpenForms.OfType<Pwait>().First().Close();

//                                Messagebx kk = new Messagebx();
//                                kk.ShowDialog();
//                                Issgrid.DataSource = tbq;

//                                Isspname.Clear();
//                                Isspcode.Clear();
//                                Issquanity.Clear();
//                                Isstotal.Clear();
//                                Isspquantity.Clear();
//                                Issquanity.Clear();
//                                Issunit.Clear();
//                                Ississued.Clear();

//                            });



//                            //SELECT `ID`, `TITTLE`, `DESCRIPTION`, `EMPLOYEE NAME`, `DATE`, `TIME` FROM `tracktrace` WHERE `TITTLE` = "INVENTORY / UPDATE INVENTORY STOCK"
//                        }
//                        else
//                        {
//                            Invoke((MethodInvoker)delegate
//                            {
//                                if (Application.OpenForms.OfType<Pwait>().Count() == 1)
//                                    Application.OpenForms.OfType<Pwait>().First().Close();

//                                //Messagebx kk = new Messagebx();
//                                //kk.ShowDialog();

//                            });
//                            MessageBox.Show("error adding track trace");
//                            //return;
//                        }
//                    }

//                    //String dates = DateTime.Now.ToString("hhmmss");

//                }
//                catch (Exception p)
//                {
//                    Invoke((MethodInvoker)delegate
//                    {
//                        if (Application.OpenForms.OfType<Pwait>().Count() == 1)
//                            Application.OpenForms.OfType<Pwait>().First().Close();

//                        //Messagebx kk = new Messagebx();
//                        //kk.ShowDialog();

//                    });
//                    MessageBox.Show(p.Message);
//                }
//            }).Start();
//        }

//        private void Issvrf_Click(object sender, EventArgs e)
//        {
//            //        this.Reasdtgrid.DefaultCellStyle.WrapMode =
//            //DataGridViewTriState.True;
//            string TITLE = Inventorytitle.Text;
//            if (Application.OpenForms.OfType<Pwait>().Count() == 1)
//                Application.OpenForms.OfType<Pwait>().First().Close();
//            Pwait mk = new Pwait();
//            mk.Waitmesage.Text = "Refreshing\r\nPlease Wait...";
//            mk.Show();
//            new Thread(() =>
//            {

//                try
//                {
//                    MySqlConnection copa = new MySqlConnection(Connect.ConnectionString());
//                    copa.Open();
//                    MySqlCommand cmd1;
//                    cmd1 = copa.CreateCommand();
//                    cmd1.CommandText = " select `ID`, `PRODUCT CODE`, `PRODUCT NAME`, `QUANTITY`, `UNIT PRICE`, `TOTAL PRICE`, `ISSUED TO`,  `DATE` from invissue";
//                    MySqlDataAdapter Adptot = new MySqlDataAdapter(cmd1);
//                    DataTable tbq = new DataTable();
//                    Adptot.Fill(tbq);





//                    Invoke((MethodInvoker)delegate
//                    {

//                        if (Application.OpenForms.OfType<Pwait>().Count() == 1)
//                            Application.OpenForms.OfType<Pwait>().First().Close();

//                        Issvgrid.DataSource = tbq;





//                    });

//                }
//                catch (Exception p)
//                {
//                    Invoke((MethodInvoker)delegate
//                    {

//                        if (Application.OpenForms.OfType<Pwait>().Count() == 1)
//                            Application.OpenForms.OfType<Pwait>().First().Close();

//                    });
//                    MessageBox.Show(p.Message);
//                }

//            }).Start();
//        }

//        //private void Isssseach_TextChanged(object sender, EventArgs e)
//        //{

//        //}

//        private void Issdate_ValueChanged(object sender, EventArgs e)
//        {
//            try
//            {
//                if (Issvgrid.DataSource == null)
//                {
//                    MessageBox.Show("Please Refresh Items");
//                    //Btnuplcud.Visible = true;
//                    return;
//                }
//            //`ID TYPE`, `ID NUMBER`  `EVENT NAME`, `COMPANY NAME`, `INVOICE NUMBER`, `PAYMENT TYPE`, `TOTAL AMOUNT`, `AMOUNT PAID`, `BALANCE`, `DATE CREATED`
//            //`CATEGORY`, `PV NUMBER`, `CHEQUE OR RECIEPT`, `PURPOSE`, `AMOUNT`, `COMPANY NAME`, `ADDRESS`, `NUMBER`, `RECIEVED BY`, `ISSUED BY`, `ISSUE DATE
//            (Issvgrid.DataSource as DataTable).DefaultView.RowFilter = String.Format(" DATE= '" + Issdate.Text + "'  ");
//                //    (Gridcus.DataSource as DataTable).DefaultView.RowFilter =
//            }
//            catch (Exception p)
//            {
//                MessageBox.Show(p.Message);
//            }
//        }

//        private void Issvsearch_TextChanged(object sender, EventArgs e)
//        {
//            try
//            {
//                if (Issvgrid.DataSource == null)
//                {
//                    MessageBox.Show("Please dRefresh Items");
//                    //Btnuplcud.Visible = true;
//                    return;
//                }
//           //`ID TYPE`, `ID NUMBER`  `EVENT NAME`, `COMPANY NAME`, `INVOICE NUMBER`, `PAYMENT TYPE`, `TOTAL AMOUNT`, `AMOUNT PAID`, `BALANCE`, `DATE CREATED`
//           //`CATEGORY`, `PV NUMBER`, `CHEQUE OR RECIEPT`, `PURPOSE`, `AMOUNT`, `COMPANY NAME`, `ADDRESS`, `NUMBER`, `RECIEVED BY`, `ISSUED BY`, `ISSUE DATE
//           (Issvgrid.DataSource as DataTable).DefaultView.RowFilter = String.Format(" `ISSUED TO` LIKE '%" + Issvsearch.Text + "%' or `PRODUCT NAME` LIKE '%" + Issvsearch.Text + "%'  ");
//                //   `PRODUCT NAME`, `QUANTITY`, `UNIT PRICE`, `TOTAL PRICE`, `RECIEVED FROM`
//            }
//            catch (Exception p)
//            {
//                MessageBox.Show(p.Message);
//            }
//        }

//        private void Proreport_Click(object sender, EventArgs e)
//        {
//            Dashinfo.Text = "INVRNTORY REPORTS";
//            bunifuPages1.SelectedTab = tabPage6;
//        }

//        private void Isearch_TextChanged(object sender, EventArgs e)
//        {
//            try
//            {
//                if (Igrids.DataSource == null)
//                {
//                    MessageBox.Show("Please Load Items");
//                    //Btnuplcud.Visible = true;
//                    return;
//                }
//               //`ID TYPE`, `ID NUMBER`
//               (Igrids.DataSource as DataTable).DefaultView.RowFilter = String.Format(" `EMPLOYEE NAME` LIKE '%" + Isearch.Text + "%' or `PRODUCT NAME` LIKE '%" + Isearch.Text + "%' or `PRODUCT CODE` LIKE '%" + Isearch.Text + "%' or `CATEGORY` LIKE '%" + Isearch.Text + "%' or `LOCATION` LIKE '%" + Isearch.Text + "%' or  `SHILVE/BIN` LIKE '%" + Isearch.Text + "%' or `RECIEVED FROM` LIKE '%" + Isearch.Text + "%' ");
//                //    (Gridcus.DataSource as DataTable).DefaultView.RowFilter =
//            }
//            catch (Exception p)
//            {
//                MessageBox.Show(p.Message);
//            }
//        }

//        private void Irefresh_Click(object sender, EventArgs e)
//        {
//            if (Application.OpenForms.OfType<Pwait>().Count() == 1)
//                Application.OpenForms.OfType<Pwait>().First().Close();
//            Pwait mk = new Pwait();
//            mk.Waitmesage.Text = "Filtering Dates\r\nPlease Wait...";
//            mk.Show();
//            new Thread(() =>
//            {



//                try
//                {

//                    MySqlConnection copa = new MySqlConnection(Connect.ConnectionString());
//                    copa.Open();
//                    MySqlCommand cmd1;
//                    cmd1 = copa.CreateCommand();
//                    cmd1.CommandText = "SELECT * FROM inventory WHERE Date BETWEEN '" + Ifromdate.Value.ToString("yyyy-MM-dd") + "' AND '" + Itodate.Value.ToString("yyyy-MM-dd") + "' ORDER BY `Time` ASC  ";

//                    MySqlDataAdapter Adptot = new MySqlDataAdapter(cmd1);
//                    DataTable tbq = new DataTable();
//                    Adptot.Fill(tbq);
//                    Invoke((MethodInvoker)delegate {

//                        if (Application.OpenForms.OfType<Pwait>().Count() == 1)
//                            Application.OpenForms.OfType<Pwait>().First().Close();

//                        Igrids.DataSource = tbq;
//                    });

//                }
//                catch (Exception p)
//                {

//                    Invoke((MethodInvoker)delegate {

//                        if (Application.OpenForms.OfType<Pwait>().Count() == 1)
//                            Application.OpenForms.OfType<Pwait>().First().Close();

//                    });

//                    MessageBox.Show(p.Message);
//                }

//            }).Start();
//        }

//        private void Isum_Click(object sender, EventArgs e)
//        {
//            Double sum1 = 0;
//            for (int i = 0; i < Igrids.Rows.Count; i++)
//            {
//                sum1 += Convert.ToDouble(Igrids.Rows[i].Cells[5].Value);

//            }
//            Itotal.Text = sum1.ToString();
//            Itotal.Text = string.Format("{0:n}", double.Parse(Itotal.Text));
//        }

//        private void Invpreview_Click(object sender, EventArgs e)
//        {
//            try
//            {


//                ktReport1.Clear();
//                ktReport1.AddLineBreak();
//                ktReport1.AddImage(Ieslogo.Image, "width = 220px");
//                ktReport1.AddLineBreak();

//                ktReport1.AddLineBreak();
//                ktReport1.AddLineBreak();


//                ktReport1.AddString("<div style='text-align: center;text-decoration: underline;font-size:20px'><b>INSTITUTE OF ENVIRONMENTAL STUDIES</b></div>");

//                ktReport1.AddLineBreak();
//                ktReport1.AddLineBreak();

//                ktReport1.AddLineBreak();

//                ktReport1.AddString("<div style='text-align: center;text-decoration: underline;font-size:60px'><b>" + Invenptext.Text + " </b></div>");


//                ktReport1.AddLineBreak();

//                ktReport1.AddLineBreak();

//                ktReport1.AddLineBreak();

//                ktReport1.AddLineBreak();


//                ktReport1.AddLineBreak();

//                //dataGridView1.Columns[5].Visible = false;
//                ktReport1.AddDatagridView(Igrids);
//                ktReport1.AddLineBreak();
//                DataTable header = new DataTable();

//                header.Columns.Add("<b></b>");
//                // header.Columns.Add("<b>GRAND TOTALs</b>");
//                header.Rows.Add(new object[] { "<b style'color:green;font-size:30px;'> TOTAL : " + Itotal.Text + "</b>" });
//                //header.Rows.Add(new object[] { "<b style'color:green;font-size:30px;'>AMOUNT PAID :" + Saleamp.Text + "</b>" });

//                //header.Rows.Add(new object[] { "<b style'color:green;font-size:30px;'> BALANCE: " + Salebal.Text + "</b>" });


//                ktReport1.AddDataTable(header, "width = 40px border=1 style='float:right'");

//                ktReport1.AddLineBreak();
//                ktReport1.AddLineBreak();
//                ktReport1.AddLineBreak();
//                ktReport1.AddLineBreak();

//                //ktReport1.AddString("<div style='postion: absolute;bottom:0;'><b>NOTE</b> PAYMENT IS DUE WITHIN <i>By Management</i></div>");
//                //Additlems.Columns[7].Visible = false;
//                ktReport1.ShowPrintPreviewDialog();
//                //Additlems.Columns[7].Visible = true;
//            }
//            catch (Exception p)
//            {
//                MessageBox.Show(p.Message);
//            }
//        }

//        private void Ireall_Click(object sender, EventArgs e)
//        {
//            if (Application.OpenForms.OfType<Pwait>().Count() == 1)
//                Application.OpenForms.OfType<Pwait>().First().Close();
//            Pwait mk = new Pwait();
//            mk.Waitmesage.Text = "Refreshing\r\nPlease Wait...";
//            mk.Show();
//            new Thread(() =>
//            {



//                try
//                {

//                    MySqlConnection copa = new MySqlConnection(Connect.ConnectionString());
//                    copa.Open();
//                    MySqlCommand cmd1;
//                    cmd1 = copa.CreateCommand();
//                    cmd1.CommandText = "SELECT * FROM inventory ";

//                    MySqlDataAdapter Adptot = new MySqlDataAdapter(cmd1);
//                    DataTable tbq = new DataTable();
//                    Adptot.Fill(tbq);
//                    Invoke((MethodInvoker)delegate {

//                        if (Application.OpenForms.OfType<Pwait>().Count() == 1)
//                            Application.OpenForms.OfType<Pwait>().First().Close();

//                        Igrids.DataSource = tbq;
//                    });

//                }
//                catch (Exception p)
//                {

//                    Invoke((MethodInvoker)delegate {

//                        if (Application.OpenForms.OfType<Pwait>().Count() == 1)
//                            Application.OpenForms.OfType<Pwait>().First().Close();

//                    });

//                    MessageBox.Show(p.Message);
//                }

//            }).Start();
//        }

//        private void Irecsdates_Click(object sender, EventArgs e)
//        {
//            if (Application.OpenForms.OfType<Pwait>().Count() == 1)
//                Application.OpenForms.OfType<Pwait>().First().Close();
//            Pwait mk = new Pwait();
//            mk.Waitmesage.Text = "Filtering Dates\r\nPlease Wait...";
//            mk.Show();
//            new Thread(() =>
//            {



//                try
//                {

//                    MySqlConnection copa = new MySqlConnection(Connect.ConnectionString());
//                    copa.Open();
//                    MySqlCommand cmd1;
//                    cmd1 = copa.CreateCommand();
//                    cmd1.CommandText = "SELECT * FROM invrecievd WHERE Date BETWEEN '" + Irecfdate.Value.ToString("yyyy-MM-dd") + "' AND '" + Irectdate.Value.ToString("yyyy-MM-dd") + "' ORDER BY `Date` ASC  ";

//                    MySqlDataAdapter Adptot = new MySqlDataAdapter(cmd1);
//                    DataTable tbq = new DataTable();
//                    Adptot.Fill(tbq);
//                    Invoke((MethodInvoker)delegate {

//                        if (Application.OpenForms.OfType<Pwait>().Count() == 1)
//                            Application.OpenForms.OfType<Pwait>().First().Close();

//                        Irecgrid.DataSource = tbq;
//                    });

//                }
//                catch (Exception p)
//                {

//                    Invoke((MethodInvoker)delegate {

//                        if (Application.OpenForms.OfType<Pwait>().Count() == 1)
//                            Application.OpenForms.OfType<Pwait>().First().Close();

//                    });

//                    MessageBox.Show(p.Message);
//                }

//            }).Start();
//        }

//        private void Irecsall_Click(object sender, EventArgs e)
//        {
//            if (Application.OpenForms.OfType<Pwait>().Count() == 1)
//                Application.OpenForms.OfType<Pwait>().First().Close();
//            Pwait mk = new Pwait();
//            mk.Waitmesage.Text = "Refreshing\r\nPlease Wait...";
//            mk.Show();
//            new Thread(() =>
//            {



//                try
//                {

//                    MySqlConnection copa = new MySqlConnection(Connect.ConnectionString());
//                    copa.Open();
//                    MySqlCommand cmd1;
//                    cmd1 = copa.CreateCommand();
//                    cmd1.CommandText = "SELECT * FROM invrecievd ";

//                    MySqlDataAdapter Adptot = new MySqlDataAdapter(cmd1);
//                    DataTable tbq = new DataTable();
//                    Adptot.Fill(tbq);
//                    Invoke((MethodInvoker)delegate {

//                        if (Application.OpenForms.OfType<Pwait>().Count() == 1)
//                            Application.OpenForms.OfType<Pwait>().First().Close();

//                        Irecgrid.DataSource = tbq;
//                    });

//                }
//                catch (Exception p)
//                {

//                    Invoke((MethodInvoker)delegate {

//                        if (Application.OpenForms.OfType<Pwait>().Count() == 1)
//                            Application.OpenForms.OfType<Pwait>().First().Close();

//                    });

//                    MessageBox.Show(p.Message);
//                }

//            }).Start();
//        }

//        private void Irecsearch_TextChanged(object sender, EventArgs e)
//        {
//            try
//            {
//                if (Irecgrid.DataSource == null)
//                {
//                    MessageBox.Show("Please Load Items");
//                    //Btnuplcud.Visible = true;
//                    return;
//                }
//               //`ID TYPE`, `ID NUMBER`
//               (Irecgrid.DataSource as DataTable).DefaultView.RowFilter = String.Format(" `EMPLOYEE NAME` LIKE '%" + Irecsearch.Text + "%' or `PRODUCT NAME` LIKE '%" + Irecsearch.Text + "%' or `PRODUCT CODE` LIKE '%" + Irecsearch.Text + "%' or `RECIEVED FROM` LIKE '%" + Irecsearch.Text + "%' ");
//                //    (Gridcus.DataSource as DataTable).DefaultView.RowFilter =
//            }
//            catch (Exception p)
//            {
//                MessageBox.Show(p.Message);
//            }
//        }

//        private void Irecsum_Click(object sender, EventArgs e)
//        {
//            Double sum1 = 0;
//            for (int i = 0; i < Irecgrid.Rows.Count; i++)
//            {
//                sum1 += Convert.ToDouble(Irecgrid.Rows[i].Cells[5].Value);

//            }
//            Irectotal.Text = sum1.ToString();
//            Irectotal.Text = string.Format("{0:n}", double.Parse(Irectotal.Text));
//        }

//        private void Irecprint_Click(object sender, EventArgs e)
//        {
//            try
//            {


//                ktReport1.Clear();
//                ktReport1.AddLineBreak();
//                ktReport1.AddImage(Ieslogo.Image, "width = 220px");
//                ktReport1.AddLineBreak();

//                ktReport1.AddLineBreak();
//                ktReport1.AddLineBreak();


//                ktReport1.AddString("<div style='text-align: center;text-decoration: underline;font-size:20px'><b>INSTITUTE OF ENVIRONMENTAL STUDIES</b></div>");

//                ktReport1.AddLineBreak();
//                ktReport1.AddLineBreak();

//                ktReport1.AddLineBreak();

//                ktReport1.AddString("<div style='text-align: center;text-decoration: underline;font-size:40px'><b>" + Irectittle.Text + " </b></div>");


//                ktReport1.AddLineBreak();

//                ktReport1.AddLineBreak();

//                ktReport1.AddLineBreak();

//                ktReport1.AddLineBreak();


//                ktReport1.AddLineBreak();

//                //dataGridView1.Columns[5].Visible = false;
//                ktReport1.AddDatagridView(Irecgrid);
//                ktReport1.AddLineBreak();
//                DataTable header = new DataTable();

//                header.Columns.Add("<b></b>");
//                // header.Columns.Add("<b>GRAND TOTALs</b>");
//                header.Rows.Add(new object[] { "<b style'color:green;font-size:50px;'> TOTAL : " + Irectotal.Text + "</b>" });
//                //header.Rows.Add(new object[] { "<b style'color:green;font-size:30px;'>AMOUNT PAID :" + Saleamp.Text + "</b>" });

//                //header.Rows.Add(new object[] { "<b style'color:green;font-size:30px;'> BALANCE: " + Salebal.Text + "</b>" });


//                ktReport1.AddDataTable(header, "width = 40px border=1 style='float:right'");

//                ktReport1.AddLineBreak();
//                ktReport1.AddLineBreak();
//                ktReport1.AddLineBreak();
//                ktReport1.AddLineBreak();

//                //ktReport1.AddString("<div style='postion: absolute;bottom:0;'><b>NOTE</b> PAYMENT IS DUE WITHIN <i>By Management</i></div>");
//                //Additlems.Columns[7].Visible = false;
//                ktReport1.ShowPrintPreviewDialog();
//                //Additlems.Columns[7].Visible = true;
//            }
//            catch (Exception p)
//            {
//                MessageBox.Show(p.Message);
//            }
//        }

//        //private void Ireall_Click(object sender, EventArgs e)
//        //{
//        //    if (Application.OpenForms.OfType<Pwait>().Count() == 1)
//        //        Application.OpenForms.OfType<Pwait>().First().Close();
//        //    Pwait mk = new Pwait();
//        //    mk.Waitmesage.Text = "Refreshing\r\nPlease Wait...";
//        //    mk.Show();
//        //    new Thread(() =>
//        //    {



//        //        try
//        //        {

//        //            MySqlConnection copa = new MySqlConnection(Connect.ConnectionString());
//        //            copa.Open();
//        //            MySqlCommand cmd1;
//        //            cmd1 = copa.CreateCommand();
//        //            cmd1.CommandText = "SELECT * FROM inventory ";

//        //            MySqlDataAdapter Adptot = new MySqlDataAdapter(cmd1);
//        //            DataTable tbq = new DataTable();
//        //            Adptot.Fill(tbq);
//        //            Invoke((MethodInvoker)delegate {

//        //                if (Application.OpenForms.OfType<Pwait>().Count() == 1)
//        //                    Application.OpenForms.OfType<Pwait>().First().Close();

//        //                Igrids.DataSource = tbq;
//        //            });

//        //        }
//        //        catch (Exception p)
//        //        {

//        //            Invoke((MethodInvoker)delegate {

//        //                if (Application.OpenForms.OfType<Pwait>().Count() == 1)
//        //                    Application.OpenForms.OfType<Pwait>().First().Close();

//        //            });

//        //            MessageBox.Show(p.Message);
//        //        }

//        //    }).Start();
//        //}

//        private void Issuprint_Click(object sender, EventArgs e)
//        {
//            try
//            {


//                ktReport1.Clear();
//                ktReport1.AddLineBreak();
//                ktReport1.AddImage(Ieslogo.Image, "width = 220px");
//                ktReport1.AddLineBreak();

//                ktReport1.AddLineBreak();
//                ktReport1.AddLineBreak();


//                ktReport1.AddString("<div style='text-align: center;text-decoration: underline;font-size:20px'><b>INSTITUTE OF ENVIRONMENTAL STUDIES</b></div>");

//                ktReport1.AddLineBreak();
//                ktReport1.AddLineBreak();

//                ktReport1.AddLineBreak();

//                ktReport1.AddString("<div style='text-align: center;text-decoration: underline;font-size:40px'><b>" + Issutitle.Text + " </b></div>");


//                ktReport1.AddLineBreak();

//                ktReport1.AddLineBreak();

//                ktReport1.AddLineBreak();

//                ktReport1.AddLineBreak();


//                ktReport1.AddLineBreak();

//                //dataGridView1.Columns[5].Visible = false;
//                ktReport1.AddDatagridView(Issugrid);
//                ktReport1.AddLineBreak();
//                DataTable header = new DataTable();

//                header.Columns.Add("<b></b>");
//                // header.Columns.Add("<b>GRAND TOTALs</b>");
//                header.Rows.Add(new object[] { "<b style'color:green;font-size:50px;'> TOTAL : " + Issutotal.Text + "</b>" });
//                //header.Rows.Add(new object[] { "<b style'color:green;font-size:30px;'>AMOUNT PAID :" + Saleamp.Text + "</b>" });

//                //header.Rows.Add(new object[] { "<b style'color:green;font-size:30px;'> BALANCE: " + Salebal.Text + "</b>" });


//                ktReport1.AddDataTable(header, "width = 40px border=1 style='float:right'");

//                ktReport1.AddLineBreak();
//                ktReport1.AddLineBreak();
//                ktReport1.AddLineBreak();
//                ktReport1.AddLineBreak();

//                //ktReport1.AddString("<div style='postion: absolute;bottom:0;'><b>NOTE</b> PAYMENT IS DUE WITHIN <i>By Management</i></div>");
//                //Additlems.Columns[7].Visible = false;
//                ktReport1.ShowPrintPreviewDialog();
//                //Additlems.Columns[7].Visible = true;
//            }
//            catch (Exception p)
//            {
//                MessageBox.Show(p.Message);
//            }
//        }

//        private void Issusdate_Click(object sender, EventArgs e)
//        {
//            if (Application.OpenForms.OfType<Pwait>().Count() == 1)
//                Application.OpenForms.OfType<Pwait>().First().Close();
//            Pwait mk = new Pwait();
//            mk.Waitmesage.Text = "Filtering Dates\r\nPlease Wait...";
//            mk.Show();
//            new Thread(() =>
//            {



//                try
//                {

//                    MySqlConnection copa = new MySqlConnection(Connect.ConnectionString());
//                    copa.Open();
//                    MySqlCommand cmd1;
//                    cmd1 = copa.CreateCommand();
//                    cmd1.CommandText = "SELECT * FROM invissue WHERE Date BETWEEN '" + Issufdate.Value.ToString("yyyy-MM-dd") + "' AND '" + Issutdate.Value.ToString("yyyy-MM-dd") + "' ORDER BY `Date` ASC  ";

//                    MySqlDataAdapter Adptot = new MySqlDataAdapter(cmd1);
//                    DataTable tbq = new DataTable();
//                    Adptot.Fill(tbq);
//                    Invoke((MethodInvoker)delegate {

//                        if (Application.OpenForms.OfType<Pwait>().Count() == 1)
//                            Application.OpenForms.OfType<Pwait>().First().Close();

//                        Issugrid.DataSource = tbq;
//                    });

//                }
//                catch (Exception p)
//                {

//                    Invoke((MethodInvoker)delegate {

//                        if (Application.OpenForms.OfType<Pwait>().Count() == 1)
//                            Application.OpenForms.OfType<Pwait>().First().Close();

//                    });

//                    MessageBox.Show(p.Message);
//                }

//            }).Start();
//        }

//        private void Issusall_Click(object sender, EventArgs e)
//        {
//            if (Application.OpenForms.OfType<Pwait>().Count() == 1)
//                Application.OpenForms.OfType<Pwait>().First().Close();
//            Pwait mk = new Pwait();
//            mk.Waitmesage.Text = "Refreshing\r\nPlease Wait...";
//            mk.Show();
//            new Thread(() =>
//            {



//                try
//                {

//                    MySqlConnection copa = new MySqlConnection(Connect.ConnectionString());
//                    copa.Open();
//                    MySqlCommand cmd1;
//                    cmd1 = copa.CreateCommand();
//                    cmd1.CommandText = "SELECT * FROM invissue ";

//                    MySqlDataAdapter Adptot = new MySqlDataAdapter(cmd1);
//                    DataTable tbq = new DataTable();
//                    Adptot.Fill(tbq);
//                    Invoke((MethodInvoker)delegate {

//                        if (Application.OpenForms.OfType<Pwait>().Count() == 1)
//                            Application.OpenForms.OfType<Pwait>().First().Close();

//                        Issugrid.DataSource = tbq;
//                    });

//                }
//                catch (Exception p)
//                {

//                    Invoke((MethodInvoker)delegate {

//                        if (Application.OpenForms.OfType<Pwait>().Count() == 1)
//                            Application.OpenForms.OfType<Pwait>().First().Close();

//                    });

//                    MessageBox.Show(p.Message);
//                }

//            }).Start();
//        }

//        private void Issusum_Click(object sender, EventArgs e)
//        {
//            Double sum1 = 0;
//            for (int i = 0; i < Issugrid.Rows.Count; i++)
//            {
//                sum1 += Convert.ToDouble(Issugrid.Rows[i].Cells[5].Value);

//            }
//            Issutotal.Text = sum1.ToString();
//            Issutotal.Text = string.Format("{0:n}", double.Parse(Issutotal.Text));
//        }

//        private void Issusearch_TextChanged(object sender, EventArgs e)
//        {
//            try
//            {
//                if (Issugrid.DataSource == null)
//                {
//                    MessageBox.Show("Please Load Items");
//                    //Btnuplcud.Visible = true;
//                    return;
//                }
//               //`ID TYPE`, `ID NUMBER`
//               (Issugrid.DataSource as DataTable).DefaultView.RowFilter = String.Format(" `EMPLOYEE NAME` LIKE '%" + Issusearch.Text + "%' or `PRODUCT NAME` LIKE '%" + Issusearch.Text + "%' or `PRODUCT CODE` LIKE '%" + Issusearch.Text + "%' or  `ISSUED TO` LIKE '%" + Issusearch.Text + "%' ");
//                //    (Gridcus.DataSource as DataTable).DefaultView.RowFilter =
//            }
//            catch (Exception p)
//            {
//                MessageBox.Show(p.Message);
//            }
//        }

//        private void Repinrep_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
//        {
//            Reptittle.Text = "INVENTORY REPORT";
//            bunifuPages2.SelectedTab = tabPage4;
//        }

//        private void Reprecrep_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
//        {
//            Reptittle.Text = "RECIEVED INVENTORY REPORT";
//            bunifuPages2.SelectedTab = tabPage7;
//        }

//        private void Repissrep_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
//        {
//            Reptittle.Text = "ISSUED INVENTORY REPORT";
//            bunifuPages2.SelectedTab = tabPage8;
//        }

//        private void Updateinvent_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
//        {
//            Settitle.Text = "UPDATE INVENTORY";
//            bunifuPages8.SelectedTab = tabPage31;
//            //Invengen();
//        }

//        private void Addinvent_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
//        {
//            Settitle.Text = "ADD INVENTORY";
//            bunifuPages8.SelectedTab = tabPage30;
//            //Invengen();
//        }

//        private void Btnupivenbinsave_Click(object sender, EventArgs e)
//        {
//            Edate.ResetText();
//            if (Txtupivenbinname.Text == "")
//            {
//                MessageBox.Show("please search data to update");
//                Txtupivenbinname.Focus();
//                return;
//            }
//            if (invenbin == "")
//            {
//                MessageBox.Show("please search data to update");
//                //Txtupinvenname.Focus();
//                return;
//            }

//            if (Application.OpenForms.OfType<Pwait>().Count() == 1)
//                Application.OpenForms.OfType<Pwait>().First().Close();
//            Pwait mk = new Pwait();
//            mk.Waitmesage.Text = "Updating\r\nPlease Wait...";
//            mk.Show();
//            new Thread(() =>
//            {

//                try
//                {
//                    MySqlConnection conQQs = new MySqlConnection(Connect.ConnectionString());
//                    conQQs.Open();
//                    MySqlCommand cmd2;
//                    cmd2 = conQQs.CreateCommand();
//                    cmd2.CommandText = "UPDATE inventorybin SET `SHELVE/BIN`=@SSL WHERE  `SHELVE/BIN`  = '" + invenbin + "'";




//                    // cmd1.Parameters.AddWithValue("@bb", NEWQUANT);
//                    cmd2.Parameters.AddWithValue("@SSL", Txtupivenbinname.Text);




//                    int kks = cmd2.ExecuteNonQuery();
//                    if (kks > 0)
//                    {
//                        //Edate.ResetText();
//                        string TITLE = Dashinfo.Text + " / " + "  UPDATE INVENTORY SHELVE/BIN";
//                        string desc = "CHANGED INVENTROY SHELVE/BIN NAMED '" + recname + "' \r\n TO '" + Txtupivenbinname.Text + "' ";
//                        // MessageBox.Show("dones");
//                        //MySqlConnection copa = new MySqlConnection(Connect.ConnectionString());
//                        //copa.Open();
//                        //MySqlCommand cmd1;
//                        //cmd1 = copa.CreateCommand();
//                        cmd2.CommandText = "INSERT INTO `tracktrace`(`TITTLE`, `DESCRIPTION`, `EMPLOYEE NAME`, `DATE`, `TIME`) VALUES" +
//                            "(@axD,@ax1, @cxA,@ddA,@axsA)";

//                        cmd2.Parameters.AddWithValue("@axD", TITLE);
//                        cmd2.Parameters.AddWithValue("@ax1", desc);
//                        cmd2.Parameters.AddWithValue("@cxA", Emname.Text);
//                        cmd2.Parameters.AddWithValue("@ddA", Edate.Value.ToString("yyyy-M-d"));
//                        cmd2.Parameters.AddWithValue("@axsA", Edate.Value.ToString("hh:mm:ss"));
//                        int cks = cmd2.ExecuteNonQuery();

//                        if (cks > 0)
//                        {


//                            cmd2.CommandText = "select `SHELVE/BIN` from inventorybin ";
//                            MySqlDataAdapter Adptot = new MySqlDataAdapter(cmd2);
//                            DataTable tbq = new DataTable();
//                            Adptot.Fill(tbq);



//                            Invoke((MethodInvoker)delegate
//                            {
//                                if (Application.OpenForms.OfType<Pwait>().Count() == 1)
//                                    Application.OpenForms.OfType<Pwait>().First().Close();

//                                Messagebx MS = new Messagebx();
//                                MS.ShowDialog();
//                                upivenbingrid.DataSource = tbq;
//                                Txtupivenbinname.Clear();
//                                invenbin = "";
//                            });

//                        }


//                    }


//                }
//                catch (Exception p)
//                {
//                    Invoke((MethodInvoker)delegate
//                    {
//                        if (Application.OpenForms.OfType<Pwait>().Count() == 1)
//                            Application.OpenForms.OfType<Pwait>().First().Close();

//                    });
//                    MessageBox.Show(p.Message);
//                }

//            }).Start();
//        }




//    }
//}
