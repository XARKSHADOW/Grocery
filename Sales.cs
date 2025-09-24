using MySql.Data.MySqlClient;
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

namespace GSHOPYSYTEM
{
    public partial class Sales : Form
    {
        public Sales()
        {
            InitializeComponent();
        }

        private void Emname_Click(object sender, EventArgs e)
        {

        }
        public void Invengen()
        {


            try
            {
            String dates = DateTime.Now.ToString("hmss");
            String date = DateTime.Now.ToString("yyMd");
            //dates = dates.Substring(dates.Length - 3, 3);

            int NUM2 = new Random().Next(01, 100);
            //int NUM3 = new Random().Next(0001, 9999);

            Saleid.Text = "SAL" + NUM2  + date+dates;
           // MessageBox.Show(dates);
                
            }
            catch(Exception P)
            {
                MessageBox.Show(P.Message);
            }



            //MessageBox.Show(CIDS);
        }
        private void Salerf_Click(object sender, EventArgs e)
        {
            Salesearch.Visible = true;
            Salegrid1.Visible = true;

            if(Salesearch.Visible==true && Salegrid1.Visible == true)
            {

               // Invengen();


                new Thread(() =>
                {
                    //Thread.Sleep(1000);


                    Invoke((MethodInvoker)delegate
                    {
                        if (Application.OpenForms.OfType<Pwait>().Count() == 1)
                            Application.OpenForms.OfType<Pwait>().First().Close();
                        Pwait Up = new Pwait();
                        Up.Waitmesage.Text = "Refreshing...\r\nPlease Wait...";
                        Up.Show();

                    });


                    try
                    {
                        MySqlConnection copas = new MySqlConnection(Connect.ConnectionString());
                        copas.Open();
                        MySqlCommand cmd11;
                        cmd11 = copas.CreateCommand();
                        cmd11.CommandText = "SELECT ID, `PRODUCT CODE`, `PRODUCT NAME`, `DESCRIPTION`, `UNIT PRICE`, `QUANTITY LEFT`, `CATEGORY`, `LOCATION`, `SHILVE/BIN`,`QUANTITY SOLD`,`QUANTITY PURCHASED` FROM `inventory` ";
                        //`QUANTITY LEFT``QUANTITY SOLD``QUANTITY PURCHASED`
                        MySqlDataAdapter Adptot1 = new MySqlDataAdapter(cmd11);
                        DataTable tbq1 = new DataTable();
                        Adptot1.Fill(tbq1);
                        Invoke((MethodInvoker)delegate {
                            if (Application.OpenForms.OfType<Pwait>().Count() == 1)
                                Application.OpenForms.OfType<Pwait>().First().Close();

                            Salegrid1.DataSource = tbq1;
                        });
                        //Bkgrid1.DataSource = tbq;
                        //Txtivenbins.DisplayMember = "SHELVE/BIN";
                        //Txtivenbins.Text = "";
                        //MessageBox.Show("Refresh successfully");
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
            else
            {
                Salesearch.Visible = false;
                Salegrid1.Visible = false;
            }
        }

        private void Salesearch_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (Salegrid1.DataSource == null)
                {
                    MessageBox.Show("Please Load Items");
                    //Btnuplcud.Visible = true;
                    return;
                }
               //`ID TYPE`, `ID NUMBER`
               (Salegrid1.DataSource as DataTable).DefaultView.RowFilter = String.Format("`PRODUCT NAME` LIKE '%" + Salesearch.Text + "%' or `PRODUCT CODE` LIKE '%" + Salesearch.Text + "%' or `CATEGORY` LIKE '%" + Salesearch.Text + "%' or `LOCATION` LIKE '%" + Salesearch.Text + "%' or  `SHILVE/BIN` LIKE '%" + Salesearch.Text + "%'");
                //    (Gridcus.DataSource as DataTable).DefaultView.RowFilter =
            }
            catch (Exception p)
            {
                MessageBox.Show(p.Message);
            }
        }
        string id = "", pid = "", pname = "", pqty = "", GTOTAL = "", uprice = "", klens = "", gettt="";

        private void Sales_Load(object sender, EventArgs e)
        {
            Invengen();
        }

        private void Amtpaid_TextChanged(object sender, EventArgs e)
        {
            if(Amtpaid.Text == "")
            {
                Bal.Text = "0";
            }
            else
            {

           

                try
                {
                    double TOTAL = Convert.ToDouble(Stotal.Text);
                    double PQUAN = Convert.ToDouble(Amtpaid.Text);
                    double CAL = 0;
              

                
                     CAL = PQUAN - TOTAL;
                    //double sop = PQUAN * TTLS;
                    Bal.Text = CAL.ToString();

                    //lunch = LUNCHP * NODAYS;

                    Bal.Text = string.Format("{0:n}", double.Parse(Bal.Text));
                }
                catch(Exception P)
                {
                    //MessageBox.Show(P.Message);
                    //Amtpaid.Text = "0";
                }

            }
        }

        public void Print()
        {






            try
            {


                ktReport1.Clear();
                ktReport1.AddLineBreak();
                ktReport1.AddImage(pictureBox1.Image, "width = 300px");
                ktReport1.AddLineBreak();

                ktReport1.AddLineBreak();
                ktReport1.AddLineBreak();


                ktReport1.AddString("<div style='text-align: center;text-decoration: none;font-size:20px'><b>RONASAC ENTERPRISE</b></div>");
               // ktReport1.AddString("<div style='text-align: left;text-decoration: underline;font-size:10px'><b>RONASAC ENTERPRISE</b></div>");

               ktReport1.AddLineBreak();
                ktReport1.AddString("<div style='text-align: center;text-decoration: none;font-size:10px'><b>SALES RECIEPT</b></div>");
                ktReport1.AddLineBreak();

                ktReport1.AddLineBreak();

                //ktReport1.AddString("<div style='text-align: center;text-decoration: underline;font-size:40px'><b>" + Irectittle.Text + " </b></div>");


                //ktReport1.AddLineBreak();

                //ktReport1.AddLineBreak();

                //ktReport1.AddLineBreak();

                //ktReport1.AddLineBreak();


                //ktReport1.AddLineBreak();

                //dataGridView1.Columns[5].Visible = false;
                ktReport1.AddDatagridView(Salegrid2);
                ktReport1.AddLineBreak();
                DataTable header = new DataTable();

                header.Columns.Add("<b></b>");









                // header.Rows.Add(new object[] { "<b style'color:green;font-size:50px;'> TOTAL : " + gettt + "</b>" });
                string gch = "GHC   " + gettt;

                ktReport1.AddString("<div style='postion: absolute;text-align: right;bottom:0;'><b>&nbsp;&nbsp;&nbsp;Total: </b>  " + gch + " </div>");
                ktReport1.AddString("<div style='postion: absolute;text-align: right;bottom:0;'><b>Amount Paid:    </b>  GHC" + Amtpaid.Text + " </div>");
                ktReport1.AddString("<div style='postion: absolute;text-align: right;bottom:0;'><b>Change Due:    </b>  GHC " + Bal.Text + " </div>");
                // header.Columns.Add("<b>GRAND TOTALs</b>");
                //header.Rows.Add(new object[] { "<b style'color:green;font-size:30px;'>AMOUNT PAID :" + Saleamp.Text + "</b>" });

                //header.Rows.Add(new object[] { "<b style'color:green;font-size:30px;'> BALANCE: " + Salebal.Text + "</b>" });


                ktReport1.AddDataTable(header, "width = 40px border=1 style='float:right'");

                ktReport1.AddLineBreak();
                ktReport1.AddLineBreak();

                ktReport1.AddString("<div style='postion: absolute;text-align: center;bottom:0;'><b>NOTE</b> items sold are not refundable! <i>By Management</i></div>");
                ktReport1.AddLineBreak();
                ktReport1.AddString("<div style='postion: absolute;text-align: center;bottom:0;'>powered by phil klen 0546878148/0266211582</div>");
                ktReport1.AddLineBreak();
                ktReport1.AddLineBreak();
                ktReport1.AddLineBreak();
                //Additlems.Columns[7].Visible = false;

                //ktReport1.Print();
                //ktReport1.ShowPageSetupDialog();
                ktReport1.ShowPrintPreviewDialog();
                //Additlems.Columns[7].Visible = true;
            }
            catch (Exception p)
            {
                MessageBox.Show(p.Message);
            }
        }

        public void Print2()
        {






            try
            {


                ktReport1.Clear();
                ktReport1.AddLineBreak();
                ktReport1.AddImage(pictureBox1.Image, "width = 300px");
                ktReport1.AddLineBreak();

                ktReport1.AddLineBreak();
                //ktReport1.AddLineBreak();


                ktReport1.AddString("<div style='text-align: center;text-decoration: none;font-size:20px'><b>RONASAC ENTERPRISE</b></div>");
                ktReport1.AddString("<div style='text-align: center;text-decoration: none;font-size:10px'><b>BANI HALL, UNIVERSITY OF GHANA LEGON</b></div>");
                // ktReport1.AddString("<div style='text-align: left;text-decoration: underline;font-size:10px'><b>RONASAC ENTERPRISE</b></div>");

                ktReport1.AddLineBreak();
                ktReport1.AddString("<div style='text-align: center;text-decoration: none;font-size:10px'><b>SALES RECIEPT</b></div>");
                ktReport1.AddLineBreak();
                ktReport1.AddString("<div style='float: left;text-decoration: none;font-size:10px'><b>RECIEPT NO. "+ Saleid.Text+"</b></div>");
                ktReport1.AddString("<div style='float: right;text-decoration: none;font-size:10px'><b>DATE. " + Edate.Text + "</b></div>");
                ktReport1.AddLineBreak();
                ktReport1.AddString("<div style='text-align: right;text-decoration: none;font-size:10px'><b>TIME. " + Edate.Value.ToString("hh:mm:ss") + "</b></div>");
                ktReport1.AddLineBreak();

                //ktReport1.AddString("<div style='text-align: center;text-decoration: underline;font-size:40px'><b>" + Irectittle.Text + " </b></div>");


                //ktReport1.AddLineBreak();

                //ktReport1.AddLineBreak();

                //ktReport1.AddLineBreak();

                //ktReport1.AddLineBreak();


                //ktReport1.AddLineBreak();

                //dataGridView1.Columns[5].Visible = false;
                ktReport1.AddDatagridView(Salegrid2);
                ktReport1.AddLineBreak();
                DataTable header = new DataTable();

                header.Columns.Add("<b></b>");









                // header.Rows.Add(new object[] { "<b style'color:green;font-size:50px;'> TOTAL : " + gettt + "</b>" });
                string gch = "GHC   " + gettt;

                ktReport1.AddString("<div style='postion: absolute;text-align: right;bottom:0;'><b>&nbsp;&nbsp;&nbsp;Total: </b>  " + gch + " </div>");
                ktReport1.AddString("<div style='postion: absolute;text-align: right;bottom:0;'><b>Amount Paid:    </b>  GHC" + Amtpaid.Text + " </div>");
                ktReport1.AddString("<div style='postion: absolute;text-align: right;bottom:0;'><b>Change Due:    </b>  GHC " + Bal.Text + " </div>");
                // header.Columns.Add("<b>GRAND TOTALs</b>");
                //header.Rows.Add(new object[] { "<b style'color:green;font-size:30px;'>AMOUNT PAID :" + Saleamp.Text + "</b>" });

                //header.Rows.Add(new object[] { "<b style'color:green;font-size:30px;'> BALANCE: " + Salebal.Text + "</b>" });


                ktReport1.AddDataTable(header, "width = 40px border=1 style='float:right'");

                ktReport1.AddLineBreak();
                ktReport1.AddLineBreak();

                ktReport1.AddString("<div style='postion: absolute;text-align: center;bottom:0;'><b>NOTE</b> items sold are not refundable! <i>By Management</i></div>");
                ktReport1.AddLineBreak();
                ktReport1.AddString("<div style='postion: absolute;text-align: center;bottom:0;'>powered by phil klen 0546878148/0266211582</div>");
                ktReport1.AddLineBreak();
                ktReport1.AddLineBreak();
                ktReport1.AddLineBreak();
                //Additlems.Columns[7].Visible = false;

                //ktReport1.Print();
                //ktReport1.ShowPageSetupDialog();
                ktReport1.ShowPrintPreviewDialog();
                //Additlems.Columns[7].Visible = true;
            }
            catch (Exception p)
            {
                MessageBox.Show(p.Message);
            }
        }


        private void Prosale_Click(object sender, EventArgs e)
        {
            bunifuPages1.SelectedTab = tabPage2;
            Dashinfo.Text = "SALES";
        }

        private void Salldate_Click(object sender, EventArgs e)
        {
            if (Application.OpenForms.OfType<Pwait>().Count() == 1)
                Application.OpenForms.OfType<Pwait>().First().Close();
            Pwait mk = new Pwait();
            mk.Waitmesage.Text = "Filtering Dates\r\nPlease Wait...";
            mk.Show();
            new Thread(() =>
            {



                try
                {

                    MySqlConnection copa = new MySqlConnection(Connect.ConnectionString());
                    copa.Open();
                    MySqlCommand cmd1;
                    cmd1 = copa.CreateCommand();
                    cmd1.CommandText = "SELECT * FROM sales WHERE `DATE CREATED` BETWEEN '" + Fdate.Value.ToString("yyyy-MM-dd") + "' AND '" + Tdate.Value.ToString("yyyy-MM-dd") + "' ORDER BY `DATE CREATED` ASC  ";

                    MySqlDataAdapter Adptot = new MySqlDataAdapter(cmd1);
                    DataTable tbq = new DataTable();
                    Adptot.Fill(tbq);
                    Invoke((MethodInvoker)delegate {

                        if (Application.OpenForms.OfType<Pwait>().Count() == 1)
                            Application.OpenForms.OfType<Pwait>().First().Close();

                        Sgrid.DataSource = tbq;
                    });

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

        private void Sall_Click(object sender, EventArgs e)
        {
            if (Application.OpenForms.OfType<Pwait>().Count() == 1)
                Application.OpenForms.OfType<Pwait>().First().Close();
            Pwait mk = new Pwait();
            mk.Waitmesage.Text = "Filtering Dates\r\nPlease Wait...";
            mk.Show();
            new Thread(() =>
            {



                try
                {

                    MySqlConnection copa = new MySqlConnection(Connect.ConnectionString());
                    copa.Open();
                    MySqlCommand cmd1;
                    cmd1 = copa.CreateCommand();
                    cmd1.CommandText = "SELECT * FROM sales ORDER BY `DATE CREATED` ASC  ";

                    MySqlDataAdapter Adptot = new MySqlDataAdapter(cmd1);
                    DataTable tbq = new DataTable();
                    Adptot.Fill(tbq);
                    Invoke((MethodInvoker)delegate {

                        if (Application.OpenForms.OfType<Pwait>().Count() == 1)
                            Application.OpenForms.OfType<Pwait>().First().Close();

                        Sgrid.DataSource = tbq;
                    });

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

        private void Ssearch_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (Sgrid.DataSource == null)
                {
                    MessageBox.Show("Please Load Items");
                    //Btnuplcud.Visible = true;
                    return;
                }
            //`ID TYPE`, `ID NUMBER`
            (Sgrid.DataSource as DataTable).DefaultView.RowFilter = String.Format("  `SALESID` LIKE '%" + Ssearch.Text + "%' or  `PRODUCT NAME` LIKE '%" + Ssearch.Text + "%'");
                //    (Gridcus.DataSource as DataTable).DefaultView.RowFilter =
            }
            catch (Exception p)
            {
                MessageBox.Show(p.Message);
            }
        }

        private void Sexport_Click(object sender, EventArgs e)
        {
            Sgrid.SelectAll();

            DataObject copydata = Sgrid.GetClipboardContent();
            if (copydata != null)
            {
                Clipboard.SetDataObject(copydata);
                Microsoft.Office.Interop.Excel.Application xlapp = new Microsoft.Office.Interop.Excel.Application();
                xlapp.Visible = true;
                Microsoft.Office.Interop.Excel.Workbook xlwbook;
                Microsoft.Office.Interop.Excel.Worksheet xlsheet;

                object miseddata = System.Reflection.Missing.Value;
                xlwbook = xlapp.Workbooks.Add(miseddata);
                xlsheet = (Microsoft.Office.Interop.Excel.Worksheet)xlwbook.Worksheets.get_Item(1);
                Microsoft.Office.Interop.Excel.Range xlr = (Microsoft.Office.Interop.Excel.Range)xlsheet.Cells[1, 1];
                xlr.Select();
                xlsheet.PasteSpecial(xlr, Type.Missing, Type.Missing, Type.Missing, Type.Missing, Type.Missing, true);
            }
        }

        private void Ssum_Click(object sender, EventArgs e)
        {
            Double sum1 = 0;
            for (int i = 0; i < Sgrid.Rows.Count; i++)
            {
                sum1 += Convert.ToDouble(Sgrid.Rows[i].Cells[5].Value);

            }
            StTotals.Text = sum1.ToString();
            StTotals.Text = string.Format("{0:n}", double.Parse(StTotals.Text));
        }

        private void Proreport_Click(object sender, EventArgs e)
        {
            bunifuPages1.SelectedTab = tabPage1;
            Dashinfo.Text = "REPORTS";
        }

        private void Prodash_Click(object sender, EventArgs e)
        {
            bunifuPages1.SelectedTab = tabPage2;
            Dashinfo.Text = "DASHBOARD";
        }
        string mnt = "";

        private void Simage_Click(object sender, EventArgs e)
        {
            Form1 fs = new Form1();
            fs.ShowDialog();
        }

        private void Sqty_KeyPress(object sender, KeyPressEventArgs e)
        {
            try
            {

                if (!char.IsControl(e.KeyChar)
         && !char.IsDigit(e.KeyChar))
                {
                    e.Handled = true;
                }

            }
            catch (Exception param)
            {
                MessageBox.Show(param.Message);
            }
        }

        private void Sales_FormClosing(object sender, FormClosingEventArgs e)
        {
            try
            {
                    if (Program.pass=="ACTIVE")
                    {

                           
                        Application.Exit();

                    }
                    else
                    {
                        //MessageBox.Show("CLOSE ALL");
                    }

            }
            catch(Exception p)
            {
                MessageBox.Show(p.Message);
            }

            

            // Application.Exit();
        }

        private void Salesonly_Click(object sender, EventArgs e)
        {
            Edate.ResetText();
            mnt = Edate.Value.ToString("MMMM");



            try
            {
                double TOTAL = Convert.ToDouble(Bal.Text);
                if (TOTAL < 0)
                {
                    MessageBox.Show("Please check calculations", "WRONG CALCULATIONS", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;

                }
                if (Amtpaid.Text == "")
                {
                    MessageBox.Show("Please add amount paid", "ENTER AMOUNT PAID!", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (Stotal.Text == "0")
                {
                    MessageBox.Show("Please add at least 1 item", "ADD AN ITEM!", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

            }
            catch (Exception P)
            {
                //MessageBox.Show(P.Message);
                //Amtpaid.Text = "0";
            }


            // return;
            Amtpaid.Text = string.Format("{0:n}", double.Parse(Amtpaid.Text));




            //MessageBox.Show(mnt);
            //return;
            //  Print();
            //  return;

            //if (Lblcountattendees.Text == "0" || Lblcountattendees.Text == "0")
            //{
            //    MessageBox.Show("Please Add at least 1 attendee");
            //    return;
            //}


            try
            {

                new Thread(() =>
                {

                    Invoke((MethodInvoker)delegate {
                        if (Application.OpenForms.OfType<Pwait>().Count() == 1)
                            Application.OpenForms.OfType<Pwait>().First().Close();
                        Pwait Up = new Pwait();
                        Up.Waitmesage.Text = "Saving...\r\nPlease Wait...";
                        Up.Show();

                    });

                    try
                    {






                        string PNAME = "", QTY = "", UPRICE = "", TOTAL = "";
                        for (int row = 0; row < Salegrid2.Rows.Count; row++)
                        {

                            PNAME = Salegrid2.Rows[row].Cells[1].Value.ToString();

                            //REF = Attvgrid.Rows[row].Cells[2].Value.ToString();
                            QTY = Salegrid2.Rows[row].Cells[2].Value.ToString();
                            UPRICE = Salegrid2.Rows[row].Cells[3].Value.ToString();
                            TOTAL = Salegrid2.Rows[row].Cells[4].Value.ToString();


                            MySqlConnection con1 = new MySqlConnection(Connect.ConnectionString());
                            con1.Open();
                            MySqlCommand cmd;

                            cmd = con1.CreateCommand();
                            cmd.CommandText = "INSERT INTO `sales`(`SALESID`, `PRODUCT NAME`, `QUANTITY`,`UNIT PRICE`, `TOTAL`, `EMPLOYEE NAME`, `DATE CREATED`, `TIME`,month) VALUES" +
                                "(@a1,@a2, @a3,@a4,@a5, @a6,@a7,@a8,@a9)";

                            cmd.Parameters.AddWithValue("@a1", Saleid.Text);
                            cmd.Parameters.AddWithValue("@a2", PNAME);
                            cmd.Parameters.AddWithValue("@a3", QTY);
                            cmd.Parameters.AddWithValue("@a4", UPRICE);
                            cmd.Parameters.AddWithValue("@a5", TOTAL);
                            cmd.Parameters.AddWithValue("@a6", Emname.Text);
                            cmd.Parameters.AddWithValue("@a7", Edate.Value.ToString("yyyy-M-d"));
                            cmd.Parameters.AddWithValue("@a8", Edate.Value.ToString("hh:mm:ss"));
                            cmd.Parameters.AddWithValue("@a9", mnt);

                            //Invmonth.Text = Invdate.Value.ToString("MMMM");








                            cmd.ExecuteNonQuery();


                        }



                        String tot = "", idd = "", qty = "", ids = "";


                        for (int rows = 0; rows < Salegrid2.Rows.Count; rows++)
                        {
                            tot = Salegrid2.Rows[rows].Cells[7].Value.ToString();//QUANTITY SOLD
                            idd = Salegrid2.Rows[rows].Cells[8].Value.ToString();//TOTAL QUANTITY SOLD
                            qty = Salegrid2.Rows[rows].Cells[9].Value.ToString();// QUANTITY LEFT
                            ids = Salegrid2.Rows[rows].Cells[0].Value.ToString();// id
                                                                                 // MessageBox.Show(ids);



                            //   return;
                            MySqlConnection conQQs = new MySqlConnection(Connect.ConnectionString());
                            conQQs.Open();
                            MySqlCommand cmd2;
                            cmd2 = conQQs.CreateCommand();
                            cmd2.CommandText = "UPDATE inventory SET `QUANTITY LEFT`=@AA, `QUANTITY SOLD COST`=@BB,`QUANTITY SOLD`=@CC WHERE  `ID`  = '" + ids + "'";

                            cmd2.Parameters.AddWithValue("@AA", qty);
                            cmd2.Parameters.AddWithValue("@BB", idd);
                            cmd2.Parameters.AddWithValue("@CC", tot);



                           int lil = cmd2.ExecuteNonQuery();

                            if (lil > 0)
                            {
                                cmd2.CommandText = "SELECT ID, `PRODUCT CODE`, `PRODUCT NAME`, `DESCRIPTION`, `UNIT PRICE`, `QUANTITY LEFT`, `CATEGORY`, `LOCATION`, `SHILVE/BIN`,`QUANTITY SOLD`,`QUANTITY PURCHASED` FROM `inventory` ";
                                //`QUANTITY LEFT``QUANTITY SOLD``QUANTITY PURCHASED`
                                MySqlDataAdapter Adptot1 = new MySqlDataAdapter(cmd2);
                                DataTable tbq1 = new DataTable();
                                Adptot1.Fill(tbq1);
                                Invoke((MethodInvoker)delegate {
                                    if (Application.OpenForms.OfType<Pwait>().Count() == 1)
                                        Application.OpenForms.OfType<Pwait>().First().Close();
                                   // Salegrid2.DataSource = null;
                                    Salegrid1.DataSource = null;
                                   // Salegrid2.Rows.Clear();



                                    Salegrid1.DataSource = tbq1;
                                });
                            }
                            //try
                            //{

                            //}
                            //catch (Exception p)
                            //{
                            //    Invoke((MethodInvoker)delegate
                            //    {
                            //        if (Application.OpenForms.OfType<Pwait>().Count() == 1)
                            //            Application.OpenForms.OfType<Pwait>().First().Close();


                            //    });
                            //    MessageBox.Show(p.Message + "sales");
                            //}


                        }
                        Invoke((MethodInvoker)delegate
                        {
                            if (Application.OpenForms.OfType<Pwait>().Count() == 1)
                                Application.OpenForms.OfType<Pwait>().First().Close();

                            Messagebx kk = new Messagebx();
                            kk.ShowDialog();

                           // Print();

                            Salegrid2.DataSource = null;
                           // Salegrid1.DataSource = null;
                            Salegrid2.Rows.Clear();
                            Stotal.Text = "";
                            Amtpaid.Text = "";
                            comboBox2.Items.Clear();
                            Invengen();
                        });

                    }
                    catch (Exception p)
                    {
                        Invoke((MethodInvoker)delegate {
                            if (Application.OpenForms.OfType<Pwait>().Count() == 1)
                                Application.OpenForms.OfType<Pwait>().First().Close();
                        });
                        MessageBox.Show(p.Message + "sales");
                        return;
                    }



                }).Start();





            }
            catch (Exception p)
            {
                Invoke((MethodInvoker)delegate {

                    if (Application.OpenForms.OfType<Pwait>().Count() == 1)
                        Application.OpenForms.OfType<Pwait>().First().Close();

                });
                MessageBox.Show(p.Message);
            }

        }

        private void Amtpaid_KeyPress(object sender, KeyPressEventArgs e)
        {
            try
            {
                if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) &&
                    (e.KeyChar != '.') &&
                    (e.KeyChar != ','))
                {
                    e.Handled = true;
                }

            }
            catch (Exception p)
            {
                MessageBox.Show(p.Message);
            }
        }

        private void Btnclear_Click(object sender, EventArgs e)
        {
            Salesearch.Clear();
        }

        private void Spv_Click(object sender, EventArgs e)
        {

            Edate.ResetText();
            Print();
            //return;
        }

        private void Salesave_Click(object sender, EventArgs e)
        {


            Edate.ResetText();
            //Print2();
           //return;
            mnt  = Edate.Value.ToString("MMMM");
            //MessageBox.Show(mnt);
            //return;
            // return;

            //if (Lblcountattendees.Text == "0" || Lblcountattendees.Text == "0")
            //{
            //    MessageBox.Show("Please Add at least 1 attendee");
            //    return;
            //}


            try
            {

                try
                {
                    double TOTAL = Convert.ToDouble(Bal.Text);

                    if(TOTAL < 0)
                    {
                        MessageBox.Show("Please check calculations", "WRONG CALCULATIONS", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;

                    }
                    else if(Amtpaid.Text == "")
                    {
                        MessageBox.Show("Please add amount paid", "ENTER AMOUNT PAID!", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    if (Stotal.Text == "0")
                    {

                        MessageBox.Show("Please add at least 1 item", "ADD AN ITEM", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                   
                }
                catch (Exception P)
                {
                    MessageBox.Show(P.Message);
                    //Amtpaid.Text = "0";
                }


               // return;
            Amtpaid.Text = string.Format("{0:n}", double.Parse(Amtpaid.Text));


                new Thread(() =>
                {

                    Invoke((MethodInvoker)delegate {
                        if (Application.OpenForms.OfType<Pwait>().Count() == 1)
                            Application.OpenForms.OfType<Pwait>().First().Close();
                        Pwait Up = new Pwait();
                        Up.Waitmesage.Text = "Saving...\r\nPlease Wait...";
                        Up.Show();

                    });

                    try
                    {






                        string PNAME = "", QTY = "", UPRICE = "", TOTAL = "";
                        for (int row = 0; row < Salegrid2.Rows.Count; row++)
                        {

                            PNAME = Salegrid2.Rows[row].Cells[1].Value.ToString();

                            //REF = Attvgrid.Rows[row].Cells[2].Value.ToString();
                            QTY = Salegrid2.Rows[row].Cells[2].Value.ToString();
                            UPRICE = Salegrid2.Rows[row].Cells[3].Value.ToString();
                            TOTAL = Salegrid2.Rows[row].Cells[4].Value.ToString();


                            MySqlConnection con1 = new MySqlConnection(Connect.ConnectionString());
                            con1.Open();
                            MySqlCommand cmd;

                            cmd = con1.CreateCommand();
                            cmd.CommandText = "INSERT INTO `sales`(`SALESID`, `PRODUCT NAME`, `QUANTITY`,`UNIT PRICE`, `TOTAL`, `EMPLOYEE NAME`, `DATE CREATED`, `TIME`,month) VALUES" +
                                "(@a1,@a2, @a3,@a4,@a5, @a6,@a7,@a8,@a9)";

                            cmd.Parameters.AddWithValue("@a1", Saleid.Text);
                            cmd.Parameters.AddWithValue("@a2", PNAME);
                            cmd.Parameters.AddWithValue("@a3", QTY);
                            cmd.Parameters.AddWithValue("@a4", UPRICE);
                            cmd.Parameters.AddWithValue("@a5", TOTAL);
                            cmd.Parameters.AddWithValue("@a6", Emname.Text);
                            cmd.Parameters.AddWithValue("@a7", Edate.Value.ToString("yyyy-M-d"));
                            cmd.Parameters.AddWithValue("@a8", Edate.Value.ToString("hh:mm:ss"));
                            cmd.Parameters.AddWithValue("@a9", mnt);

                            //Invmonth.Text = Invdate.Value.ToString("MMMM");








                            cmd.ExecuteNonQuery();


                        }



                            String tot = "", idd = "", qty = "", ids = "";


                        for (int rows = 0; rows < Salegrid2.Rows.Count; rows++)
                        {
                            tot = Salegrid2.Rows[rows].Cells[7].Value.ToString();//QUANTITY SOLD
                            idd = Salegrid2.Rows[rows].Cells[8].Value.ToString();//TOTAL QUANTITY SOLD
                            qty = Salegrid2.Rows[rows].Cells[9].Value.ToString();// QUANTITY LEFT
                            ids = Salegrid2.Rows[rows].Cells[0].Value.ToString();// id
                       // MessageBox.Show(ids);
                              
                            
                            
                         //   return;
                            MySqlConnection conQQs = new MySqlConnection(Connect.ConnectionString());
                            conQQs.Open();
                            MySqlCommand cmd2;
                            cmd2 = conQQs.CreateCommand();
                            cmd2.CommandText = "UPDATE inventory SET `QUANTITY LEFT`=@AA, `QUANTITY SOLD COST`=@BB,`QUANTITY SOLD`=@CC WHERE  `ID`  = '" + ids + "'";
                           
                            cmd2.Parameters.AddWithValue("@AA", qty);
                            cmd2.Parameters.AddWithValue("@BB", idd);
                            cmd2.Parameters.AddWithValue("@CC", tot);



                            int lil = cmd2.ExecuteNonQuery();

                            if (lil > 0)
                            {
                                cmd2.CommandText = "SELECT ID, `PRODUCT CODE`, `PRODUCT NAME`, `DESCRIPTION`, `UNIT PRICE`, `QUANTITY LEFT`, `CATEGORY`, `LOCATION`, `SHILVE/BIN`,`QUANTITY SOLD`,`QUANTITY PURCHASED` FROM `inventory` ";
                                //`QUANTITY LEFT``QUANTITY SOLD``QUANTITY PURCHASED`
                                MySqlDataAdapter Adptot1 = new MySqlDataAdapter(cmd2);
                                DataTable tbq1 = new DataTable();
                                Adptot1.Fill(tbq1);
                                Invoke((MethodInvoker)delegate {
                                    if (Application.OpenForms.OfType<Pwait>().Count() == 1)
                                        Application.OpenForms.OfType<Pwait>().First().Close();
                                    // Salegrid2.DataSource = null;
                                    Salegrid1.DataSource = null;
                                    // Salegrid2.Rows.Clear();



                                    Salegrid1.DataSource = tbq1;
                                });
                            }


                            //try
                            //{

                            //}
                            //catch (Exception p)
                            //{
                            //    Invoke((MethodInvoker)delegate
                            //    {
                            //        if (Application.OpenForms.OfType<Pwait>().Count() == 1)
                            //            Application.OpenForms.OfType<Pwait>().First().Close();


                            //    });
                            //    MessageBox.Show(p.Message + "sales");
                            //}


                        }
                            Invoke((MethodInvoker)delegate
                            {
                                if (Application.OpenForms.OfType<Pwait>().Count() == 1)
                                    Application.OpenForms.OfType<Pwait>().First().Close();

                                Messagebx kk = new Messagebx();
                                kk.ShowDialog();

                                Print2();

                                Salegrid2.DataSource = null;
                               // Salegrid1.DataSource = null;
                                Salegrid2.Rows.Clear();
                                Bal.Text = "";
                                Amtpaid.Clear();
                                Stotal.Text = "";
                                comboBox2.Items.Clear();
                                Invengen();
                            });

                    }
                    catch (Exception p)
                    {
                        Invoke((MethodInvoker)delegate {
                            if (Application.OpenForms.OfType<Pwait>().Count() == 1)
                                Application.OpenForms.OfType<Pwait>().First().Close();
                        });
                        MessageBox.Show(p.Message + "sales");
                        return;
                    }



                }).Start();





            }
            catch (Exception p)
            {
                Invoke((MethodInvoker)delegate {

                    if (Application.OpenForms.OfType<Pwait>().Count() == 1)
                        Application.OpenForms.OfType<Pwait>().First().Close();

                });
                MessageBox.Show(p.Message);
            }



        }

        private void Salegrid2_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            string iddds = Salegrid1.CurrentRow.Cells[1].Value.ToString();
            
            DialogResult kk = MessageBox.Show("Are you sure you delete item name " + "'" + iddds + "'", "delete item from list", MessageBoxButtons.YesNo);

            if (kk == DialogResult.Yes)
            {

            
                try
            {


                klens = Salegrid2.CurrentRow.Cells[0].Value.ToString();
               // MessageBox.Show(klens);
                comboBox2.Items.Remove(klens);


                //if (e.ColumnIndex == Salegrid2.Columns["delete1"].Index && e.RowIndex >= 0)
                //{
                    Salegrid2.Rows.Remove(Salegrid2.Rows[e.RowIndex]);
                    //Replacegrid.Rows.Remove(Replacegrid.Rows[e.RowIndex]);

                    double sum = 0;

                    //{
                    //    sum += Convert.ToDouble(Salegrid2.Rows[i].Cells[4].Value);
                    //    //pum += Convert.ToDouble(Sumdata.Rows[i].Cells[1].Value);
                    //    //tum += Convert.ToDouble(dataGridView1.Rows[i].Cells[6].Value);
                    //}

                    for (int row = 0; row < Salegrid2.Rows.Count; row++)
                    {
                        sum += Convert.ToDouble(Salegrid2.Rows[row].Cells[4].Value);
                    }

                   // MessageBox.Show(sum.ToString());
                    // Stotal.Text = "";
                    Stotal.Text = sum.ToString();
                    Stotal.Text = string.Format("{0:n}", double.Parse(Stotal.Text));


                    //////Gtotal.Text = sum.ToString();
                    //////Evdiscount.Text = "0";

                    //////if (Evdiscount.Text == "")
                    //////{
                    //////    Evdiscount.Text = "0";
                    //////}
                    ////////Viewdisscount.Text = "Discount: " + Evdiscount.Text + "%";
                    ////////Gtotal.Text = sum.ToString();
                    ////////double totalprice = double.Parse(Gtotal.Text);
                    ////////double discount = double.Parse(Evdiscount.Text);
                    ////////double Gdiscount = 0.00;
                    //////////string final = "";
                    ////////// dou
                    ////////Gdiscount = totalprice - (totalprice * discount / 100);

                    ////////Vtprice.Text = Gdiscount.ToString();
                    //////////MessageBox.Show(sum.ToString());
                    ////////Vtprice.Text = string.Format("{0:n}", double.Parse(Vtprice.Text));
                    ////////Gtotal.Text = string.Format("{0:n}", double.Parse(Gtotal.Text));
                    ////////Txtamt.Text = "";
                    //////BtnEAdd.Enabled = true;
                    //////Evdiscount.Enabled = true;
                //}
            }
            catch (Exception P)
            {
                MessageBox.Show(P.Message);

            }

            }
            else
            {

            }
        }

        private void Salegrid2_RowsRemoved(object sender, DataGridViewRowsRemovedEventArgs e)
        {
            
        }

        double ttl = 0,TTTL=0;

        private void Sadd_Click(object sender, EventArgs e)
        {
           

           
            try
            {
                if (pid == "" || pname == "" || pqty == "")
                {
                    MessageBox.Show("Please select product first");
                    return;
                }
                else
                {



                    //  MessageBox.Show(id + "   " + pid + "   " + pname + "   " + Sqty.Text + "   ");
                    if (Sqty.Text == "")
                    {
                        MessageBox.Show("Please enter quantity");
                        return;
                    }
                    else
                    {


                        double TQUAN = Convert.ToDouble(Sqty.Text);
                        double PQUAN = Convert.ToDouble(uprice);
                        double NQUAN = Convert.ToDouble(pqty);
                        double QPURC = Convert.ToDouble(Qpts);
                        double QSOLD = Convert.ToDouble(Qsold);
                        if (NQUAN < TQUAN)
                        {
                            MessageBox.Show("QUANTITY CANNOT BE MORE THAN PREVIOUS QUANTITY");
                            Sqty.Clear();
                            return;
                        }
                        if (TQUAN < 1)
                        {
                            MessageBox.Show("please enter at leat 1 quantity");
                            Sqty.Clear();
                            return;
                        }

                        //SUB GET TOTAL QUANTITY SOLD(QUANTITLY SOLD * UNIT PRICE)
                        TTTL = PQUAN * TQUAN;

                        ////.1   get total QUANTITY SOLD which is prvious qty + new quantity.
                        ttl = TQUAN + QSOLD;////get total quantity sold.


                        //2.    subtract total previous quantity from quantity purchased to get quantity left.
                        double TTLS =  QPURC - ttl;//quantity left

                        //3. multiply the quantity sold by the unit price to get total quantity sold.
                        double sop = ttl * PQUAN;//total quantity sold

                        string ssa = sop.ToString();
                        ssa = string.Format("{0:n}", double.Parse(ssa));

                       // MessageBox.Show("quantity sold = " + ttl.ToString() + "  quantity left = " + TTLS.ToString() + "  total q sold = " + ssa.ToString());
                       // return;


                        //lunch = LUNCHP * NODAYS;
                        GTOTAL = TTTL.ToString();

                        GTOTAL = string.Format("{0:n}", double.Parse(GTOTAL));

                        if (!comboBox2.Items.Contains(id))
                        {
                            comboBox2.Items.Add(id);

                        }
                        else
                        {
                            MessageBox.Show("ITEM NAMED  " + pname + " has been selected u need to Delete if you want to make changes", "DUPLICATE ENTRY", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            Sqty.Clear();
                            return;
                        }
                        Salegrid2.Rows.Add(id, pname, Sqty.Text, uprice, GTOTAL, Saleid.Text, Qpts, ttl, ssa,TTLS);


                        Sqty.Clear();
                        id = "";
                        pid = "";
                        pname = "";
                        pqty = "";
                        uprice = "";
                        Salesearch.Clear();
                        Salesearch.Focus();
                        Itemname.Text = "";
                    }//second if ends here
                    Double sum = 0;
                    for (int i = 0; i < Salegrid2.Rows.Count; i++)
                    {
                        sum += Convert.ToDouble(Salegrid2.Rows[i].Cells[4].Value);
                        //pum += Convert.ToDouble(Sumdata.Rows[i].Cells[1].Value);
                        //tum += Convert.ToDouble(dataGridView1.Rows[i].Cells[6].Value);
                    }


                   // MessageBox.Show(sum.ToString());
                    // Stotal.Text = "";
                    Stotal.Text = sum.ToString();
                    gettt = sum.ToString();
                    gettt = string.Format("{0:n}", double.Parse(gettt));
                    Stotal.Text = string.Format("{0:n}", double.Parse(Stotal.Text));

                }// first if ends here
            }
            catch(Exception p)
            {
                MessageBox.Show(p.Message);
            }
        
    }
        string Qpts = "", Qsold = "";
        private void Salegrid1_Click(object sender, EventArgs e)
        {
                   
            
            try
            {
                id = Salegrid1.CurrentRow.Cells[0].Value.ToString();
                pid = Salegrid1.CurrentRow.Cells[1].Value.ToString();
                pname = Salegrid1.CurrentRow.Cells[2].Value.ToString();
                pqty = Salegrid1.CurrentRow.Cells[5].Value.ToString();
                uprice = Salegrid1.CurrentRow.Cells[4].Value.ToString();
                Itemname.Text = Salegrid1.CurrentRow.Cells[2].Value.ToString();
                //MessageBox.Show(id + "   " + pid + "   " + pname + "   " + pqty + "   ");
                Qsold = Salegrid1.CurrentRow.Cells[9].Value.ToString();
                Qpts = Salegrid1.CurrentRow.Cells[10].Value.ToString();
                Sqty.Focus();

                //Expuprecieve.Text = Expupgrid.CurrentRow.Cells[9].Value.ToString();
                //Expupissby.Text = Expupgrid.CurrentRow.Cells[10].Value.ToString();
                //Expupdate.Text = Expupgrid.CurrentRow.Cells[11].Value.ToString();
                //idssss = Expupgrid.CurrentRow.Cells[0].Value.ToString();
                //idssss = Expupgrid.CurrentRow.Cells[0].Value.ToString();
                //idssss = Expupgrid.CurrentRow.Cells[0].Value.ToString();
                //idssss = Expupgrid.CurrentRow.Cells[0].Value.ToString();
                //idssss = Expupgrid.CurrentRow.Cells[0].Value.ToString();
                //idssss = Expupgrid.CurrentRow.Cells[0].Value.ToString();
                //idssss = Expupgrid.CurrentRow.Cells[0].Value.ToString();
                //idssss = Expupgrid.CurrentRow.Cells[0].Value.ToString();
                //idssss = Expupgrid.CurrentRow.Cells[0].Value.ToString();
                //idssss = Expupgrid.CurrentRow.Cells[0].Value.ToString();


            }
            catch (Exception p)
            {
                MessageBox.Show(p.Message);
            }
        }
    }
}
