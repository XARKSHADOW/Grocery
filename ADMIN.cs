using Bunifu.Dataviz.WinForms;
using Bunifu.UI.WinForms;
using GSHOPYSYTEM.Properties;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace GSHOPYSYTEM
{
    public partial class ADMIN : Form
    {
        public ADMIN()
        {
            InitializeComponent();
           // Referesh();
           //Getmonths();
        }
        public void Invengen()
        {
            String dates = DateTime.Now.ToString("hhmmss");
            dates = dates.Substring(dates.Length - 3, 3);
            //MessageBox.Show(dates);

            int NUM2 = new Random().Next(0001, 99999);
            //int NUM3 = new Random().Next(0001, 9999);

            Txtivenpcode.Text = "INVENT" + NUM2 + "0" + dates;
            //MessageBox.Show(CIDS);
        }

        string jan = "", fab = "", mar = "", april = "", may = "", june = "", july = "", august = "", september = "", october = "", november = "", december = "";

        public void Getmonths()
        {
            //Invstotalgrid.DataSource = null;
            //Invstotalgrid.Rows.Clear();
           


            if (Application.OpenForms.OfType<Pwait>().Count() == 1)
                Application.OpenForms.OfType<Pwait>().First().Close();



            Pwait mk = new Pwait();
            mk.Show();
            new Thread(() =>
            {
                
                try
                {

                    MySqlConnection con1 = new MySqlConnection(Connect.ConnectionString());
                    con1.Open();
                    MySqlCommand cmd1;
                    cmd1 = con1.CreateCommand();
                    cmd1.CommandText = "SELECT SUM(REPLACE(TOTAL, ',', ''))  FROM sales where month = 'January'  ";
                
                    object count10 = cmd1.ExecuteScalar();
                    if (count10 != null)
                    {
                       

                        jan = count10.ToString();


                        if (jan == "")
                        {
                            jan = "0";
                        }
                        else
                        {

                            jan = string.Format("{0:n}", double.Parse(jan));
                        }

                      

                        Invoke((MethodInvoker)delegate
                        {
                            if (Application.OpenForms.OfType<Pwait>().Count() == 1)
                                Application.OpenForms.OfType<Pwait>().First().Close();

                        });

                    }
                    else
                    {
                        Invoke((MethodInvoker)delegate { jan = "0"; });

                    }

                    
                    cmd1.CommandText = "SELECT SUM(REPLACE(TOTAL, ',', '')) FROM sales where month = 'february'   ";
                    object count1 = cmd1.ExecuteScalar();
                    if (count1 != null)
                    {
                      
                        fab = count1.ToString();

                        if (fab == "")
                        {
                            fab = "0";
                        }
                        else
                        {
                            
                         fab = string.Format("{0:n}", double.Parse(fab)); 
                        }

                    }
                    else
                    {
                        Invoke((MethodInvoker)delegate { fab = "0"; });


                    }



                    //march
                    cmd1.CommandText = "SELECT SUM(REPLACE(TOTAL, ',', '')) FROM sales where month = 'march'   ";
                    object count2 = cmd1.ExecuteScalar();
                    if (count2 != null)
                    {
                       
                        mar = count2.ToString();

                        if (mar == "")
                        {
                            mar = "0";
                        }
                        else
                        {
                            mar = string.Format("{0:n}", double.Parse(mar));
                        }


                        Invoke((MethodInvoker)delegate
                        {
                            if (Application.OpenForms.OfType<Pwait>().Count() == 1)
                                Application.OpenForms.OfType<Pwait>().First().Close();

                        });

                    }
                    else
                    {
                        Invoke((MethodInvoker)delegate { mar = "0"; });


                    }

                  
                    //april

                    cmd1.CommandText = "SELECT SUM(REPLACE(TOTAL, ',', '')) FROM sales where month = 'april'   ";
                   
                    object count3 = cmd1.ExecuteScalar();
                    if (count3 != null)
                    {
                      

                        april = count3.ToString();

                        if (april == "")
                        {
                            april = "0";
                        }
                        else
                        {
                            april = string.Format("{0:n}", double.Parse(april));
                        }


                        Invoke((MethodInvoker)delegate
                        {
                            if (Application.OpenForms.OfType<Pwait>().Count() == 1)
                                Application.OpenForms.OfType<Pwait>().First().Close();

                        });

                    }
                    else
                    {
                        Invoke((MethodInvoker)delegate { april = "0"; });


                    }


                    //may
                    cmd1.CommandText = "SELECT SUM(REPLACE(TOTAL, ',', '')) FROM sales where month = 'may'   ";
                    
                    object count4 = cmd1.ExecuteScalar();
                    if (count4 != null)
                    {
                        may = count4.ToString();
                        if (may == "")
                        {
                            may = "0";
                        }
                        else
                        {
                            may = string.Format("{0:n}", double.Parse(may));
                        }


 
                        Invoke((MethodInvoker)delegate
                        {
                            if (Application.OpenForms.OfType<Pwait>().Count() == 1)
                                Application.OpenForms.OfType<Pwait>().First().Close();

                        });

                    }
                    else
                    {
                        Invoke((MethodInvoker)delegate { may = "0"; });


                    }

                    //june
                    cmd1.CommandText = "SELECT SUM(REPLACE(TOTAL, ',', '')) FROM sales where month = 'june'   ";
                   
                    object count5 = cmd1.ExecuteScalar();
                    if (count5 != null)
                    {
                       

                        june = count5.ToString();

                        if (june == "")
                        {
                            june = "0";
                        }
                        else
                        {
                            june = string.Format("{0:n}", double.Parse(june));
                        }


                        Invoke((MethodInvoker)delegate
                        {
                            if (Application.OpenForms.OfType<Pwait>().Count() == 1)
                                Application.OpenForms.OfType<Pwait>().First().Close();

                        });

                    }
                    else
                    {
                        Invoke((MethodInvoker)delegate { june = "0"; });


                    }


                    cmd1.CommandText = "SELECT SUM(REPLACE(TOTAL, ',', '')) FROM sales where month = 'july'   ";
                  
                    object count6 = cmd1.ExecuteScalar();
                    if (count6 != null)
                    {
                       

                        july = count6.ToString();

                        if (july == "")
                        {
                            july = "0";
                        }
                        else
                        {
                            july = string.Format("{0:n}", double.Parse(july));
                        }


                        Invoke((MethodInvoker)delegate
                        {
                            if (Application.OpenForms.OfType<Pwait>().Count() == 1)
                                Application.OpenForms.OfType<Pwait>().First().Close();

                        });

                    }
                    else
                    {
                        Invoke((MethodInvoker)delegate { july = "0"; });


                    }



                    //august
                    cmd1.CommandText = "SELECT SUM(REPLACE(TOTAL, ',', '')) FROM sales where month = 'august'   ";
                    
                    object count7 = cmd1.ExecuteScalar();
                    if (count7 != null)
                    {
                       

                        august = count7.ToString();

                        if (august == "")
                        {
                            august = "0";
                        }
                        else
                        {
                            august = string.Format("{0:n}", double.Parse(august));
                        }


                        Invoke((MethodInvoker)delegate
                        {
                            if (Application.OpenForms.OfType<Pwait>().Count() == 1)
                                Application.OpenForms.OfType<Pwait>().First().Close();

                        });

                    }
                    else
                    {
                        Invoke((MethodInvoker)delegate { august = "0"; });


                    }

                    cmd1.CommandText = "SELECT SUM(REPLACE(TOTAL, ',', '')) FROM sales where month = 'september'  ";
                   
                    object count8 = cmd1.ExecuteScalar();
                    if (count8 != null)
                    {
                       

                        september = count8.ToString();

                        if (september == "")
                        {
                            september = "0";
                        }
                        else
                        {
                            september = string.Format("{0:n}", double.Parse(september));
                        }


                        Invoke((MethodInvoker)delegate
                        {
                            if (Application.OpenForms.OfType<Pwait>().Count() == 1)
                                Application.OpenForms.OfType<Pwait>().First().Close();

                        });

                    }
                    else
                    {
                        Invoke((MethodInvoker)delegate { september = "0"; });


                    }



                    //october
                    cmd1.CommandText = "SELECT SUM(REPLACE(TOTAL, ',', '')) FROM sales where month = 'october'   ";
                   
                    object count9 = cmd1.ExecuteScalar();
                    if (count9 != null)
                    {
                   
                        october = count9.ToString();

                        if (october == "")
                        {
                            october = "0";
                        }
                        else
                        {
                            october = string.Format("{0:n}", double.Parse(october));
                        }


                        Invoke((MethodInvoker)delegate
                        {
                            if (Application.OpenForms.OfType<Pwait>().Count() == 1)
                                Application.OpenForms.OfType<Pwait>().First().Close();

                        });

                    }
                    else
                    {
                        Invoke((MethodInvoker)delegate { october = "0"; });


                    }

                    //november

                    cmd1.CommandText = "SELECT SUM(REPLACE(TOTAL, ',', '')) FROM sales where month = 'november'  ";
                   
                    object count11 = cmd1.ExecuteScalar();
                    if (count11 != null)
                    {
                       

                        november = count11.ToString();

                        if (november == "")
                        {
                            november = "0";
                        }
                        else
                        {
                            november = string.Format("{0:n}", double.Parse(november));
                        }



                        Invoke((MethodInvoker)delegate
                        {
                            if (Application.OpenForms.OfType<Pwait>().Count() == 1)
                                Application.OpenForms.OfType<Pwait>().First().Close();

                        });

                    }
                    else
                    {
                        Invoke((MethodInvoker)delegate { november = "0"; });


                    }


                    //december
                    cmd1.CommandText = "SELECT SUM(REPLACE(TOTAL, ',', '')) FROM sales where month = 'december'  ";
                    
                    object count12 = cmd1.ExecuteScalar();
                    if (count12 != null)
                    {
                       


                        december = count12.ToString();

                        if (december == "")
                        {
                            december = "0";
                        }
                        else
                        {
                            december = string.Format("{0:n}", double.Parse(december));
                        }


                        Invoke((MethodInvoker)delegate
                        {
                            if (Application.OpenForms.OfType<Pwait>().Count() == 1)
                                Application.OpenForms.OfType<Pwait>().First().Close();

                        });

                    }
                    else
                    {
                        Invoke((MethodInvoker)delegate { december = "0"; });


                    }


                  
                    Invoke((MethodInvoker)delegate
                    {
                        Vingrid.DataSource = null;
                        Vingrid.Rows.Clear();
                        chart3.Series["Years"].Points.Clear();
                        chart3.ChartAreas["ChartArea1"].AxisX.Interval = 1;
                        try
                        {

                        chart3.Series["Years"].Points.AddXY("JAN", jan);
                        chart3.Series["Years"].Points.AddXY("FEB", fab);
                        chart3.Series["Years"].Points.AddXY("MAR", mar);
                        chart3.Series["Years"].Points.AddXY("APRIL", april);
                        chart3.Series["Years"].Points.AddXY("MAY", may);
                        chart3.Series["Years"].Points.AddXY("JUNE", june);
                        chart3.Series["Years"].Points.AddXY("JULY", july);
                        chart3.Series["Years"].Points.AddXY("AUGUST", august);
                        chart3.Series["Years"].Points.AddXY("SEPTEMBER", september);
                        chart3.Series["Years"].Points.AddXY("OCTOBER", october);
                        chart3.Series["Years"].Points.AddXY("NOVEMBER", november);
                        chart3.Series["Years"].Points.AddXY("DECEMBER", december);



                        Vingrid.Rows.Add("JAN ", jan);
                        Vingrid.Rows.Add("FEB ", fab);
                        Vingrid.Rows.Add("MAR ", mar);
                        Vingrid.Rows.Add("APRIL ", april);
                        Vingrid.Rows.Add("MAY ", may);
                        Vingrid.Rows.Add("JUNE ", june);
                        Vingrid.Rows.Add("JULY ", july);
                        Vingrid.Rows.Add("AUGUST ", august);
                        Vingrid.Rows.Add("SEPTEMBER ", september);
                        Vingrid.Rows.Add("OCTOBER ", october);
                        Vingrid.Rows.Add("NOVEMBER ", november);
                        Vingrid.Rows.Add("DECEMBER ", december);
                        }
                        catch(Exception p)
                        {
                            MessageBox.Show(p.Message,"charts");
                        }
                        if (Application.OpenForms.OfType<Pwait>().Count() == 1)
                            Application.OpenForms.OfType<Pwait>().First().Close();



                    });


                    //MessageBox.Show(jan + " " + fab + " " + mar + " " + april + " " + may + " " + june
                    //        + " " + july + " " + august + " " + september + " " + october + " " + november + " " + december);



                }
                catch (Exception p)
                {
                    Invoke((MethodInvoker)delegate
                    {
                        if (Application.OpenForms.OfType<Pwait>().Count() == 1)
                            Application.OpenForms.OfType<Pwait>().First().Close();




                    });
                    MessageBox.Show(p.Message,"wol",MessageBoxButtons.OK,MessageBoxIcon.Information);
                }


            }).Start();
        }





        void RenderChart1()
        {
            //try
            //{
               
            //    //Bunifu.Dataviz.WinForms.BunifuDatavizAdvanced.Canvas canvas = new Bunifu.Dataviz.Canvas();
            //    //Bunifu.Dataviz.WinForms.BunifuDatavizAdvanced.Canvas;
            //    BunifuDatavizAdvanced.Canvas canvas = new BunifuDatavizAdvanced.Canvas();
            //    BunifuDatavizAdvanced.DataPoint dataPoint = new BunifuDatavizAdvanced.DataPoint(BunifuDatavizAdvanced._type.Bunifu_doughnut);

            //        //MessageBox.Show(quan.ToString());
            //    dataPoint.addLabely("total inventorry", quan);
            //    dataPoint.addLabely("sfa", 555);
            //    //dataPoint.addLabely("adsasdas", 552);
            //    //dataPoint.addLabely("fasfa", 55);
            //    //dataPoint.addLabely("asfasf", 196);
            //    //dataPoint.addLabely("sdsads", 255);
            //    //dataPoint.addLabely("asdasd", 255);
            //    //dataPoint.addLabely("asdasdas", 98);
            //    //dataPoint.addLabely("dsadda", 55);
            //    //dataPoint.addLabely("asfasf", 525);
            //    //dataPoint.addLabely("sdasdada", 196);
            //    //dataPoint.addLabely("asdasd", 525);
            //    canvas.addData(dataPoint);
            //    Chart1.Render(canvas);
            //    //timer1.Stop();
            //}
            //catch (Exception p)
            //{
            //    MessageBox.Show(p.Message);
            //}


        }
        string Tinven = "";int quan = 0;

        public void expiry()
        {

            new Thread(() =>
            {


            try
            {
                    if(Inexmonths.Text == "")
                    {
                        Invoke((MethodInvoker)delegate { 
                        
                        Inexmonths.Text = "3";
                        
                        });


                    }



                    
                    
                    Invoke((MethodInvoker)delegate {
                    M2date.ResetText();
                    M1date.ResetText();

                   int  uprice = int.Parse(Inexmonths.Text);




                    M2date.Value = M2date.Value.AddMonths(uprice);
                    
                    
                    
                    });

                    //MessageBox.Show(M1date.ToString());



            MySqlConnection con1 = new MySqlConnection(Connect.ConnectionString());
            con1.Open();
            MySqlCommand cmd1;
            cmd1 = con1.CreateCommand();
            cmd1.CommandText = "SELECT `PRODUCT NAME`,  `PRODUCTION DATE`, `BEST BEFORE`,`QUANTITY PURCHASED` FROM inventory  WHERE   `BEST BEFORE` BETWEEN '" + M1date.Value.ToString("yyyy-MM-dd") + "' AND '" + M2date.Value.ToString("yyyy-MM-dd") + "' ORDER BY `Time` ASC ";

            object count9 = cmd1.ExecuteScalar();
            if (count9 != null)
            {

                MySqlDataAdapter Adptot = new MySqlDataAdapter(cmd1);
                DataTable tbq = new DataTable();
                Adptot.Fill(tbq);
                Invoke((MethodInvoker)delegate { Expirygrid.DataSource = tbq; });



            }
            else
            {
                Invoke((MethodInvoker)delegate { Expirygrid.DataSource = null; });
            }

            }
            catch(Exception p)
            {
                MessageBox.Show(p.Message);
            }

            }).Start();


        }




        public void Referesh()
        {
            //DateTimePicker dates;
            //dates = dates.AddMonths(1);
            //DateTime dates;
            // DateTime dateTime = dateTime.AddMonths(1);

            //  return;
            expiry();
            //return;
            if (Application.OpenForms.OfType<Pwait>().Count() == 1)
                Application.OpenForms.OfType<Pwait>().First().Close();



            Pwait mk = new Pwait();
            mk.Show();

            //MessageBox.Show(lgids);

            new Thread(() =>
            {
                //Thread.Sleep(1000);



                try
                {

                    MySqlConnection con1 = new MySqlConnection(Connect.ConnectionString());
                    con1.Open();
                    MySqlCommand cmd1;
                    cmd1 = con1.CreateCommand();
                    cmd1.CommandText = "SELECT COUNT(*) FROM inventory ";

                    object count1 = cmd1.ExecuteScalar();
                    if (count1 != null)
                    {
                   

                        Tinven = count1.ToString();
                        quan = int.Parse(Tinven);
                     
                       
                    }
                    else 
                    {
                        quan = 0;

                    }


                  

                    cmd1.CommandText = "SELECT `PRODUCT NAME`, `QUANTITY LEFT`, `UNIT PRICE`, `TOTAL`, `CATEGORY` FROM inventory where `QUANTITY LEFT` < '" + Lesstext.Text + "' ";

                    object count8 = cmd1.ExecuteScalar();
                    if (count8 != null)
                    {
                       
                        MySqlDataAdapter Adptot = new MySqlDataAdapter(cmd1);
                        DataTable tbq = new DataTable();
                        Adptot.Fill(tbq);
                        Invoke((MethodInvoker)delegate { Qlessgrid.DataSource = tbq; });

                    }
                    else
                    {
                        
                    }
                   
                   
                    cmd1.CommandText = "SELECT SUM(REPLACE(TOTAL, ',', '')) as result FROM sales";
                  
                    object count10 = cmd1.ExecuteScalar();
                    if (count10 != null)
                    {
                       
                        Invoke((MethodInvoker)delegate { Vtotal.Text = count10.ToString();  });



                        if(Vtotal.Text == "")
                        {
                            Invoke((MethodInvoker)delegate
                            {
                               

                            Vtotal.Text = "TOTAL SALES COST \r\n  GHC₵ 0.00";

                            });
                        }
                        else
                        {

                        Invoke((MethodInvoker)delegate { Vtotal.Text = "TOTAL SALES COST \r\n  GHC₵ " + string.Format("{0:n}", double.Parse(Vtotal.Text)); });
                        }





                    }
                    else
                    {
                        Invoke((MethodInvoker)delegate
                        {


                            Vtotal.Text = "TOTAL SALES COST \r\n  GHC₵ 0.00";

                        });
                    }
                   
                    Invoke((MethodInvoker)delegate
                    {




                        if (Application.OpenForms.OfType<Pwait>().Count() == 1)
                            Application.OpenForms.OfType<Pwait>().First().Close();


                    });




                    Invoke((MethodInvoker)delegate
                    {

                    Grpanel.Controls.Clear();
                    });

                    cmd1.CommandText = "SELECT `PRODUCT NAME`,  `TOTAL PRICE`,`DATE`,QUANTITY FROM invrecievd where date = '" + Edate.Value.ToString("yyyy-MM-dd") + "' ORDER BY `date` DESC ";


                    MySqlDataReader Adpto;
                    Adpto = cmd1.ExecuteReader();

                    while (Adpto.Read())
                    {


                        bunifuPanel1 = new Bunifu.UI.WinForms.BunifuPanel();
                        bunifuPanel1.BackgroundColor = System.Drawing.Color.White;
                        bunifuPanel1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
                        bunifuPanel1.BorderColor = System.Drawing.Color.Transparent;
                        bunifuPanel1.BorderRadius = 10;
                        bunifuPanel1.BorderThickness = 3;
                        bunifuTransition1.SetDecoration(this.bunifuPanel1, Bunifu.UI.WinForms.BunifuTransition.DecorationType.None);
                        bunifuPanel1.Location = new System.Drawing.Point(3, 3);
                        bunifuPanel1.Name = "bunifuPanel1";
                        bunifuPanel1.ShowBorders = true;
                        bunifuPanel1.Size = new System.Drawing.Size(299, 120);
                        bunifuPanel1.TabIndex = 0;



                        
                        Label downlabel = new Label();
                        downlabel.Text = "Stock Recieved Today  " + Adpto["QUANTITY"].ToString() + " PCS";
                         //downlabel.Dock = System.Windows.Forms.DockStyle.Top;
                        downlabel.Font = new System.Drawing.Font("Segoe UI", 12.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
                        downlabel.ForeColor = Color.FromArgb(92, 122, 89);
                        //downlabel.Name = "downlabel";
                        downlabel.Location = new Point(5, 5);
                        downlabel.Size = new System.Drawing.Size(282, 25);
                        downlabel.TabIndex = 1;
                        downlabel.BackColor = Color.FromArgb(255, 255, 255);
                        downlabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
                        downlabel.ForeColor = Color.DimGray;

                        BunifuPictureBox bunifuPictureBox1 = new Bunifu.UI.WinForms.BunifuPictureBox();
                        // bunifuPictureBox1 = new Bunifu.UI.WinForms.BunifuPictureBox();
                        bunifuPictureBox1.AllowFocused = false;
                        bunifuPictureBox1.AutoSizeHeight = true;
                        bunifuPictureBox1.BackColor = Color.FromArgb(255, 255, 255);
                        bunifuPictureBox1.BorderRadius = 33;
                        // bunifuPictureBox1.Dock = System.Windows.Forms.DockStyle.Left;
                        bunifuPictureBox1.Image = Properties.Resources.Warehouse;
                        bunifuPictureBox1.IsCircle = false;
                        bunifuPictureBox1.Location = new System.Drawing.Point(15, 34);
                        bunifuPictureBox1.Name = "bunifuPictureBox1";
                        bunifuPictureBox1.Size = new System.Drawing.Size(49, 49);
                        bunifuPictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
                        bunifuPictureBox1.TabIndex = 0;
                        bunifuPictureBox1.TabStop = false;
                        bunifuPictureBox1.Type = Bunifu.UI.WinForms.BunifuPictureBox.Types.Circle;



                        Label amt = new Label
                        {
                            BackColor = System.Drawing.Color.White,
                            Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0))),
                            Location = new System.Drawing.Point(85, 89),
                            Size = new System.Drawing.Size(181, 21),
                            Text = "GHC₵ " + Adpto["TOTAL PRICE"].ToString(),
                            ForeColor = Color.DimGray

                        };


                        Label times = new Label
                        {
                            BackColor = System.Drawing.Color.White,
                            Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0))),
                            ForeColor = Color.DarkGray,
                            Location = new System.Drawing.Point(13, 92),
                            Size = new System.Drawing.Size(63, 16),
                            Text = Adpto["DATE"].ToString(),
                            //ForeColor = Color.DimGray
                        };



                        Label six = new Label
                        {
                            BackColor = System.Drawing.Color.White,
                            Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0))),
                            Location = new System.Drawing.Point(90, 44),
                            Size = new System.Drawing.Size(195, 45),
                            Text = Adpto["PRODUCT NAME"].ToString(),
                            ForeColor = Color.DimGray
                        };


                        Invoke((MethodInvoker)delegate
                        {
                        bunifuPanel1.Controls.Add(six);
                            bunifuPanel1.Controls.Add(downlabel);
                            //bunifuPanel1.Controls.Add(amt);
                            bunifuPanel1.Controls.Add(bunifuPictureBox1);
                        bunifuPanel1.Controls.Add(times);
                        bunifuPanel1.Controls.Add(amt);



                            Grpanel.Controls.Add(bunifuPanel1);
                        });





                    }
                    Adpto.Close();




                   


                }
                catch (Exception p)
                {
                    MessageBox.Show(p.Message);
                }

            }).Start();

        }
        private void Invadnew_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Inventorytitle.Text = "ADD NEW INVENTORY";
            bunifuPages7.SelectedTab = tabPage27;
            Invengen();
        }

        private void linkLabel3_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Inventorytitle.Text = "UPDATE  INVENTORY";
            bunifuPages7.SelectedTab = tabPage28;
        }

        private void linkLabel2_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Inventorytitle.Text = " RECIEVE ITEM";
            bunifuPages7.SelectedTab = tabPage57;
        }

        private void Ivrefcat_Click(object sender, EventArgs e)
        {

            Catload.Visible = true;
            new Thread(() =>
            {
                //Thread.Sleep(1000);

                Invoke((MethodInvoker)delegate
                {


                });

                try
                {
                    MySqlConnection copas = new MySqlConnection(Connect.ConnectionString());
                    copas.Open();
                    MySqlCommand cmd11;
                    cmd11 = copas.CreateCommand();
                    cmd11.CommandText = "SELECT  `category` FROM `inventorycat`";
                    MySqlDataAdapter Adptot1 = new MySqlDataAdapter(cmd11);
                    DataTable tbq1 = new DataTable();
                    Adptot1.Fill(tbq1);
                    Invoke((MethodInvoker)delegate
                    {
                        if (Application.OpenForms.OfType<Pwait>().Count() == 1)
                            Application.OpenForms.OfType<Pwait>().First().Close();
                        Txtivencats.DataSource = tbq1;
                        Txtivencats.DisplayMember = "category";
                        Txtivencats.Text = "";
                        Catload.Visible = false;
                    });
                    //Bkgrid1.DataSource = tbq;
                    //MessageBox.Show("Refresh successfully");
                }
                catch (Exception p)
                {
                    Catload.Visible = true;

                    MessageBox.Show(p.Message);
                }
            }).Start();
        }

        private void Prodash_Click(object sender, EventArgs e)
        {
            bunifuPages1.SelectedTab = tabPage1;
            Dashinfo.Text = "DASHBOARD";
            Referesh();
            Getmonths();
        }

        private void Proinvent_Click(object sender, EventArgs e)
        {
            Dashinfo.Text = "INVENTORY";
            bunifuPages1.SelectedTab = tabPage3;
            Invengen();
        }

        private void Btnvenlocrf_Click(object sender, EventArgs e)
        {
            Locload.Visible = true;
            new Thread(() =>
            {
                //Thread.Sleep(1000);




                try
                {
                    MySqlConnection copas = new MySqlConnection(Connect.ConnectionString());
                    copas.Open();
                    MySqlCommand cmd11;
                    cmd11 = copas.CreateCommand();
                    cmd11.CommandText = "SELECT  `location` FROM `inventoryloc`";
                    MySqlDataAdapter Adptot1 = new MySqlDataAdapter(cmd11);
                    DataTable tbq1 = new DataTable();
                    Adptot1.Fill(tbq1);
                    Invoke((MethodInvoker)delegate {
                        if (Application.OpenForms.OfType<Pwait>().Count() == 1)
                            Application.OpenForms.OfType<Pwait>().First().Close();

                        Txtvenloc.DataSource = tbq1;
                        Txtvenloc.DisplayMember = "location";
                        Txtvenloc.Text = "";
                        Locload.Visible = false;
                    });
                    //Bkgrid1.DataSource = tbq;
                    //  MessageBox.Show("Refresh successfully");
                }
                catch (Exception p)
                {

                    Locload.Visible = false;

                    MessageBox.Show(p.Message);
                }
            }).Start();
        }

        private void Btnvenbinrf_Click(object sender, EventArgs e)
        {

            Sheload.Visible = true;

            new Thread(() =>
            {
                //Thread.Sleep(1000);


                //Invoke((MethodInvoker)delegate
                //{
                //    if (Application.OpenForms.OfType<Pwait>().Count() == 1)
                //        Application.OpenForms.OfType<Pwait>().First().Close();
                //    Pwait Up = new Pwait();
                //    Up.Waitmesage.Text = "Updating...\r\nPlease Wait...";
                //    Up.Show();

                //});


                try
                {
                    MySqlConnection copas = new MySqlConnection(Connect.ConnectionString());
                    copas.Open();
                    MySqlCommand cmd11;
                    cmd11 = copas.CreateCommand();
                    cmd11.CommandText = "SELECT  `SHELVE/BIN` FROM `inventorybin`";
                    MySqlDataAdapter Adptot1 = new MySqlDataAdapter(cmd11);
                    DataTable tbq1 = new DataTable();
                    Adptot1.Fill(tbq1);
                    Invoke((MethodInvoker)delegate {
                        Txtivenbins.DataSource = tbq1;
                        Txtivenbins.DisplayMember = "SHELVE/BIN";
                        Txtivenbins.Text = "";

                        Sheload.Visible = false;
                    });
                    //Bkgrid1.DataSource = tbq;
                    // MessageBox.Show("Refresh successfully");
                }
                catch (Exception p)
                {
                    Sheload.Visible = false;
                    MessageBox.Show(p.Message);
                }
            }).Start();
        }

        private void Btninventsave_Click(object sender, EventArgs e)
        {
            if (Txtivenpname.Text == "")
            {
                MessageBox.Show("please enter product name", "Empty field required", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Txtivenpname.Focus();
                return;
            }

            if (Txtivenpcode.Text == "")
            {
                MessageBox.Show("please enter product code", "Empty field required", MessageBoxButtons.OK, MessageBoxIcon.Information);
                // Emstid.Focus();
                return;
            }
            else if (Txteventiquan.Text == "" || Txteventiquan.Text == "0")
            {
                MessageBox.Show("please enter initial quantity", "Empty field required", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Txteventiquan.Focus();
                return;
            }
            try
            {
                int.Parse(Txteventiquan.Text);
                Double.Parse(Txtivenamount.Text);
            }
            catch (Exception p)
            {
                MessageBox.Show(p.Message);
                return;
            }
            if (Txtivenamount.Text == "")
            {
                MessageBox.Show("please enter unit price ", "Empty field required", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Txtivenamount.Focus();
                return;
            }
            if (Txtivencats.Text == null || Txtivencats.Text == "")
            {
                MessageBox.Show("please select product category", "Empty field required", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Txtivencats.Focus();
                return;
            }
            if (Txtvenloc.Text == null || Txtvenloc.Text == "")
            {
                MessageBox.Show("please select product location", "Empty field required", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Txtvenloc.Focus();
                return;
            }
            if (Txtivenbins.Text == null || Txtivenbins.Text == "")
            {
                MessageBox.Show("please select product selve number", "Empty field required", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Txtivenbins.Focus();
                return;
            }
            if (Txtinvendes.Text == "")
            {
                MessageBox.Show("please enter description", "Empty field required", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Txtinvendes.Focus();
                return;
            }
            try
            {
                int CDAYS;
                DateTime d1 = Invenpdate.Value;
                DateTime d2 = Invenbbdate.Value;

                TimeSpan t = d2 - d1;

                double days = t.TotalDays;
                int day = Convert.ToInt32(days);
               CDAYS = day;

                if (CDAYS < 1 || d1 == d2)
                {
                    //MessageBox.Show("Best Before date can never be greater than or Equals to Production date");
                    //Invenpdate.ResetText();
                    //Invenbbdate.ResetText();
                    //return;

                    Invenbbdate.Value = Invenbbdate.Value.AddYears(1);
                   // MessageBox.Show(Invenbbdate.Text);
                    //return;
                }


              
            }
            catch (Exception p)
            {
               
                //return;
            }

            Txtivenamount.Text = string.Format("{0:n}", double.Parse(Txtivenamount.Text));

            Double uprice = 0, quan = 0, cal = 0;
            string price = "";
            int Amtleft = 0, Amtsold = 0;

            Amtleft = int.Parse(Txteventiquan.Text);
            //Amtsold = int.Parse(Txteventiquan.Text);
            quan = double.Parse(Txteventiquan.Text);
            if(quan<1)
            {
                MessageBox.Show("Please Add at least 1 quantity!");
                Txteventiquan.Clear();
                return;
            }
            else
            {

            uprice = double.Parse(Txtivenamount.Text);
            //int.Parse(Attnofdays.Text);

            cal = quan * uprice;
            price = cal.ToString();
            price = string.Format("{0:n}", double.Parse(price));
            //MessageBox.Show(price);
            }

             //return;
            Edate.ResetText();
            //Txtdate.ResetText();


            new Thread(() =>
            {
                //Thread.Sleep(1000);


                Invoke((MethodInvoker)delegate
                {
                    if (Application.OpenForms.OfType<Pwait>().Count() == 1)
                        Application.OpenForms.OfType<Pwait>().First().Close();
                    Pwait Up = new Pwait();
                    Up.Waitmesage.Text = "Saving...\r\nPlease Wait...";
                    Up.Show();

                });

                try
                {

                    String ZERO = "0.00";

                    MySqlConnection copa = new MySqlConnection(Connect.ConnectionString());
                    copa.Open();
                    MySqlCommand cmd1;
                    cmd1 = copa.CreateCommand();
                    cmd1.CommandText = "INSERT INTO `inventory`(`PRODUCT NAME`, `PRODUCT CODE`,`DESCRIPTION`," +
                        " `QUANTITY PURCHASED`, `UNIT PRICE`,`TOTAL`,`QUANTITY SOLD`,`QUANTITY SOLD COST`, `QUANTITY LEFT`, `CATEGORY`, `LOCATION`, `SHILVE/BIN`,`PRODUCTION DATE`, `BEST BEFORE`," +
                        "  `EMPLOYEE NAME`, `DATE`, `TIME`) VALUES" +
                        "(@ax, @axl,@DES,@bxS,@bx,@TOTAL,@as,@TS,@al, @cx,@dd,@axs,@PR,@EX,@abc, @abd,@abe)";

                    cmd1.Parameters.AddWithValue("@ax", Txtivenpname.Text);
                    cmd1.Parameters.AddWithValue("@axl", Txtivenpcode.Text);
                    cmd1.Parameters.AddWithValue("@bxS", Txteventiquan.Text);
                    cmd1.Parameters.AddWithValue("@bx", Txtivenamount.Text);
                    cmd1.Parameters.AddWithValue("@as", Amtsold);
                    cmd1.Parameters.AddWithValue("@TS", ZERO);
                    cmd1.Parameters.AddWithValue("@al", Amtleft);
                    cmd1.Parameters.AddWithValue("@TOTAL", price);
                    Invoke((MethodInvoker)delegate {

                        cmd1.Parameters.AddWithValue("@cx", Txtivencats.Text);
                        cmd1.Parameters.AddWithValue("@dd", Txtvenloc.Text);
                        cmd1.Parameters.AddWithValue("@axs", Txtivenbins.Text);//

                    });

                    cmd1.Parameters.AddWithValue("@DES", Txtinvendes.Text);
                    cmd1.Parameters.AddWithValue("@abc", Emname.Text);
                    cmd1.Parameters.AddWithValue("@abd", Edate.Value.ToString("yyyy-MM-dd"));
                    cmd1.Parameters.AddWithValue("@PR", Invenpdate.Value.ToString("yyyy-MM-dd"));
                    cmd1.Parameters.AddWithValue("@EX", Invenbbdate.Value.ToString("yyyy-MM-dd"));
                    cmd1.Parameters.AddWithValue("@abe", Edate.Value.ToString("hh:mm:ss"));
                    //cmd1.Parameters.AddWithValue("@abf", Emaddress.Text);
                    //cmd1.Parameters.AddWithValue("@abg", EmaccessL.Text); //
                    //cmd1.Parameters.AddWithValue("@abh", Txttownship.Text);
                    //cmd1.Parameters.AddWithValue("@abi", Txthousenumber.Text);
                    //cmd1.Parameters.AddWithValue("@abj", Txtpersonalc1.Text);
                    //cmd1.Parameters.AddWithValue("@abk", Txtpersonalc2.Text);
                    //cmd1.Parameters.AddWithValue("@abl", Txttemail.Text);
                    //cmd1.Parameters.AddWithValue("@abm", Txtnkname.Text);//
                    //cmd1.Parameters.AddWithValue("@abn", Txtnkaddress.Text);
                    //cmd1.Parameters.AddWithValue("@abo", Txtnkemail.Text);
                    //cmd1.Parameters.AddWithValue("@abp", Txtnkcontact.Text);
                    //cmd1.Parameters.AddWithValue("@abq", Txtnkplacework.Text);
                    //cmd1.Parameters.AddWithValue("@abs", Doctorid.Text);
                    //cmd1.Parameters.AddWithValue("@abr", Txtdate.Value);


                    int klen = cmd1.ExecuteNonQuery();


                    if (klen > 0)
                    {
                        string TITLE = Dashinfo.Text + " / " + Inventorytitle.Text;
                        string desc = "ADDED NEW INVENTORY NAMED  \r\n '" + Txtivenpname.Text + "' WITH PRODUCT CODE \r\n '" + Txtivenpcode.Text + "'  ";
                        // MessageBox.Show("dones");
                        //MySqlConnection copa = new MySqlConnection(Connect.ConnectionString());
                        //copa.Open();
                        //MySqlCommand cmd1;
                        // cmd1 = copa.CreateCommand();
                        cmd1.CommandText = "INSERT INTO `tracktrace`(`TITTLE`, `DESCRIPTION`, `EMPLOYEE NAME`, `DATE`, `TIME`) VALUES" +
                            "(@ax2,@ax1, @cx1,@ddS,@axs1)";

                        cmd1.Parameters.AddWithValue("@ax2", TITLE);
                        cmd1.Parameters.AddWithValue("@ax1", desc);
                        cmd1.Parameters.AddWithValue("@cx1", Emname.Text);
                        cmd1.Parameters.AddWithValue("@ddS", Edate.Value.ToString("yyyy-M-d"));
                        cmd1.Parameters.AddWithValue("@axs1", Edate.Value.ToString("hh:mm:ss"));

                        int cks = cmd1.ExecuteNonQuery();



                        if (cks > 0)
                        {

                            cmd1.CommandText = "SELECT * FROM inventory ";
                            ////    // cmds.CommandText = "SELECT * FROM employee WHERE CONCAT(Employee_ID, FULL_NAME) LIKE '%" + valuess + "%'";


                            MySqlDataAdapter Adptot = new MySqlDataAdapter(cmd1);
                            DataTable tbq = new DataTable();
                            Adptot.Fill(tbq);

                            Invoke((MethodInvoker)delegate {
                                if (Application.OpenForms.OfType<Pwait>().Count() == 1)
                                    Application.OpenForms.OfType<Pwait>().First().Close();

                                Inventgrid.DataSource = tbq;

                                Messagebx kk = new Messagebx();
                                kk.ShowDialog();
                                Txtivenpname.Clear();
                                Txtivenpcode.Clear();
                                Txteventiquan.Clear();
                                Txtivenamount.Clear();
                                Txtivencats.Text = null;
                                Txtvenloc.Text = null;
                                Txtivenbins.Text = null;
                                Txtinvendes.Clear();
                                TxtIvenrfrom.Clear();
                                Invenpdate.ResetText();
                                Invenbbdate.ResetText();
                                Invengen();
                            });
                            price = "";
                        }


                    }



                    // MessageBox.Show("Saved Successfully", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);




                    //Txttitle.Text = null;
                    //Txttfname.Clear();
                    //TxttMname.Clear();






                    //Txtnkemail.Clear();
                    //Txtnkname.Clear();
                    //Txtnkplacework.Clear();

                    //Txtdate.ResetText();

                    //Autogen();

                }
                catch (Exception S)
                {
                    Invoke((MethodInvoker)delegate
                    {
                        if (Application.OpenForms.OfType<Pwait>().Count() == 1)
                            Application.OpenForms.OfType<Pwait>().First().Close();
                    });
                    MessageBox.Show(S.Message);
                    //MessageBox.Show(S.StackTrace);
                    //MessageBox.Show(S.Source);
                    // return;
                }
            }).Start();
        }

        private void Btnivenvrf_Click(object sender, EventArgs e)
        {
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
                    cmd11.CommandText = "SELECT  * FROM `inventory` ";
                    MySqlDataAdapter Adptot1 = new MySqlDataAdapter(cmd11);
                    DataTable tbq1 = new DataTable();
                    Adptot1.Fill(tbq1);
                    Invoke((MethodInvoker)delegate {
                        if (Application.OpenForms.OfType<Pwait>().Count() == 1)
                            Application.OpenForms.OfType<Pwait>().First().Close();

                        Inventgrid.DataSource = tbq1;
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

        private void Txtivenamount_KeyPress(object sender, KeyPressEventArgs e)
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

        private void Txteventiquan_KeyPress(object sender, KeyPressEventArgs e)
        {
            try
            {

                if (!char.IsControl(e.KeyChar)
         && !char.IsDigit(e.KeyChar))
                {
                    e.Handled = true;
                }

                // FOR ONE WITH A DOT AND A COMMA
                //if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) &&
                //    (e.KeyChar != '.') &&
                //    (e.KeyChar != ','))
                //{
                //    e.Handled = true;
                //}
                //else
                //{
                //    Error1.Visible = false;
                //}

            }
            catch (Exception param)
            {
                MessageBox.Show(param.Message);
            }
        }

        private void Upinveninquan_KeyPress(object sender, KeyPressEventArgs e)
        {
            try
            {

                if (!char.IsControl(e.KeyChar)
         && !char.IsDigit(e.KeyChar))
                {
                    e.Handled = true;
                }


                //if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) &&
                //    (e.KeyChar != '.') &&
                //    (e.KeyChar != ','))
                //{
                //    e.Handled = true;
                //}
                //else
                //{
                //    Error1.Visible = false;
                //}

            }
            catch (Exception param)
            {
                MessageBox.Show(param.Message);
            }
        }

        private void Upinvenuprice_KeyPress(object sender, KeyPressEventArgs e)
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

        private void BtnUpinvenrf_Click(object sender, EventArgs e)
        {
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
                    cmd11.CommandText = "SELECT `ID`, `PRODUCT CODE`, `PRODUCT NAME`, `DESCRIPTION`, `QUANTITY PURCHASED`, `UNIT PRICE`, `TOTAL`," +
                    " `QUANTITY SOLD`, `QUANTITY SOLD COST`, `QUANTITY LEFT`, `CATEGORY`, `LOCATION`, `SHILVE/BIN`, `PRODUCTION DATE`, `BEST BEFORE` FROM `inventory`";
                    MySqlDataAdapter Adptot1 = new MySqlDataAdapter(cmd11);
                    DataTable tbq1 = new DataTable();
                    Adptot1.Fill(tbq1);
                    Invoke((MethodInvoker)delegate {
                        Gridinvent.DataSource = tbq1;

                        Invoke((MethodInvoker)delegate {
                            if (Application.OpenForms.OfType<Pwait>().Count() == 1)
                                Application.OpenForms.OfType<Pwait>().First().Close();

                        });
                        //Sheload.Visible = false;
                    });
                    //Bkgrid1.DataSource = tbq;
                    // MessageBox.Show("Refresh successfully");
                }
                catch (Exception p)
                {
                    Invoke((MethodInvoker)delegate {
                        if (Application.OpenForms.OfType<Pwait>().Count() == 1)
                            Application.OpenForms.OfType<Pwait>().First().Close();

                    });
                    //Sheload.Visible = false;
                    MessageBox.Show(p.Message);
                }
            }).Start();
        }
        string Upexpide = "";
        private void Updateinven_Click(object sender, EventArgs e)
        {

            if (Upexpide == "")
            {
                MessageBox.Show("Please select items to edit");
                //  Expupcat.Focus();
                return;
            }

            if (Upinvenpname.Text == "")
            {
                MessageBox.Show("please enter product name", "Empty field required", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Upinvenpname.Focus();
                return;
            }

            if (Upinvenpcode.Text == "")
            {
                MessageBox.Show("please enter product code", "Empty field required", MessageBoxButtons.OK, MessageBoxIcon.Information);
                // Emstid.Focus();
                return;
            }
            else if (Upinveninquan.Text == "" || Txteventiquan.Text == "0")
            {
                MessageBox.Show("please enter initial quantity", "Empty field required", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Upinveninquan.Focus();
                return;
            }
            try
            {
                int.Parse(Upinveninquan.Text);
                Double.Parse(Upinvenuprice.Text);
            }
            catch (Exception p)
            {
                MessageBox.Show("Please enter a valid figure", "numbers only");
                return;
            }
            if (Upinvenuprice.Text == "")
            {
                MessageBox.Show("please enter unit price ", "Empty field required", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Upinvenuprice.Focus();
                return;
            }
            if (Upinvencat.Text == null || Upinvencat.Text == "")
            {
                MessageBox.Show("please select product category", "Empty field required", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Upinvencat.Focus();
                return;
            }
            if (Upinvenloc.Text == null || Txtvenloc.Text == "")
            {
                MessageBox.Show("please select product location", "Empty field required", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Upinvenloc.Focus();
                return;
            }
            if (Upinvenshielve.Text == null || Txtivenbins.Text == "")
            {
                MessageBox.Show("please select product shelve", "Empty field required", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Upinvenshielve.Focus();
                return;
            }
            if (UpinvenQS.Text == "")
            {
                MessageBox.Show("quantity sold cannot be empty","empty field required",MessageBoxButtons.OK,MessageBoxIcon.Warning);
                //  Expupcat.Focus();
                return;
            }


            //if (UpinvenRECIEVE.Text == "")
            //{
            //    MessageBox.Show("please enter recieved from", "Empty field required", MessageBoxButtons.OK, MessageBoxIcon.Information);
            //    UpinvenRECIEVE.Focus();
            //    return;
            //}
            Double uprice = 0, quan = 0, gquan = 0, cal = 0;
            string price = "";


            double QP = Convert.ToDouble(Upinveninquan.Text);
            double QS = Convert.ToDouble(UpinvenTTL.Text);
            //double TQ = Convert.ToDouble(UpinvenQSC.Text);
            double TU = Convert.ToDouble(Upinvenuprice.Text);


            double QL = 0;
            //double Qs = 0;

            QL = QP * TU;
            // Qs = TU * QS;
            //double sop = PQUAN * TTLS;
            UpinvenTTL.Text = QL.ToString();

            /////////////////////////////////
            double QP1 = Convert.ToDouble(Upinveninquan.Text);
            double QS1 = Convert.ToDouble(UpinvenQS.Text);
            double TQ = Convert.ToDouble(UpinvenQSC.Text);
            double TU1 = Convert.ToDouble(Upinvenuprice.Text);


            double QL1 = 0;
            double Qs = 0;

            QL = QP1 - QS1;
            Qs = TU1 * QS1;
            //double sop = PQUAN * TTLS;
            UpinvenQL.Text = QL.ToString();
            UpinvenQSC.Text = Qs.ToString();

            gquan = double.Parse(UpinvenQL.Text);
            if (gquan < 0)
            {
                MessageBox.Show("QUANTITY LEFT CANNOT BE LESS THAN 0", UpinvenQL.Text+" IS NOT A VALID QUANTITY", MessageBoxButtons.OK, MessageBoxIcon.Information);
                //    UpinvenRECIEVE.Focus();
                   return;
            }


                 Upinvenuprice.Text = string.Format("{0:n}", double.Parse(Upinvenuprice.Text));
                 UpinvenTTL.Text = string.Format("{0:n}", double.Parse(UpinvenTTL.Text));
                 UpinvenQSC.Text = string.Format("{0:n}", double.Parse(UpinvenQSC.Text));

            DialogResult ks = MessageBox.Show("QUANTITY PURCHASED IS '" + Upinveninquan.Text + "'  UNIT PRICE IS '" + Upinvenuprice.Text + "' QUANTITY PURCHASED COST WILL BE '" + UpinvenTTL.Text + "'" +
                "\r\n QUANTITY SOLD IS '" + UpinvenQS.Text + "',   QUANTITY SOLD COST IS '" + UpinvenQSC.Text + "' AND QUANTITY LEFT IS '" + UpinvenQL.Text + "' " +
                "\r\n ARE YOU SURE YOU WANT TO PROCEED?","PLEASE READ THROUGH BEFORE YOU PROCEED!",MessageBoxButtons.YesNo);

            if (ks == DialogResult.Yes)
            {


                quan = double.Parse(Upinveninquan.Text);
                uprice = double.Parse(Upinvenuprice.Text);
                //int.Parse(Attnofdays.Text);

                cal = quan * uprice;
                price = cal.ToString();
                price = string.Format("{0:n}", double.Parse(price));
                // MessageBox.Show(price);


                // return;
                Edate.ResetText();
                //Txtdate.ResetText();


               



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

                        Upinvenuprice.Text = string.Format("{0:n}", double.Parse(Upinvenuprice.Text));
                    });

                    try
                    {




                        MySqlConnection conQQs = new MySqlConnection(Connect.ConnectionString());
                        conQQs.Open();
                        MySqlCommand cmd1;
                        cmd1 = conQQs.CreateCommand();
                        cmd1.CommandText = "UPDATE `inventory` SET `PRODUCT NAME`=@img, `PRODUCT CODE`=@aa" +
                        ",`QUANTITY PURCHASED`=@bb,`UNIT PRICE`=@cc,`TOTAL`=@total,`CATEGORY`=@dd,`LOCATION`=@ee,`SHILVE/BIN`=@ff," +
                        " `DESCRIPTION` = @des, `QUANTITY SOLD`=@QS,`QUANTITY SOLD COST` = @QSC, `QUANTITY LEFT`=@QL,`PRODUCTION DATE`=@PD,`BEST BEFORE`=@BBs WHERE ID    ='" + Upexpide + "'";
                        // `QUANTITY PURCHASED`,`QUANTITY SOLD`, `QUANTITY SOLD COST`, `QUANTITY LEFT`
                        Invoke((MethodInvoker)delegate {


                            cmd1.Parameters.AddWithValue("@ee", Upinvenloc.Text);
                            cmd1.Parameters.AddWithValue("@ff", Upinvenshielve.Text);
                            cmd1.Parameters.AddWithValue("@dd", Upinvencat.Text);
                        });
                        cmd1.Parameters.AddWithValue("@total", price);
                        cmd1.Parameters.AddWithValue("@img", Upinvenpname.Text);
                        cmd1.Parameters.AddWithValue("@QS", UpinvenQS.Text); cmd1.Parameters.AddWithValue("@QSC", UpinvenQSC.Text); cmd1.Parameters.AddWithValue("@QL", UpinvenQL.Text);
                        cmd1.Parameters.AddWithValue("@des", Txtupdes.Text);
                        cmd1.Parameters.AddWithValue("@aa", Upinvenpcode.Text);
                        cmd1.Parameters.AddWithValue("@bb", Upinveninquan.Text);
                        cmd1.Parameters.AddWithValue("@cc", Upinvenuprice.Text);
                        cmd1.Parameters.AddWithValue("@PD", Txtupinpdate.Value.ToString("yyyy-M-d"));
                        cmd1.Parameters.AddWithValue("@BBs", Txtupinbbdate.Value.ToString("yyyy-M-d"));








                        int kks = cmd1.ExecuteNonQuery();

                        if (kks > 0)
                        {
                            string TITLE = Dashinfo.Text + " / " + "UPDATE INVENTORY";
                            string desc = "UPDATED INVENTORY WITH INVENTORY CODE  \r\n '" + Upinvenpcode.Text + "'  ";
                           
                            cmd1.CommandText = "INSERT INTO `tracktrace`(`TITTLE`, `DESCRIPTION`, `EMPLOYEE NAME`, `DATE`, `TIME`) VALUES" +
                                "(@ax,@ax1, @cx,@ddS,@axs)";

                            cmd1.Parameters.AddWithValue("@ax", TITLE);
                            cmd1.Parameters.AddWithValue("@ax1", desc);
                            cmd1.Parameters.AddWithValue("@cx", Emname.Text);
                            cmd1.Parameters.AddWithValue("@ddS", Edate.Value.ToString("yyyy-M-d"));
                            cmd1.Parameters.AddWithValue("@axs", Edate.Value.ToString("hh:mm:ss"));

                            int cks = cmd1.ExecuteNonQuery();

                            if (cks > 0)
                            {

                                cmd1.CommandText = "SELECT `ID`, `PRODUCT CODE`, `PRODUCT NAME`, `DESCRIPTION`, `QUANTITY PURCHASED`, `UNIT PRICE`, `TOTAL`," +
                   " `QUANTITY SOLD`, `QUANTITY SOLD COST`, `QUANTITY LEFT`, `CATEGORY`, `LOCATION`, `SHILVE/BIN`, `PRODUCTION DATE`, `BEST BEFORE` FROM `inventory`";
                                MySqlDataAdapter Adptot1 = new MySqlDataAdapter(cmd1);
                                DataTable tbq1 = new DataTable();
                                Adptot1.Fill(tbq1);

                              
                                Invoke((MethodInvoker)delegate {
                                    if (Application.OpenForms.OfType<Pwait>().Count() == 1)
                                        Application.OpenForms.OfType<Pwait>().First().Close();
                                    Gridinvent.DataSource = tbq1;
                                    Messagebx MS = new Messagebx();
                                    MS.ShowDialog();

                                 
                                    Upexpide = "";
                                    Upinvenshielve.Text = null;
                                    Upinvencat.Text = null;
                                    Upinvenloc.Text = null;
                                    Upinvenloc.Text = null;
                                    Upinvenpname.Clear();
                                    Txtupdes.Clear();
                                    UpinvenQL.Text="0";
                                    UpinvenTTL.Text = "0";
                                    UpinvenQS.Text = "0";
                                    Upinvenpcode.Clear();
                                    Upinveninquan.Clear();
                                    Upinvenuprice.Clear();
                                    UpinvenRECIEVE.Clear();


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
            else if (ks == DialogResult.No)
            {

                MessageBox.Show("OPERATION STOPPED");

                return;
            }
            //else if (ks == DialogResult.Cancel)
            //{
            //    MessageBox.Show("cancelled");
            //}

            return;

        }

        private void Gridinvent_Click(object sender, EventArgs e)
        {
            try
            {
                Upexpide = Gridinvent.CurrentRow.Cells[0].Value.ToString();

                Upinvenpcode.Text = Gridinvent.CurrentRow.Cells[1].Value.ToString();
                Upinvenpname.Text = Gridinvent.CurrentRow.Cells[2].Value.ToString();
                Txtupdes.Text = Gridinvent.CurrentRow.Cells[3].Value.ToString();
                Upinveninquan.Text = Gridinvent.CurrentRow.Cells[4].Value.ToString();
                Upinvenuprice.Text = Gridinvent.CurrentRow.Cells[5].Value.ToString();
                UpinvenTTL.Text = Gridinvent.CurrentRow.Cells[6].Value.ToString();
                UpinvenQS.Text = Gridinvent.CurrentRow.Cells[7].Value.ToString();
                UpinvenQSC.Text = Gridinvent.CurrentRow.Cells[8].Value.ToString();
                UpinvenQL.Text = Gridinvent.CurrentRow.Cells[9].Value.ToString();
                Upinvencat.Text = Gridinvent.CurrentRow.Cells[10].Value.ToString();
                Upinvenloc.Text = Gridinvent.CurrentRow.Cells[11].Value.ToString();
                Upinvenshielve.Text = Gridinvent.CurrentRow.Cells[12].Value.ToString();

                Txtupinpdate.Text = Gridinvent.CurrentRow.Cells[13].Value.ToString();
                Txtupinbbdate.Text = Gridinvent.CurrentRow.Cells[14].Value.ToString();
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
            catch (Exception P)
            {
                MessageBox.Show(P.Message);
            }
        }

        private void Adstrf_Click(object sender, EventArgs e)
        {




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
                    cmd11.CommandText = "SELECT  `ID`,`PRODUCT CODE`, `PRODUCT NAME`,`QUANTITY PURCHASED`,`UNIT PRICE`,TOTAL,`QUANTITY SOLD`, `QUANTITY LEFT` FROM `inventory`";
                    MySqlDataAdapter Adptot1 = new MySqlDataAdapter(cmd11);
                    DataTable tbq1 = new DataTable();
                    Adptot1.Fill(tbq1);
                    Invoke((MethodInvoker)delegate {

                        Invoke((MethodInvoker)delegate {
                            if (Application.OpenForms.OfType<Pwait>().Count() == 1)
                                Application.OpenForms.OfType<Pwait>().First().Close();

                        });
                        Adstgrid.DataSource = tbq1;
                        //Sheload.Visible = false;
                    });
                    //Bkgrid1.DataSource = tbq;
                    // MessageBox.Show("Refresh successfully");
                }
                catch (Exception p)
                {
                    Invoke((MethodInvoker)delegate {
                        if (Application.OpenForms.OfType<Pwait>().Count() == 1)
                            Application.OpenForms.OfType<Pwait>().First().Close();

                    });
                    //Sheload.Visible = false;
                    MessageBox.Show(p.Message);
                }
            }).Start();
        }
        String stid = "", qs="",ql="";
        private void Adstgrid_Click(object sender, EventArgs e)
        {
            try
            {


                //invencat = Adstgrid.CurrentRow.Cells[0].Value.ToString();

                //  MessageBox.Show("you have selected inventory item name" + Adstpname.Text + " ");
                //Lnodays.Focus();
                //return;

                stid = Adstgrid.CurrentRow.Cells[0].Value.ToString();
                Adstpcode.Text = Adstgrid.CurrentRow.Cells[1].Value.ToString();
                Adstpname.Text = Adstgrid.CurrentRow.Cells[2].Value.ToString();
                Adstpquan.Text = Adstgrid.CurrentRow.Cells[3].Value.ToString();
                Adstuprice.Text = Adstgrid.CurrentRow.Cells[4].Value.ToString();
                qs = Adstgrid.CurrentRow.Cells[6].Value.ToString();
                ql = Adstgrid.CurrentRow.Cells[7].Value.ToString();
                ////MessageBox.Show(reference);
                // Txtupinvenname.Focus();
                // Txtupinvenname.SelectAll();
            }
            catch (Exception P)
            {
                MessageBox.Show("Please refresh items first ", "" + P.Message, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void Adstsave_Click(object sender, EventArgs e)
        {
            Edate.ResetText();
            if (Adstnquan.Text == "")
            {
                MessageBox.Show("PLEASE ADD AT LEAST 1 QUANTITY", "NUMBER EXCEPTION ", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }
            if (Adstpquan.Text == "")
            {
                MessageBox.Show("PLEASE SELECT AN ITEM FIRST", "NO INVENTORY PRODUCT SELECTED ", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }
            if (Adstrecieve.Text == "")
            {
                MessageBox.Show("PLEASE ENTER RECIEVED FROM ", "EMPTY FIELD REQUIRED ", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            try
            {
            double uprice = double.Parse(Adstnquan.Text);
            if (uprice < 1)
            {
                MessageBox.Show("PLEASE ADD AT LEAST 1 QUANTITY", "NUMBER EXCEPTION ", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }
                //double prev = double.Parse(Adstpquan.Text);
                //double stock = double.Parse(Adstnquan.Text);
                //double CALS = double.Parse(Adstuprice.Text);
                //double qss = double.Parse(qs);
                //double Cal = 0;
                //double Cala = 0;
                //double qleft = 0;
                //double tls = 0;
                //MessageBox.Show(qss.ToString()); ;
                //Cal = prev + stock;// previous stock + new stock
                //Cala = Cal * CALS; //total stock * unit price.
                //qleft =   Cal-qss;//quantity left
                //tls = qleft * CALS;// total quantity left cost
                //string cls = tls.ToString();
                //Adsttotal.Text = Cala.ToString();
                //Adsttotal.Text = string.Format("{0:n}", double.Parse(Adsttotal.Text));
                //cls = string.Format("{0:n}", double.Parse(cls));//total quantity left cost final
                //// MessageBox.Show(cls);
                //// return;

                // MessageBox.Show(Cal.ToString()+" toatl = "+Cala.ToString() + " qleft = " + qleft.ToString() + " ttotal q left  = " + cls.ToString());






                //return;



            }
            catch (Exception P)
            {
                MessageBox.Show(P.Message);
            }

            //  SDF
            // return;
            new Thread(() =>
            {
                Invoke((MethodInvoker)delegate
                {
                    if (Application.OpenForms.OfType<Pwait>().Count() == 1)
                        Application.OpenForms.OfType<Pwait>().First().Close();
                    Pwait Up = new Pwait();
                    Up.Waitmesage.Text = "Updating...\r\nPlease Wait...";
                    Up.Show();

                });
                //`inventory` WHERE `PRODUCT NAME``INITIAL QUANTITY``ID`
                try
                {

                    //double prev = double.Parse(Adstpquan.Text);
                    //double stock = double.Parse(Adstnquan.Text);
                    //double Cal = 0;
                    //Cal = prev + stock;


                    double prev = double.Parse(Adstpquan.Text);
                    double stock = double.Parse(Adstnquan.Text);
                    double CALS = double.Parse(Adstuprice.Text);
                    double qss = double.Parse(qs);
                    double Cal = 0;
                    double Cala = 0;
                    double qleft = 0;
                    double tls = 0;
                   // MessageBox.Show(qss.ToString()); ;
                    Cal = prev + stock;// previous stock + new stock
                    Cala = Cal * CALS; //total stock * unit price.
                    qleft = Cal - qss;//quantity left
                    tls = qss * CALS;// total quantity left cost
                    string cls = tls.ToString();
                    //Adsttotal.Text = Cala.ToString();
                    //Adsttotal.Text = string.Format("{0:n}", double.Parse(Adsttotal.Text));
                    cls = string.Format("{0:n}", double.Parse(cls));//total quantity left cost final
                                                                    // MessageBox.Show(cls);
                                                                    // return;


                    Invoke((MethodInvoker)delegate
                    {


                        //Messagebx kk = new Messagebx();
                        //kk.ShowDialog();

                        Adsttotal.Text = Cala.ToString();
                        Adsttotal.Text = string.Format("{0:n}", double.Parse(Adsttotal.Text));
                    });
                    
                  //  MessageBox.Show(Cal.ToString() + " toatl = " + Cala.ToString() + " qleft = " + qleft.ToString() + " ttotal q left  = " + cls.ToString());
              

                    //`QUANTITY SOLD`, `QUANTITY SOLD COST`, `QUANTITY LEFT`,`TOTAL`,`QUANTITY PURCHASED`
                    MySqlConnection copa = new MySqlConnection(Connect.ConnectionString());
                    copa.Open();
                    MySqlCommand cmd1;
                    cmd1 = copa.CreateCommand();
                    cmd1.CommandText = "UPDATE inventory SET `QUANTITY PURCHASED`=@QP,`TOTAL`=@TT,`QUANTITY SOLD COST` = @QSC,`QUANTITY LEFT`=@QL WHERE  `ID`  = '" + stid + "'";
                    cmd1.Parameters.AddWithValue("@QP", Cal);
                    cmd1.Parameters.AddWithValue("@TT", Adsttotal.Text);
                    cmd1.Parameters.AddWithValue("@QSC", cls);
                    cmd1.Parameters.AddWithValue("@QL", qleft);

                    int klen = cmd1.ExecuteNonQuery();
                    if (klen > 0)
                    {
                        

                        cmd1.CommandText = "INSERT INTO  `invrecievd`(`PRODUCT CODE`, `PRODUCT NAME`," +
                        " `QUANTITY`, `UNIT PRICE`, `TOTAL PRICE`, `RECIEVED FROM`,`EMPLOYEE NAME`, `DATE`) VALUES " +
                         "(@i1,@i2,@i3,@i4,@i5,@i6,@EMS,@i7)";

                        cmd1.Parameters.AddWithValue("@i1", Adstpcode.Text);
                        cmd1.Parameters.AddWithValue("@i2", Adstpname.Text);
                        cmd1.Parameters.AddWithValue("@i3", Adstnquan.Text);
                        cmd1.Parameters.AddWithValue("@i4", Adstuprice.Text);
                        cmd1.Parameters.AddWithValue("@i5", Adsttotal.Text);
                        cmd1.Parameters.AddWithValue("@i6", Adstrecieve.Text);
                        cmd1.Parameters.AddWithValue("@EMS", Emname.Text);
                        cmd1.Parameters.AddWithValue("@i7", Edate.Value.ToString("yyyy-M-d"));


                        int cks = cmd1.ExecuteNonQuery();


                        if (cks > 0)
                        {
                            string TITLE = Inventorytitle.Text;
                            // Edate.ResetText();
                            string desc = "UDPATED AN EXISTNG INVENTORY NAMED ' '" + Adstpname.Text + "'' WITH QUANTITY OF \r\n '" + Adstnquan.Text + "'AND RECIEVED FROM \r\n '" + Adstrecieve.Text + "' ";
                            // MessageBox.Show("dones");
                            cmd1.CommandText = "INSERT INTO `tracktrace`(`TITTLE`, `DESCRIPTION`, `EMPLOYEE NAME`, `DATE`, `TIME`) VALUES" +
                                "(@ax,@ax1, @cx,@dd,@axs)";

                            cmd1.Parameters.AddWithValue("@ax", TITLE);
                            cmd1.Parameters.AddWithValue("@ax1", desc);
                            cmd1.Parameters.AddWithValue("@cx", Emname.Text);
                            cmd1.Parameters.AddWithValue("@dd", Edate.Value.ToString("yyyy-M-d"));
                            cmd1.Parameters.AddWithValue("@axs", Edate.Value.ToString("hh:mm:ss"));
                            cmd1.ExecuteNonQuery();





                            cmd1.CommandText = "SELECT  `ID`,`PRODUCT CODE`, `PRODUCT NAME`,`QUANTITY PURCHASED`,`UNIT PRICE`,TOTAL,`QUANTITY SOLD`, `QUANTITY LEFT` FROM `inventory`";

                            ////    // cmds.CommandText = "SELECT * FROM employee WHERE CONCAT(Employee_ID, FULL_NAME) LIKE '%" + valuess + "%'";


                            MySqlDataAdapter Adptot = new MySqlDataAdapter(cmd1);
                            DataTable tbq = new DataTable();
                            Adptot.Fill(tbq);
                            //var locks = "INVENTORY / UPDATE INVENTORY STOCK";
                            //cmd1.CommandText = "SELECT `ID`, `TITTLE`, `DESCRIPTION`, `EMPLOYEE NAME`, `DATE`, `TIME` FROM `tracktrace` WHERE `TITTLE` = '" + TITLE + "'";
                            //MySqlDataAdapter Adptot = new MySqlDataAdapter(cmd1);
                            //DataTable tbq = new DataTable();
                            //Adptot.Fill(tbq);





                            //Invoke((MethodInvoker)delegate
                            //{



                            //    Reasdtgrid.DataSource = tbq;





                            //});


                            //cmd1.CommandText = "SELECT  `ID`, `PRODUCT NAME`,`INITIAL QUANTITY` FROM `inventory`";
                            //MySqlDataAdapter Adptot1 = new MySqlDataAdapter(cmd1);
                            //DataTable tbq1 = new DataTable();
                            //Adptot1.Fill(tbq1);





                            Invoke((MethodInvoker)delegate
                            {
                                if (Application.OpenForms.OfType<Pwait>().Count() == 1)
                                    Application.OpenForms.OfType<Pwait>().First().Close();

                                Messagebx kk = new Messagebx();
                                kk.ShowDialog();
                                Adstgrid.DataSource = tbq;

                                Adstpname.Clear();
                                Adstpquan.Clear();
                                Adstnquan.Clear();
                                Adstpcode.Clear();
                                Adstrecieve.Clear();
                                Adsttotal.Clear();
                                Adstuprice.Clear();

                            });



                            //SELECT `ID`, `TITTLE`, `DESCRIPTION`, `EMPLOYEE NAME`, `DATE`, `TIME` FROM `tracktrace` WHERE `TITTLE` = "INVENTORY / UPDATE INVENTORY STOCK"
                        }
                        else
                        {
                            Invoke((MethodInvoker)delegate
                            {
                                if (Application.OpenForms.OfType<Pwait>().Count() == 1)
                                    Application.OpenForms.OfType<Pwait>().First().Close();

                                //Messagebx kk = new Messagebx();
                                //kk.ShowDialog();

                            });
                            MessageBox.Show("error adding track trace");
                            //return;
                        }
                    }

                    //String dates = DateTime.Now.ToString("hhmmss");

                }
                catch (Exception p)
                {
                    Invoke((MethodInvoker)delegate
                    {
                        if (Application.OpenForms.OfType<Pwait>().Count() == 1)
                            Application.OpenForms.OfType<Pwait>().First().Close();

                        //Messagebx kk = new Messagebx();
                        //kk.ShowDialog();

                    });
                    MessageBox.Show(p.Message);
                }
            }).Start();
        }

        private void Txtivensearchs_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (Inventgrid.DataSource == null)
                {
                    MessageBox.Show("Please Load Items");
                    //Btnuplcud.Visible = true;
                    return;
                }
               //`ID TYPE`, `ID NUMBER`
               (Inventgrid.DataSource as DataTable).DefaultView.RowFilter = String.Format(" `EMPLOYEE NAME` LIKE '%" + Txtivensearchs.Text + "%' or `PRODUCT NAME` LIKE '%" + Txtivensearchs.Text + "%' or `PRODUCT CODE` LIKE '%" + Txtivensearchs.Text + "%' or `CATEGORY` LIKE '%" + Txtivensearchs.Text + "%' or `LOCATION` LIKE '%" + Txtivensearchs.Text + "%' or  `SHILVE/BIN` LIKE '%" + Txtivensearchs.Text + "%'");
                //    (Gridcus.DataSource as DataTable).DefaultView.RowFilter =
            }
            catch (Exception p)
            {
                MessageBox.Show(p.Message);
            }
        }

        private void Upinvensearch_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (Gridinvent.DataSource == null)
                {
                    MessageBox.Show("Please Load Items");
                    //Btnuplcud.Visible = true;
                    return;
                }
               //`ID TYPE`, `ID NUMBER`
               (Gridinvent.DataSource as DataTable).DefaultView.RowFilter = String.Format(" `PRODUCT NAME` LIKE '%" + Upinvensearch.Text + "%' or `PRODUCT CODE` LIKE '%" + Upinvensearch.Text + "%' or `CATEGORY` LIKE '%" + Upinvensearch.Text + "%' or `LOCATION` LIKE '%" + Upinvensearch.Text + "%' or  `SHILVE/BIN` LIKE '%" + Upinvensearch.Text + "%'");
                //    (Gridcus.DataSource as DataTable).DefaultView.RowFilter =
            }
            catch (Exception p)
            {
                MessageBox.Show(p.Message);
            }
        }

        private void Adstsch_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (Adstgrid.DataSource == null)
                {
                    MessageBox.Show("Please Load Items");
                    //Btnuplcud.Visible = true;
                    return;
                }
              //`PRODUCT NAME``INITIAL QUANTITY``ID`

              (Adstgrid.DataSource as DataTable).DefaultView.RowFilter = String.Format(" `PRODUCT NAME` LIKE '%" + Adstsch.Text + "%' ");
                //    (Gridcus.DataSource as DataTable).DefaultView.RowFilter =
            }
            catch (Exception p)
            {
                MessageBox.Show(p.Message);
            }
        }

        private void Reastdsch_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (Reasdtgrid.DataSource == null)
                {
                    MessageBox.Show("Please Refresh Items");
                    //Btnuplcud.Visible = true;
                    return;
                }
            //`ID TYPE`, `ID NUMBER`  `EVENT NAME`, `COMPANY NAME`, `INVOICE NUMBER`, `PAYMENT TYPE`, `TOTAL AMOUNT`, `AMOUNT PAID`, `BALANCE`, `DATE CREATED`
            //`CATEGORY`, `PV NUMBER`, `CHEQUE OR RECIEPT`, `PURPOSE`, `AMOUNT`, `COMPANY NAME`, `ADDRESS`, `NUMBER`, `RECIEVED BY`, `ISSUED BY`, `ISSUE DATE
            (Reasdtgrid.DataSource as DataTable).DefaultView.RowFilter = String.Format(" `RECIEVED FROM` LIKE '%" + Reastdsch.Text + "%'  or `PRODUCT NAME` LIKE '%" + Reastdsch.Text + "%'  ");
                //   `PRODUCT NAME`, `QUANTITY`, `UNIT PRICE`, `TOTAL PRICE`, `RECIEVED FROM`
            }
            catch (Exception p)
            {
                MessageBox.Show(p.Message);
            }
        }

        private void Recendate_ValueChanged(object sender, EventArgs e)
        {
            try
            {
                if (Reasdtgrid.DataSource == null)
                {
                    MessageBox.Show("Please Refresh Items");
                    //Btnuplcud.Visible = true;
                    return;
                }
            //`ID TYPE`, `ID NUMBER`  `EVENT NAME`, `COMPANY NAME`, `INVOICE NUMBER`, `PAYMENT TYPE`, `TOTAL AMOUNT`, `AMOUNT PAID`, `BALANCE`, `DATE CREATED`
            //`CATEGORY`, `PV NUMBER`, `CHEQUE OR RECIEPT`, `PURPOSE`, `AMOUNT`, `COMPANY NAME`, `ADDRESS`, `NUMBER`, `RECIEVED BY`, `ISSUED BY`, `ISSUE DATE
            (Reasdtgrid.DataSource as DataTable).DefaultView.RowFilter = String.Format(" DATE= '" + Recendate.Text + "'  ");
                //    (Gridcus.DataSource as DataTable).DefaultView.RowFilter =
            }
            catch (Exception p)
            {
                MessageBox.Show(p.Message);
            }
        }

        private void Reupdsta_Click(object sender, EventArgs e)
        {
            string TITLE = Inventorytitle.Text;
            if (Application.OpenForms.OfType<Pwait>().Count() == 1)
                Application.OpenForms.OfType<Pwait>().First().Close();
            Pwait mk = new Pwait();
            mk.Waitmesage.Text = "Refreshing\r\nPlease Wait...";
            mk.Show();
            new Thread(() =>
            {

                try
                {
                    MySqlConnection copa = new MySqlConnection(Connect.ConnectionString());
                    copa.Open();
                    MySqlCommand cmd1;
                    cmd1 = copa.CreateCommand();
                    cmd1.CommandText = "SELECT *FROM `invrecievd`";
                    MySqlDataAdapter Adptot = new MySqlDataAdapter(cmd1);
                    DataTable tbq = new DataTable();
                    Adptot.Fill(tbq);





                    Invoke((MethodInvoker)delegate
                    {

                        if (Application.OpenForms.OfType<Pwait>().Count() == 1)
                            Application.OpenForms.OfType<Pwait>().First().Close();

                        Reasdtgrid.DataSource = tbq;





                    });

                }
                catch (Exception p)
                {
                    Invoke((MethodInvoker)delegate
                    {

                        if (Application.OpenForms.OfType<Pwait>().Count() == 1)
                            Application.OpenForms.OfType<Pwait>().First().Close();

                    });
                    MessageBox.Show(p.Message);
                }

            }).Start();
        }

        private void Proreport_Click(object sender, EventArgs e)
        {
            Dashinfo.Text = "INVRNTORY REPORTS";
            bunifuPages1.SelectedTab = tabPage6;
        }

        private void Irefresh_Click(object sender, EventArgs e)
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
                    cmd1.CommandText = "SELECT * FROM inventory WHERE Date BETWEEN '" + Ifromdate.Value.ToString("yyyy-MM-dd") + "' AND '" + Itodate.Value.ToString("yyyy-MM-dd") + "' ORDER BY `Time` ASC  ";

                    MySqlDataAdapter Adptot = new MySqlDataAdapter(cmd1);
                    DataTable tbq = new DataTable();
                    Adptot.Fill(tbq);
                    Invoke((MethodInvoker)delegate {

                        if (Application.OpenForms.OfType<Pwait>().Count() == 1)
                            Application.OpenForms.OfType<Pwait>().First().Close();

                        Igrids.DataSource = tbq;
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

        private void Ireall_Click(object sender, EventArgs e)
        {
            if (Application.OpenForms.OfType<Pwait>().Count() == 1)
                Application.OpenForms.OfType<Pwait>().First().Close();
            Pwait mk = new Pwait();
            mk.Waitmesage.Text = "Refreshing\r\nPlease Wait...";
            mk.Show();
            new Thread(() =>
            {



                try
                {

                    MySqlConnection copa = new MySqlConnection(Connect.ConnectionString());
                    copa.Open();
                    MySqlCommand cmd1;
                    cmd1 = copa.CreateCommand();
                    cmd1.CommandText = "SELECT * FROM inventory ";

                    MySqlDataAdapter Adptot = new MySqlDataAdapter(cmd1);
                    DataTable tbq = new DataTable();
                    Adptot.Fill(tbq);
                    Invoke((MethodInvoker)delegate {

                        if (Application.OpenForms.OfType<Pwait>().Count() == 1)
                            Application.OpenForms.OfType<Pwait>().First().Close();

                        Igrids.DataSource = tbq;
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

        private void Isearch_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (Igrids.DataSource == null)
                {
                    MessageBox.Show("Please Load Items");
                    //Btnuplcud.Visible = true;
                    return;
                }
              //`ID TYPE`, `ID NUMBER`
              (Igrids.DataSource as DataTable).DefaultView.RowFilter = String.Format(" `EMPLOYEE NAME` LIKE '%" + Isearch.Text + "%' or `PRODUCT NAME` LIKE '%" + Isearch.Text + "%' or `PRODUCT CODE` LIKE '%" + Isearch.Text + "%' or `CATEGORY` LIKE '%" + Isearch.Text + "%' or `LOCATION` LIKE '%" + Isearch.Text + "%' or  `SHILVE/BIN` LIKE '%" + Isearch.Text + "%' ");
                //    (Gridcus.DataSource as DataTable).DefaultView.RowFilter =
            }
            catch (Exception p)
            {
                MessageBox.Show(p.Message);
            }
        }

        private void Isum_Click(object sender, EventArgs e)
        {
            Double sum1 = 0;
            for (int i = 0; i < Igrids.Rows.Count; i++)
            {
                sum1 += Convert.ToDouble(Igrids.Rows[i].Cells[6].Value);

            }
            Itotal.Text = sum1.ToString();
            Itotal.Text = string.Format("{0:n}", double.Parse(Itotal.Text));
        }

        private void Invpreview_Click(object sender, EventArgs e)
        {
            try
            {


                ktReport1.Clear();
                ktReport1.AddLineBreak();
                ktReport1.AddImage(Ieslogo.Image, "width = 420px");
                ktReport1.AddLineBreak();

                ktReport1.AddLineBreak();
                ktReport1.AddLineBreak();


                ktReport1.AddString("<div style='text-align: center;text-decoration: underline;font-size:20px'><b>RONASAC INVENTORY REPORT</b></div>");

                ktReport1.AddLineBreak();
                ktReport1.AddLineBreak();

                ktReport1.AddLineBreak();

                ktReport1.AddString("<div style='text-align: center;text-decoration: underline;font-size:60px'><b>" + Invenptext.Text + " </b></div>");


                ktReport1.AddLineBreak();

                ktReport1.AddLineBreak();

                ktReport1.AddLineBreak();

                ktReport1.AddLineBreak();


                ktReport1.AddLineBreak();

                //dataGridView1.Columns[5].Visible = false;
                ktReport1.AddDatagridView(Igrids);
                ktReport1.AddLineBreak();
                DataTable header = new DataTable();

                header.Columns.Add("<b></b>");
                // header.Columns.Add("<b>GRAND TOTALs</b>");
                header.Rows.Add(new object[] { "<b style'color:green;font-size:30px;'> TOTAL : " + Itotal.Text + "</b>" });
                //header.Rows.Add(new object[] { "<b style'color:green;font-size:30px;'>AMOUNT PAID :" + Saleamp.Text + "</b>" });

                //header.Rows.Add(new object[] { "<b style'color:green;font-size:30px;'> BALANCE: " + Salebal.Text + "</b>" });


                ktReport1.AddDataTable(header, "width = 40px border=1 style='float:right'");

                ktReport1.AddLineBreak();
                ktReport1.AddLineBreak();
                ktReport1.AddLineBreak();
                ktReport1.AddLineBreak();

                //ktReport1.AddString("<div style='postion: absolute;bottom:0;'><b>NOTE</b> PAYMENT IS DUE WITHIN <i>By Management</i></div>");
                //Additlems.Columns[7].Visible = false;
                ktReport1.ShowPrintPreviewDialog();
                //Additlems.Columns[7].Visible = true;
            }
            catch (Exception p)
            {
                MessageBox.Show(p.Message);
            }
        }

        private void Irecsdates_Click(object sender, EventArgs e)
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
                    cmd1.CommandText = "SELECT * FROM invrecievd WHERE Date BETWEEN '" + Irecfdate.Value.ToString("yyyy-MM-dd") + "' AND '" + Irectdate.Value.ToString("yyyy-MM-dd") + "' ORDER BY `Date` ASC  ";

                    MySqlDataAdapter Adptot = new MySqlDataAdapter(cmd1);
                    DataTable tbq = new DataTable();
                    Adptot.Fill(tbq);
                    Invoke((MethodInvoker)delegate {

                        if (Application.OpenForms.OfType<Pwait>().Count() == 1)
                            Application.OpenForms.OfType<Pwait>().First().Close();

                        Irecgrid.DataSource = tbq;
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

        private void Irecsall_Click(object sender, EventArgs e)
        {
            if (Application.OpenForms.OfType<Pwait>().Count() == 1)
                Application.OpenForms.OfType<Pwait>().First().Close();
            Pwait mk = new Pwait();
            mk.Waitmesage.Text = "Refreshing\r\nPlease Wait...";
            mk.Show();
            new Thread(() =>
            {



                try
                {

                    MySqlConnection copa = new MySqlConnection(Connect.ConnectionString());
                    copa.Open();
                    MySqlCommand cmd1;
                    cmd1 = copa.CreateCommand();
                    cmd1.CommandText = "SELECT * FROM invrecievd ";

                    MySqlDataAdapter Adptot = new MySqlDataAdapter(cmd1);
                    DataTable tbq = new DataTable();
                    Adptot.Fill(tbq);
                    Invoke((MethodInvoker)delegate {

                        if (Application.OpenForms.OfType<Pwait>().Count() == 1)
                            Application.OpenForms.OfType<Pwait>().First().Close();

                        Irecgrid.DataSource = tbq;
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

        private void Irecsum_Click(object sender, EventArgs e)
        {
            Double sum1 = 0;
            for (int i = 0; i < Irecgrid.Rows.Count; i++)
            {
                sum1 += Convert.ToDouble(Irecgrid.Rows[i].Cells[5].Value);

            }
            Irectotal.Text = sum1.ToString();
            Irectotal.Text = string.Format("{0:n}", double.Parse(Irectotal.Text));
        }

        private void Irecsearch_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (Irecgrid.DataSource == null)
                {
                    MessageBox.Show("Please Load Items");
                    //Btnuplcud.Visible = true;
                    return;
                }
              //`ID TYPE`, `ID NUMBER`
              (Irecgrid.DataSource as DataTable).DefaultView.RowFilter = String.Format(" `EMPLOYEE NAME` LIKE '%" + Irecsearch.Text + "%' or `PRODUCT NAME` LIKE '%" + Irecsearch.Text + "%' or `PRODUCT CODE` LIKE '%" + Irecsearch.Text + "%' or `RECIEVED FROM` LIKE '%" + Irecsearch.Text + "%' ");
                //    (Gridcus.DataSource as DataTable).DefaultView.RowFilter =
            }
            catch (Exception p)
            {
                MessageBox.Show(p.Message);
            }
        }

        private void Issusdate_Click(object sender, EventArgs e)
        {

        }

        private void Repinrep_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Reptittle.Text = "INVENTORY REPORT";
            bunifuPages2.SelectedTab = tabPage4;
        }

        private void Reprecrep_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {

            Reptittle.Text = "RECIEVED INVENTORY REPORT";
            bunifuPages2.SelectedTab = tabPage7;
        }

        private void Irecprint_Click(object sender, EventArgs e)
        {
            try
            {


                ktReport1.Clear();
                ktReport1.AddLineBreak();
                ktReport1.AddImage(Ieslogo.Image, "width = 420px");
                ktReport1.AddLineBreak();

                ktReport1.AddLineBreak();
                ktReport1.AddLineBreak();


                ktReport1.AddString("<div style='text-align: center;text-decoration: underline;font-size:20px'><b>  RONASAC INVENTORY REPORT</b></div>");

                ktReport1.AddLineBreak();
                ktReport1.AddLineBreak();

                ktReport1.AddLineBreak();

                ktReport1.AddString("<div style='text-align: center;text-decoration: underline;font-size:40px'><b>" + Irectittle.Text + " </b></div>");


                ktReport1.AddLineBreak();

                ktReport1.AddLineBreak();

                ktReport1.AddLineBreak();

                ktReport1.AddLineBreak();


                ktReport1.AddLineBreak();

                //dataGridView1.Columns[5].Visible = false;
                ktReport1.AddDatagridView(Irecgrid);
                ktReport1.AddLineBreak();
                DataTable header = new DataTable();

                header.Columns.Add("<b></b>");
                // header.Columns.Add("<b>GRAND TOTALs</b>");
                header.Rows.Add(new object[] { "<b style'color:green;font-size:50px;'> TOTAL : " + Irectotal.Text + "</b>" });
                //header.Rows.Add(new object[] { "<b style'color:green;font-size:30px;'>AMOUNT PAID :" + Saleamp.Text + "</b>" });

                //header.Rows.Add(new object[] { "<b style'color:green;font-size:30px;'> BALANCE: " + Salebal.Text + "</b>" });


                ktReport1.AddDataTable(header, "width = 40px border=1 style='float:right'");

                ktReport1.AddLineBreak();
                ktReport1.AddLineBreak();
                ktReport1.AddLineBreak();
                ktReport1.AddLineBreak();

                //ktReport1.AddString("<div style='postion: absolute;bottom:0;'><b>NOTE</b> PAYMENT IS DUE WITHIN <i>By Management</i></div>");
                //Additlems.Columns[7].Visible = false;
                ktReport1.ShowPrintPreviewDialog();
                //Additlems.Columns[7].Visible = true;
            }
            catch (Exception p)
            {
                MessageBox.Show(p.Message);
            }
        }

        private void Prosettings_Click(object sender, EventArgs e)
        {
            Dashinfo.Text = "SETTINGS";
            bunifuPages1.SelectedTab = tabPage2;
        }

        private void Btnivcatadd_Click(object sender, EventArgs e)
        {
            Edate.ResetText();
            if (Txtivcatcname.Text == "")
            {
                MessageBox.Show("Please enter category for inventory");
                Txtivcatcname.Focus();
                return;
            }

            //Uroomview.Visible = true;
            if (Application.OpenForms.OfType<Pwait>().Count() == 1)
                Application.OpenForms.OfType<Pwait>().First().Close();
            Pwait mk = new Pwait();
            mk.Waitmesage.Text = "Saving\r\nPlease Wait...";
            mk.Show();
            new Thread(() =>
            {
                ///Thr

                try
                {

                    MySqlConnection copa = new MySqlConnection(Connect.ConnectionString());
                    copa.Open();
                    MySqlCommand cmd1;
                    cmd1 = copa.CreateCommand();
                    cmd1.CommandText = "INSERT INTO `inventorycat`(CATEGORY) VALUES" +
                        "(@ax)";

                    cmd1.Parameters.AddWithValue("@ax", Txtivcatcname.Text);

                    int kks = cmd1.ExecuteNonQuery();
                    if (kks > 0)
                    {
                        //Edate.ResetText();
                        string TITLE = Dashinfo.Text + " / " + "  ADD INVENTORY CATEGORY";
                        string desc = "ADDED NEW INVENTORY CATEGORY NAMED : \r\n '" + Txtivcatcname.Text + "' ";
                        // MessageBox.Show("dones");
                        //MySqlConnection copa = new MySqlConnection(Connect.ConnectionString());
                        //copa.Open();
                        //MySqlCommand cmd1;
                        //cmd1 = copa.CreateCommand();
                        cmd1.CommandText = "INSERT INTO `tracktrace`(`TITTLE`, `DESCRIPTION`, `EMPLOYEE NAME`, `DATE`, `TIME`) VALUES" +
                            "(@axL,@ax1, @cxA,@ddA,@axsA)";

                        cmd1.Parameters.AddWithValue("@axL", TITLE);
                        cmd1.Parameters.AddWithValue("@ax1", desc);
                        cmd1.Parameters.AddWithValue("@cxA", Emname.Text);
                        cmd1.Parameters.AddWithValue("@ddA", Edate.Value.ToString("yyyy-M-d"));
                        cmd1.Parameters.AddWithValue("@axsA", Edate.Value.ToString("hh:mm:ss"));
                        int cks = cmd1.ExecuteNonQuery();
                        if (cks > 0)
                        {


                            Invoke((MethodInvoker)delegate
                            {
                                if (Application.OpenForms.OfType<Pwait>().Count() == 1)
                                    Application.OpenForms.OfType<Pwait>().First().Close();

                                Txtivcatcname.Clear();
                            });
                            Messagebx MS = new Messagebx();
                            MS.ShowDialog();
                        }
                    }


                }
                catch (Exception p)
                {
                    Invoke((MethodInvoker)delegate
                    {
                        if (Application.OpenForms.OfType<Pwait>().Count() == 1)
                            Application.OpenForms.OfType<Pwait>().First().Close();

                    });
                    MessageBox.Show(p.Message);
                }

            }).Start();
        }

        private void Btnivcatrf_Click(object sender, EventArgs e)
        {
            if (Application.OpenForms.OfType<Pwait>().Count() == 1)
                Application.OpenForms.OfType<Pwait>().First().Close();
            Pwait mk = new Pwait();
            mk.Waitmesage.Text = "Refreshing\r\nPlease Wait...";
            mk.Show();
            new Thread(() =>
            {


                try
                {

                    //Dashupgrid.Visible = true;
                    MySqlConnection copa = new MySqlConnection(Connect.ConnectionString());
                    copa.Open();
                    MySqlCommand cmd1;
                    cmd1 = copa.CreateCommand();
                    cmd1.CommandText = "SELECT  CATEGORY FROM inventorycat ";
                    ////    // cmds.CommandText = "SELECT * FROM employee WHERE CONCAT(Employee_ID, FULL_NAME) LIKE '%" + valuess + "%'";


                    MySqlDataAdapter Adptot = new MySqlDataAdapter(cmd1);
                    DataTable tbq = new DataTable();
                    Adptot.Fill(tbq);
                    Invoke((MethodInvoker)delegate
                    {
                        if (Application.OpenForms.OfType<Pwait>().Count() == 1)
                            Application.OpenForms.OfType<Pwait>().First().Close();

                        ivcatgrid.DataSource = tbq;
                    });
                }
                catch (Exception p)
                {

                    Invoke((MethodInvoker)delegate
                    {
                        if (Application.OpenForms.OfType<Pwait>().Count() == 1)
                            Application.OpenForms.OfType<Pwait>().First().Close();

                    });
                    MessageBox.Show(p.Message);
                }
            }).Start();
        }

        private void Txtivcatsearch_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (ivcatgrid.DataSource == null)
                {
                    MessageBox.Show("Please Load Items");
                    //Btnuplcud.Visible = true;
                    return;
                }
             //`ID TYPE`, `ID NUMBER`
             (ivcatgrid.DataSource as DataTable).DefaultView.RowFilter = String.Format(" `CATEGORY` LIKE '%" + Txtivcatsearch.Text + "%' ");
                //    (Gridcus.DataSource as DataTable).DefaultView.RowFilter =
            }
            catch (Exception p)
            {
                MessageBox.Show(p.Message);
            }
        }

        private void Btnivlocadd_Click(object sender, EventArgs e)
        {
            Edate.ResetText();
            if (Txtivloiname.Text == "")
            {
                MessageBox.Show("Please enter location for inventory");
                Txtivloiname.Focus();
                return;
            }

            //Uroomview.Visible = true;
            if (Application.OpenForms.OfType<Pwait>().Count() == 1)
                Application.OpenForms.OfType<Pwait>().First().Close();
            Pwait mk = new Pwait();
            mk.Waitmesage.Text = "Saving\r\nPlease Wait...";
            mk.Show();
            new Thread(() =>
            {
                ///Thr

                try
                {

                    MySqlConnection copa = new MySqlConnection(Connect.ConnectionString());
                    copa.Open();
                    MySqlCommand cmd1;
                    cmd1 = copa.CreateCommand();
                    cmd1.CommandText = "INSERT INTO `inventoryloc`(LOCATION) VALUES" +
                        "(@ax)";

                    cmd1.Parameters.AddWithValue("@ax", Txtivloiname.Text);

                    int kks = cmd1.ExecuteNonQuery();

                    if (kks > 0)
                    {
                        // Edate.ResetText();
                        string TITLE = Dashinfo.Text + " / " + "  ADD INVENTORY LOCATION";
                        string desc = "ADDED NEW INVENTORY LOCATION NAMED \r\n '" + Txtivloiname.Text + "' ";
                        // MessageBox.Show("dones");
                        //MySqlConnection copa = new MySqlConnection(Connect.ConnectionString());
                        //copa.Open();
                        //MySqlCommand cmd1;
                        //cmd1 = copa.CreateCommand();
                        cmd1.CommandText = "INSERT INTO `tracktrace`(`TITTLE`, `DESCRIPTION`, `EMPLOYEE NAME`, `DATE`, `TIME`) VALUES" +
                            "(@axA,@ax1, @cxA,@ddA,@axsA)";

                        cmd1.Parameters.AddWithValue("@axA", TITLE);
                        cmd1.Parameters.AddWithValue("@ax1", desc);
                        cmd1.Parameters.AddWithValue("@cxA", Emname.Text);
                        cmd1.Parameters.AddWithValue("@ddA", Edate.Value.ToString("yyyy-M-d"));
                        cmd1.Parameters.AddWithValue("@axsA", Edate.Value.ToString("hh:mm:ss"));
                        int cks = cmd1.ExecuteNonQuery();

                        if (kks > 0)
                        {

                            Invoke((MethodInvoker)delegate
                            {
                                if (Application.OpenForms.OfType<Pwait>().Count() == 1)
                                    Application.OpenForms.OfType<Pwait>().First().Close();

                                Txtivloiname.Clear();
                            });
                            Messagebx MS = new Messagebx();
                            MS.ShowDialog();


                        }

                    }
                }
                catch (Exception p)
                {
                    Invoke((MethodInvoker)delegate
                    {
                        if (Application.OpenForms.OfType<Pwait>().Count() == 1)
                            Application.OpenForms.OfType<Pwait>().First().Close();

                    });
                    MessageBox.Show(p.Message);
                }

            }).Start();
        }

        private void Btnivlorf_Click(object sender, EventArgs e)
        {
            if (Application.OpenForms.OfType<Pwait>().Count() == 1)
                Application.OpenForms.OfType<Pwait>().First().Close();
            Pwait mk = new Pwait();
            mk.Waitmesage.Text = "Refreshing\r\nPlease Wait...";
            mk.Show();
            new Thread(() =>
            {


                try
                {

                    //Dashupgrid.Visible = true;
                    MySqlConnection copa = new MySqlConnection(Connect.ConnectionString());
                    copa.Open();
                    MySqlCommand cmd1;
                    cmd1 = copa.CreateCommand();
                    cmd1.CommandText = "SELECT  LOCATION FROM inventoryloc ";
                    ////    // cmds.CommandText = "SELECT * FROM employee WHERE CONCAT(Employee_ID, FULL_NAME) LIKE '%" + valuess + "%'";


                    MySqlDataAdapter Adptot = new MySqlDataAdapter(cmd1);
                    DataTable tbq = new DataTable();
                    Adptot.Fill(tbq);
                    Invoke((MethodInvoker)delegate
                    {
                        if (Application.OpenForms.OfType<Pwait>().Count() == 1)
                            Application.OpenForms.OfType<Pwait>().First().Close();

                        ivlogrid.DataSource = tbq;
                    });
                }
                catch (Exception p)
                {
                    Invoke((MethodInvoker)delegate
                    {
                        if (Application.OpenForms.OfType<Pwait>().Count() == 1)
                            Application.OpenForms.OfType<Pwait>().First().Close();

                    });

                    MessageBox.Show(p.Message);
                }

            }).Start();
        }

        private void Txtivlosearch_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (ivlogrid.DataSource == null)
                {
                    MessageBox.Show("Please Load Items");
                    //Btnuplcud.Visible = true;
                    return;
                }
             //`ID TYPE`, `ID NUMBER`
             (ivlogrid.DataSource as DataTable).DefaultView.RowFilter = String.Format(" `LOCATION` LIKE '%" + Txtivlosearch.Text + "%'  ");
                //    (Gridcus.DataSource as DataTable).DefaultView.RowFilter =
            }
            catch (Exception p)
            {
                MessageBox.Show(p.Message);
            }
        }

        private void Btnivlobinadd_Click(object sender, EventArgs e)
        {
            Edate.ResetText();
            if (Txtivlobinname.Text == "")
            {
                MessageBox.Show("Please enter selve/bin name for inventory");
                Txtivlobinname.Focus();
                return;
            }

            if (Application.OpenForms.OfType<Pwait>().Count() == 1)
                Application.OpenForms.OfType<Pwait>().First().Close();
            Pwait mk = new Pwait();
            mk.Waitmesage.Text = "Saving\r\nPlease Wait...";
            mk.Show();
            new Thread(() =>
            {

                try
                {

                    MySqlConnection copa = new MySqlConnection(Connect.ConnectionString());
                    copa.Open();
                    MySqlCommand cmd1;
                    cmd1 = copa.CreateCommand();
                    cmd1.CommandText = "INSERT INTO `inventorybin`(`SHELVE/BIN`) VALUES" +
                        "(@ax)";

                    cmd1.Parameters.AddWithValue("@ax", Txtivlobinname.Text);

                    int kks = cmd1.ExecuteNonQuery();
                    if (kks > 0)
                    {
                        // Edate.ResetText();
                        string TITLE = Dashinfo.Text + " / " + "  ADD INTENTORY SHELVE/BIN";
                        string desc = "ADDED INVENTORY SHELVE/BIN NAMED \r\n '" + Txtivlobinname.Text + "' ";
                        // MessageBox.Show("dones");
                        //MySqlConnection copa = new MySqlConnection(Connect.ConnectionString());
                        //copa.Open();
                        //MySqlCommand cmd1;
                        //cmd1 = copa.CreateCommand();
                        cmd1.CommandText = "INSERT INTO `tracktrace`(`TITTLE`, `DESCRIPTION`, `EMPLOYEE NAME`, `DATE`, `TIME`) VALUES" +
                            "(@axA,@ax1, @cxA,@ddA,@axsA)";

                        cmd1.Parameters.AddWithValue("@axA", TITLE);
                        cmd1.Parameters.AddWithValue("@ax1", desc);
                        cmd1.Parameters.AddWithValue("@cxA", Emname.Text);
                        cmd1.Parameters.AddWithValue("@ddA", Edate.Value.ToString("yyyy-M-d"));
                        cmd1.Parameters.AddWithValue("@axsA", Edate.Value.ToString("hh:mm:ss"));
                        int cks = cmd1.ExecuteNonQuery();

                        if (cks > 0)
                        {

                            Invoke((MethodInvoker)delegate
                            {
                                if (Application.OpenForms.OfType<Pwait>().Count() == 1)
                                    Application.OpenForms.OfType<Pwait>().First().Close();

                                Messagebx MS = new Messagebx();
                                MS.ShowDialog();
                                Txtivlobinname.Clear();
                            });


                        }
                    }


                }
                catch (Exception p)
                {
                    Invoke((MethodInvoker)delegate
                    {
                        if (Application.OpenForms.OfType<Pwait>().Count() == 1)
                            Application.OpenForms.OfType<Pwait>().First().Close();

                    });
                    MessageBox.Show(p.Message);
                }
            }).Start();
        }

        private void Btnivlobinrf_Click(object sender, EventArgs e)
        {
            if (Application.OpenForms.OfType<Pwait>().Count() == 1)
                Application.OpenForms.OfType<Pwait>().First().Close();
            Pwait mk = new Pwait();
            mk.Waitmesage.Text = "Refreshing\r\nPlease Wait...";
            mk.Show();
            new Thread(() =>
            {

                try
                {

                    // Dashupgrid.Visible = true;
                    MySqlConnection copa = new MySqlConnection(Connect.ConnectionString());
                    copa.Open();
                    MySqlCommand cmd1;
                    cmd1 = copa.CreateCommand();
                    cmd1.CommandText = "SELECT  `SHELVE/BIN` FROM inventorybin ";
                    ////    // cmds.CommandText = "SELECT * FROM employee WHERE CONCAT(Employee_ID, FULL_NAME) LIKE '%" + valuess + "%'";


                    MySqlDataAdapter Adptot = new MySqlDataAdapter(cmd1);
                    DataTable tbq = new DataTable();
                    Adptot.Fill(tbq);
                    Invoke((MethodInvoker)delegate
                    {
                        if (Application.OpenForms.OfType<Pwait>().Count() == 1)
                            Application.OpenForms.OfType<Pwait>().First().Close();

                        ivlobingrid.DataSource = tbq;
                    });
                }
                catch (Exception p)
                {
                    MessageBox.Show(p.Message);
                }
            }).Start();
        }

        private void Txtivlobinsearch_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (ivlobingrid.DataSource == null)
                {
                    MessageBox.Show("Please Load Items");
                    //Btnuplcud.Visible = true;
                    return;
                }
              //`ID TYPE`, `ID NUMBER`
              (ivlobingrid.DataSource as DataTable).DefaultView.RowFilter = String.Format(" `SHELVE/BIN` LIKE '%" + Txtivlobinsearch.Text + "%' ");
                //    (Gridcus.DataSource as DataTable).DefaultView.RowFilter =
            }
            catch (Exception p)
            {
                MessageBox.Show(p.Message);
            }
        }

        private void Btnupinvencrf_Click(object sender, EventArgs e)
        {
            if (Application.OpenForms.OfType<Pwait>().Count() == 1)
                Application.OpenForms.OfType<Pwait>().First().Close();
            Pwait mk = new Pwait();
            mk.Waitmesage.Text = "Refreshing\r\nPlease Wait...";
            mk.Show();
            new Thread(() =>
            {


                try
                {

                    //Dashupgrid.Visible = true;
                    MySqlConnection copa = new MySqlConnection(Connect.ConnectionString());
                    copa.Open();
                    MySqlCommand cmd1;
                    cmd1 = copa.CreateCommand();
                    cmd1.CommandText = "SELECT  CATEGORY FROM inventorycat ";
                    ////    // cmds.CommandText = "SELECT * FROM employee WHERE CONCAT(Employee_ID, FULL_NAME) LIKE '%" + valuess + "%'";


                    MySqlDataAdapter Adptot = new MySqlDataAdapter(cmd1);
                    DataTable tbq = new DataTable();
                    Adptot.Fill(tbq);

                    Invoke((MethodInvoker)delegate
                    {
                        if (Application.OpenForms.OfType<Pwait>().Count() == 1)
                            Application.OpenForms.OfType<Pwait>().First().Close();

                        Upinvengrid.DataSource = tbq;
                    });
                }
                catch (Exception p)
                {
                    Invoke((MethodInvoker)delegate
                    {
                        if (Application.OpenForms.OfType<Pwait>().Count() == 1)
                            Application.OpenForms.OfType<Pwait>().First().Close();

                    });
                    MessageBox.Show(p.Message);
                }
            }).Start();
        }

        private void Txtupinvensch_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (Upinvengrid.DataSource == null)
                {
                    MessageBox.Show("Please Load Items");
                    //Btnuplcud.Visible = true;
                    return;
                }
              //`ID TYPE`, `ID NUMBER`
              (Upinvengrid.DataSource as DataTable).DefaultView.RowFilter = String.Format(" CATEGORY LIKE '%" + Txtupinvensch.Text + "%' ");
                //    (Gridcus.DataSource as DataTable).DefaultView.RowFilter =
            }
            catch (Exception p)
            {
                MessageBox.Show(p.Message);
            }
        }

        private void Issuprint_Click(object sender, EventArgs e)
        {

        }

        private void Dashbtnup_Click(object sender, EventArgs e)
        {
            if (Application.OpenForms.OfType<Pwait>().Count() == 1)
                Application.OpenForms.OfType<Pwait>().First().Close();



            Pwait mk = new Pwait();
            mk.Waitmesage.Text = "Refreshing\r\nPlease Wait...";
            mk.Show();



            new Thread(() =>
            {
                //Thread.Sleep(1000);






                try
                {
                    Invoke((MethodInvoker)delegate { Dashupgrid.Visible = true; });

                    MySqlConnection copa = new MySqlConnection(Connect.ConnectionString());
                    copa.Open();
                    MySqlCommand cmd1;
                    cmd1 = copa.CreateCommand();
                    cmd1.CommandText = "SELECT  `IMAGE`, `ID`, `STAFF ID`, `FULL NAME`, `GENDER`, `PHONE NUMBER`, `USER TYPE`, `EMAIL`, `ADDRESS`, `ACCESS TYPE` FROM staff ";
                    ////    // cmds.CommandText = "SELECT * FROM employee WHERE CONCAT(Employee_ID, FULL_NAME) LIKE '%" + valuess + "%'";


                    MySqlDataAdapter Adptot = new MySqlDataAdapter(cmd1);
                    DataTable tbq = new DataTable();
                    Adptot.Fill(tbq);


                    Invoke((MethodInvoker)delegate { Dashupgrid.DataSource = tbq; });

                }
                catch (Exception p)
                {
                    Invoke((MethodInvoker)delegate
                    {
                        if (Application.OpenForms.OfType<Pwait>().Count() == 1)
                            Application.OpenForms.OfType<Pwait>().First().Close();

                    });

                    MessageBox.Show(p.Message);
                }

                Invoke((MethodInvoker)delegate
                {
                    if (Application.OpenForms.OfType<Pwait>().Count() == 1)
                        Application.OpenForms.OfType<Pwait>().First().Close();

                });

            }).Start();
        }
        public void Autogen()
        {
            //Autodate.ResetText();
            try
            {
                String dates = DateTime.Now.ToString("HMss");
               // dates = dates.Substring(dates.Length - 3, 3);
               // MessageBox.Show(dates);

                //int NUM2 = new Random().Next(0001, 99999);
                //int NUM3 = new Random().Next(0001, 9999);

                Emstid.Text = "BANIST"  + "0" + dates;

                //Emstid.Text = "000" + NUM2 + "0" + sub;
                    //  Eshid.Text ="000"+ NUM3 + "/" + sub;
                   // Autodate.Visible = false;
                    //return;
                
            }
            catch (Exception P)
            {
                MessageBox.Show(P.Message);
            }
        }
        private void Ebtnsave_Click(object sender, EventArgs e)
        {

            if (EmaccessL.Text == null)
            {
                MessageBox.Show("please select access type", "Empty field required", MessageBoxButtons.OK, MessageBoxIcon.Information);
                EmaccessL.Focus();
                return;
            }

            if (Emstid.Text == "")
            {
                MessageBox.Show("please enter staff id", "Empty field required", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Emstid.Focus();
                return;
            }
            else if (Emfname.Text == "")
            {
                MessageBox.Show("please Add full name", "Empty field required", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Emfname.Focus();
                return;
            }
            else if (Emgender.Text == "")
            {
                MessageBox.Show("please Add gender ", "Empty field required", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Emgender.Focus();
                return;
            }
            else if (Emphone.Text == "")
            {
                MessageBox.Show("please Add phone number", "Empty field required", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Emphone.Focus();
                return;
            }
            //if (Emidtype.Text == null)
            //{
            //    MessageBox.Show("please select Identity type", "Empty field required", MessageBoxButtons.OK, MessageBoxIcon.Information);
            //    Emidtype.Focus();
            //    return;
            //}
            //if (Emdepartment.Text == null)
            //{
            //    MessageBox.Show("please select department", "Empty field required", MessageBoxButtons.OK, MessageBoxIcon.Information);
            //    Emdepartment.Focus();
            //    return;
            //}
            //if (Emshifttype.Text == null)
            //{
            //    MessageBox.Show("please select shift type", "Empty field required", MessageBoxButtons.OK, MessageBoxIcon.Information);
            //    Emshifttype.Focus();
            //    return;
            //}
            //else if (Emitnum.Text == "")
            //{
            //    MessageBox.Show("please Add identity number#", "Empty field required", MessageBoxButtons.OK, MessageBoxIcon.Information);
            //    Emitnum.Focus();
            //    return;
            //}
            if (Emusert.Text == null)
            {
                MessageBox.Show("please select user type", "Empty field required", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Emusert.Focus();
                return;
            }
            else if (Emusername.Text == "")
            {
                MessageBox.Show("please Add username", "Empty field required", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Emusername.Focus();
                return;
            }
            else if (Empassword.Text == "")
            {
                MessageBox.Show("please Add password", "Empty field required", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Empassword.Focus();
                return;
            }
            else if (Emrpass.Text == "")
            {
                MessageBox.Show("please  re enter password", "Empty field required", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Emrpass.Focus();
                return;
            }
            else if (Empassword.Text != Emrpass.Text)
            {
                MessageBox.Show(" password mismatch", "Empty field required", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Empassword.Focus();
                return;
            }
            else if (Emaddress.Text == "")
            {
                MessageBox.Show("please Add address", "Empty field required", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Emaddress.Focus();
                return;
            }
            //else if (Emidtype.Text == "NONE" && Emidtype.Text == "")
            //{
            //    MessageBox.Show("please select access type", "Empty field required", MessageBoxButtons.OK, MessageBoxIcon.Information);
            //    EmaccessL.Focus();
            //    return;
            //}
            else if (Emusert.Text == "")
            {
                MessageBox.Show("please select user type", "Empty field required", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Emusert.Focus();
                return;
            }

            else if (Emmail.Text == "")
            {
                MessageBox.Show("please enter email", "Empty field required", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Emmail.Focus();
                return;
            }
            //if (Emss.Text != "Image Uploaded")
            //{
            //    MessageBox.Show("please Add Image", "Empty field required", MessageBoxButtons.OK, MessageBoxIcon.Information);
            //    //Eemail.Focus();for
            //    Emss.ForeColor = Color.Red;
            //    return;
            //}
            //Emrpass.Text = Encrypt(Emrpass.Text);
            //Emrpass.Text = enc(Emrpass.Text);

            //MessageBox.Show(Emrpass.Text);
            //return;
            // Txttime.ResetText();
            //Txtdate.ResetText();



            //if (Application.OpenForms.OfType<Pwait>().Count() == 1)
            //    Application.OpenForms.OfType<Pwait>().First().Close();





            new Thread(() =>
            {
                //Thread.Sleep(1000);


                Invoke((MethodInvoker)delegate {
                    if (Application.OpenForms.OfType<Pwait>().Count() == 1)
                        Application.OpenForms.OfType<Pwait>().First().Close();
                    Pwait Up = new Pwait();
                    Up.Waitmesage.Text = "Saving...\r\nPlease Wait...";
                    Up.Show();

                });



                // return;
                try
                {


                    //int jenny = new Random().Next(10000, 99999);
                    //TxtAutogen.Text = "FDID" + jenny.ToString();
                    MemoryStream mk = new MemoryStream();
                    Empig.Image.Save(mk, ImageFormat.Png);
                    byte[] img = mk.ToArray();
                    MySqlConnection copa = new MySqlConnection(Connect.ConnectionString());
                    copa.Open();
                    MySqlCommand cmd1;
                    cmd1 = copa.CreateCommand();
                    cmd1.CommandText = "INSERT INTO `staff`(`IMAGE`,  `STAFF ID`, `FULL NAME`, `GENDER`, `PHONE NUMBER`," +
                    " `USERNAME`, `PASSWORD`, `USER TYPE`, `EMAIL`, `ADDRESS`, `ACCESS TYPE`, `APPROVED BY`) VALUES" +
                        "(@ax, @axl,@bxS,  @bx, @cx, @ab,  @abc, @abd,@abe,@abf,@abg,@appr)";

                    //Invoke((MethodInvoker)delegate { 

                    cmd1.Parameters.AddWithValue("@ax", img);
                    cmd1.Parameters.AddWithValue("@axl", Emstid.Text);
                    cmd1.Parameters.AddWithValue("@bxS", Emfname.Text);
                    cmd1.Parameters.AddWithValue("@bx", Emgender.Text);
                    cmd1.Parameters.AddWithValue("@cx", Emphone.Text);
                    Invoke((MethodInvoker)delegate {
                        //cmd1.Parameters.AddWithValue("@dd", Emidtype.Text);
                        //cmd1.Parameters.AddWithValue("@axs", Emitnum.Text);
                        cmd1.Parameters.AddWithValue("@abg", EmaccessL.Text);
                        //cmd1.Parameters.AddWithValue("@shift", Emshifttype.Text);
                        //cmd1.Parameters.AddWithValue("@depart", Emdepartment.Text);
                    });
                    cmd1.Parameters.AddWithValue("@ab", Emusername.Text);
                    cmd1.Parameters.AddWithValue("@abc", Empassword.Text);
                    cmd1.Parameters.AddWithValue("@abd", Emusert.Text);
                    cmd1.Parameters.AddWithValue("@abe", Emmail.Text);
                    cmd1.Parameters.AddWithValue("@abf", Emaddress.Text);
                    cmd1.Parameters.AddWithValue("@appr", Emname.Text);



                    cmd1.ExecuteNonQuery();
                    // MessageBox.Show("Saved Successfully", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);


                    Invoke((MethodInvoker)delegate
                    {


                        Emstid.Clear();
                        Emfname.Clear();
                        Emgender.Text = null;
                        EmaccessL.Text = null;
                        Emusert.Text = null;
                        Emaddress.Clear();
                        Emmail.Clear();
                        Emfemale.Checked = false;
                        Emmale.Checked = false;
                       // Emusert.DataSource = null;
                      
                        Empassword.Clear();
                        Emrpass.Clear();
                       
                        Emphone.Clear();
                        Empig.Image = Properties.Resources.Dashreg;
                        //Empig.Image = (Image)Resources.GetObject("Empig.Image");
                        //System.Drawing.Bitmap
                        Emmail.Clear();
                        Emss.Text = "Click on image\r\n to Add image";
                        Emss.ForeColor = Color.FromArgb(92, 122, 89);
                        Emusername.Clear();
                        Autogen();


                        if (Application.OpenForms.OfType<Pwait>().Count() == 1)
                            Application.OpenForms.OfType<Pwait>().First().Close();

                        Messagebx kk = new Messagebx();
                        kk.ShowDialog();
                    });




                }
                catch (Exception S)
                {


                    Invoke((MethodInvoker)delegate
                    {
                        if (Application.OpenForms.OfType<Pwait>().Count() == 1)
                            Application.OpenForms.OfType<Pwait>().First().Close();

                    });

                    MessageBox.Show(S.Message);
                    //MessageBox.Show(S.StackTrace);
                    //MessageBox.Show(S.Source);
                    return;
                }

            }).Start();

            Invoke((MethodInvoker)delegate
            {
                if (Application.OpenForms.OfType<Pwait>().Count() == 1)
                    Application.OpenForms.OfType<Pwait>().First().Close();

            });


        }
        Image img;
        new Image Resize(Image image, int w, int h)
        {
            Bitmap bmp = new Bitmap(w, h);
            Graphics graphic = Graphics.FromImage(bmp);
            graphic.DrawImage(image, 0, 0, w, h);
            graphic.Dispose();
            return bmp;
        }
        public void AddStd()
        {
            int w = Convert.ToInt32(70), h = Convert.ToInt32(70);
            img = Resize(img, w, h);

            MemoryStream ms1 = new MemoryStream();
            img.Save(ms1, ImageFormat.Png);
            _ = ms1.ToArray();

            //Epic.Image.Save(ms1, Epic.Image.RawFormat);
            //byte[] img1 = ms1.ToArray();''kn


            Empig.Image = img;


            MessageBox.Show("Image Resized");
        }

        public void Addupdate()
        {
            int w = Convert.ToInt32(70), h = Convert.ToInt32(70);
            img = Resize(img, w, h);

            MemoryStream ms1 = new MemoryStream();
            img.Save(ms1, ImageFormat.Gif);
            _ = ms1.ToArray();

            //Epic.Image.Save(ms1, Epic.Image.RawFormat);
            //byte[] img1 = ms1.ToArray();''kn


            Emupimage.Image = img;


            // MessageBox.Show("Image Resized");
        }
        private void Empig_Click(object sender, EventArgs e)
        {
            try
            {
                OpenFileDialog opfsa = new OpenFileDialog();
                opfsa.Filter = "choose image(*.JPG;*.PNG;*.GIF)|*.jpg;*.png;*.gif";
                if (opfsa.ShowDialog() == DialogResult.OK)
                {
                    this.Empig.Image = Image.FromFile(opfsa.FileName);
                    img = Image.FromFile(opfsa.FileName);
                    //Txt_source.Text = opfsa.FileName;
                    AddStd();
                    Emss.Text = "Image Uploaded";
                }
            }
            catch
            {
                MessageBox.Show("Image Upload Unsuccessful, Please try again.", "Upload Error", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }
        }

        private void Eload1_Click(object sender, EventArgs e)
        {
            if (Application.OpenForms.OfType<Pwait>().Count() == 1)
                Application.OpenForms.OfType<Pwait>().First().Close();



            Pwait mk = new Pwait();
            mk.Waitmesage.Text = "Refreshing\r\nPlease Wait...";
            mk.Show();





            new Thread(() =>
            {
                // Thread.Sleep(1000);

                try
                {

                    MySqlConnection copa = new MySqlConnection(Connect.ConnectionString());
                    copa.Open();
                    MySqlCommand cmd1;
                    cmd1 = copa.CreateCommand();
                    cmd1.CommandText = "SELECT  `IMAGE`, `ID`, `STAFF ID`, `FULL NAME`, `GENDER`, `PHONE NUMBER`, `USERNAME`, `USER TYPE`, `EMAIL`, `ADDRESS`, `APPROVED BY` FROM staff ";
                    ////    // cmds.CommandText = "SELECT * FROM employee WHERE CONCAT(Employee_ID, FULL_NAME) LIKE '%" + valuess + "%'";


                    MySqlDataAdapter Adptot = new MySqlDataAdapter(cmd1);
                    DataTable tbq = new DataTable();
                    Adptot.Fill(tbq);

                    Invoke((MethodInvoker)delegate {

                        Emgrid1.DataSource = tbq;

                        Invoke((MethodInvoker)delegate
                        {
                            if (Application.OpenForms.OfType<Pwait>().Count() == 1)
                                Application.OpenForms.OfType<Pwait>().First().Close();

                        });

                    });



                }

                catch (Exception p)
                {

                    Invoke((MethodInvoker)delegate
                    {
                        if (Application.OpenForms.OfType<Pwait>().Count() == 1)
                            Application.OpenForms.OfType<Pwait>().First().Close();

                    });
                    MessageBox.Show(p.Message);
                }



            }).Start();
        }

        private void Emmale_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void Emfemale_Click(object sender, EventArgs e)
        {
            Emgender.Text = "Female";
        }

        private void Emmale_Click(object sender, EventArgs e)
        {
            Emgender.Text = "Female";
        }

        private void Staddem_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Emtitle.Text = "ADD EMPLOYEE";
            bunifuPages3.SelectedTab = tabPage10;
            Autogen();
        }

        private void Stupem_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Emtitle.Text = "UPDATE EMPLOYEE";
            bunifuPages3.SelectedTab = tabPage11;
        }

        private void Prostaff_Click(object sender, EventArgs e)
        {
            Dashinfo.Text = "STAFF";
            bunifuPages1.SelectedTab = tabPage9;
            Autogen();
        }

        private void Txteseaqrch_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (Emgrid1.DataSource == null)
                {
                    MessageBox.Show("Please Load Items");
                    //Btnuplcud.Visible = true;
                    return;
                }
              //`ID TYPE`, `ID NUMBER`
              (Emgrid1.DataSource as DataTable).DefaultView.RowFilter = String.Format(" `email` LIKE '%" + Txteseaqrch.Text + "%' or `PHONE NUMBER` LIKE '%" + Txteseaqrch.Text + "%'  or `ADDRESS` LIKE '%" + Txteseaqrch.Text + "%' or  `FULL NAME` LIKE '%" + Txteseaqrch.Text + "%' ");
                //    (Gridcus.DataSource as DataTable).DefaultView.RowFilter =
            }
            catch (Exception p)
            {
                MessageBox.Show(p.Message);
            }
        }

        private void Dashupsch_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (Dashupgrid.DataSource == null)
                {
                    MessageBox.Show("Please Load Items");
                    //Btnuplcud.Visible = true;
                    return;
                }
             //`ID TYPE`, `ID NUMBER`
             (Dashupgrid.DataSource as DataTable).DefaultView.RowFilter = String.Format(" `STAFF ID` LIKE '%" + Dashupsch.Text + "%' or `email` LIKE '%" + Dashupsch.Text + "%' or `PHONE NUMBER` LIKE '%" + Dashupsch.Text + "%' or  `ADDRESS` LIKE '%" + Dashupsch.Text + "%' or  `FULL NAME` LIKE '%" + Dashupsch.Text + "%' ");
                //    (Gridcus.DataSource as DataTable).DefaultView.RowFilter =
            }
            catch (Exception p)
            {
                MessageBox.Show(p.Message);
            }
        }

        private void Dashupgrid_Click(object sender, EventArgs e)
        {
            try
            {
                Byte[] imgs = (Byte[])Dashupgrid.CurrentRow.Cells[0].Value;
                MemoryStream mk = new MemoryStream(imgs);

                //Txtupsex.Visible = true;
                Emupimage.Image = Image.FromStream(mk);
                Emupid.Text = Dashupgrid.CurrentRow.Cells[1].Value.ToString();
                Emupstid.Text = Dashupgrid.CurrentRow.Cells[2].Value.ToString();
                Emupfnaqme.Text = Dashupgrid.CurrentRow.Cells[3].Value.ToString();
                Emupgender.Text = Dashupgrid.CurrentRow.Cells[4].Value.ToString();
                Emupphone.Text = Dashupgrid.CurrentRow.Cells[5].Value.ToString();
               
                Emuputype.Text = Dashupgrid.CurrentRow.Cells[6].Value.ToString();
                Emupemail.Text = Dashupgrid.CurrentRow.Cells[7].Value.ToString();
                Emupaddress.Text = Dashupgrid.CurrentRow.Cells[8].Value.ToString();
                Emupaccess.Text = Dashupgrid.CurrentRow.Cells[9].Value.ToString();
                //Emupdepart.Text = Dashupgrid.CurrentRow.Cells[15].Value.ToString();
                //Emupshift.Text = Dashupgrid.CurrentRow.Cells[14].Value.ToString();

                if (Emupgender.Text == "Male")
                {
                    Emupmale.Checked = true;
                }
                else if (Emupgender.Text == "Female")
                {
                    Emupfemale.Checked = true;
                }
            }


            catch(Exception p)
            {

                MessageBox.Show(p.Message);


            }
        }

        private void Emupmale_Click(object sender, EventArgs e)
        {
            Emupgender.Text = "Male";
        }

        private void Emupfemale_Click(object sender, EventArgs e)
        {
            Emupgender.Text = "Female";
        }

        private void Emupdate_Click(object sender, EventArgs e)
        {
            if (Emupaccess.Text == "")
            {
                MessageBox.Show("please select access type", "Empty field required", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Emupaccess.Focus();
                return;
            }

            if (Emupstid.Text == "")
            {
                MessageBox.Show("please select employee first", "Empty field required", MessageBoxButtons.OK, MessageBoxIcon.Information);
                // Emupstid.Focus();
                return;
            }
            else if (Emupfnaqme.Text == "")
            {
                MessageBox.Show("please Add full name", "Empty field required", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Emupfnaqme.Focus();
                return;
            }
            else if (Emupgender.Text == "")
            {
                MessageBox.Show("please Add gender ", "Empty field required", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Emupgender.Focus();
                return;
            }
            else if (Emupphone.Text == "")
            {
                MessageBox.Show("please Add phone number", "Empty field required", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Emupphone.Focus();
                return;
            }
            //if (Emupidid.Text == null)
            //{
            //    MessageBox.Show("please select Identity type", "Empty field required", MessageBoxButtons.OK, MessageBoxIcon.Information);
            //    Emupidid.Focus();
            //    return;
            //}
            //if (Emupdepart.Text == null || Emupdepart.Text == "")
            //{
            //    MessageBox.Show("please select department", "Empty field required", MessageBoxButtons.OK, MessageBoxIcon.Information);
            //    Emupdepart.Focus();
            //    return;
            //}
            //if (Emupshift.Text == null || Emupshift.Text == "")
            //{
            //    MessageBox.Show("please select shift type", "Empty field required", MessageBoxButtons.OK, MessageBoxIcon.Information);
            //    Emupshift.Focus();
            //    return;
            //}
            //else if (Emupidnum.Text == "")
            //{
            //    MessageBox.Show("please Add identity number#", "Empty field required", MessageBoxButtons.OK, MessageBoxIcon.Information);
            //    Emupidnum.Focus();
            //    return;
            //}


            else if (Emupaddress.Text == "")
            {
                MessageBox.Show("please Add address", "Empty field required", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Emupaddress.Focus();
                return;
            }
            else if (Emupaccess.Text == "NONE" )
            {
                MessageBox.Show("please select access type", "Empty field required", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Emupaccess.Focus();
                return;
            }
            else if (Emuputype.Text == "")
            {
                MessageBox.Show("please select user type", "Empty field required", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Emuputype.Focus();
                return;
            }

            else if (Emupemail.Text == "")
            {
                MessageBox.Show("please enter email", "Empty field required", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Emupemail.Focus();
                return;
            }






            if (Emuplable.Text != "Image Uploaded")
            {
                DialogResult kk = MessageBox.Show("Do You want to continue without changing image?", "Change Image", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                Emuplable.ForeColor = Color.Red;
                if (kk == DialogResult.No)
                {

                    OpenFileDialog opfsa = new OpenFileDialog();
                    opfsa.Filter = "choose image(*.JPG;*.PNG;*.GIF)|*.jpg;*.png;*.gif";
                    if (opfsa.ShowDialog() == DialogResult.OK)
                    {
                        this.Emupimage.Image = Image.FromFile(opfsa.FileName);
                        img = Image.FromFile(opfsa.FileName);
                        //Txt_source.Text = opfsa.FileName;
                        Addupdate();
                        Emuplable.Text = "Image Uploaded";



                    }
                        new Thread(() =>
                        {
                            //Thread.Sleep(1000);

                            // doing the update
                            try
                            {



                                MemoryStream mk = new MemoryStream();
                                Emupimage.Image.Save(mk, ImageFormat.Png);
                                byte[] img = mk.ToArray();
                                //MySqlConnection conQQs = new MySqlConnection("SERVER=db4free.net;PORT=3306;DATABASE=banitest1;UID=mrklen;PWD=2468101214;old guids=true");
                                // MySqlConnection conQQs = new MySqlConnection("SERVER=sql2.freemysqlhosting.net;PORT=3306;DATABASE=sql2343909;UID=sql2343909;PWD=qR2!kG6*;old guids=true");
                                // MySqlConnection conQQs = new MySqlConnection("SERVER=db4free.net;PORT=3306;DATABASE=worktest1;UID=mrklen2;PWD=3e429684;old guids=true");





                                Invoke((MethodInvoker)delegate
                                {
                                    if (Application.OpenForms.OfType<Pwait>().Count() == 1)
                                        Application.OpenForms.OfType<Pwait>().First().Close();
                                    Pwait Up = new Pwait();
                                    Up.Waitmesage.Text = "Updating...\r\nPlease Wait...";
                                    Up.Show();

                                });


                                MySqlConnection conQQs = new MySqlConnection(Connect.ConnectionString());
                                conQQs.Open();
                                MySqlCommand cmd1;
                                cmd1 = conQQs.CreateCommand();
                                cmd1.CommandText = "UPDATE `staff` SET `IMAGE`=@img,`STAFF ID`=@aa,`FULL NAME`=@bb,`GENDER`=@cc," +
                                    "`PHONE NUMBER`=@dd,`USER TYPE`=@gg" +
                                    ",`EMAIL`=@hh,`ADDRESS`=@ii,`ACCESS TYPE`=@jj WHERE ID    ='" + Emupid.Text + "'";
                                //SET IMAGE=-1,EMPLOYEE_ID=-2,FULL_NAME=-3,GENDER=-4,DATE_OF_BIRTH=-5,POSITION=-6,CONpTACT=-7,ADDRESS=-8,EMAIL=-9,NEXT_OF_KIN_NAME=-10,NEXT_OF_KIN_NUMERBR=-11,USERNAME=-12,PASSWORD=-13 WHERE 1

                                //`IMAGE`, `EMPLOYEE ID`, `FULLNAME`, `SEX`, `AGE`, `EMAIL`, `PERSONAL TELEPHONE`, `OFFICE TELEPHONE`, `EMERGENCY CONTACT`, `NATIONALITY`, `ID TYPE`, `NATIONAL ID`, `CURRENT PLAC OF WORK`, `YEARS OF EXPERIENCE`, `PIN`, `USERNAME`, `PASSWORD`, `ACCESS TYPE`, `OCCUPATIONAL ROLE`

                                cmd1.Parameters.AddWithValue("@img", img);
                                cmd1.Parameters.AddWithValue("@aa", Emupstid.Text);
                                cmd1.Parameters.AddWithValue("@bb", Emupfnaqme.Text);
                                cmd1.Parameters.AddWithValue("@cc", Emupgender.Text);
                                cmd1.Parameters.AddWithValue("@dd", Emupphone.Text);
                                Invoke((MethodInvoker)delegate
                                {
                            //        cmd1.Parameters.AddWithValue("@ee", Emupidid.Text);
                                    cmd1.Parameters.AddWithValue("@gg", Emuputype.Text);
                                    cmd1.Parameters.AddWithValue("@jj", Emupaccess.Text);
                             //       cmd1.Parameters.AddWithValue("@shift", Emupshift.Text);
                             //      cmd1.Parameters.AddWithValue("@dep", Emupdepart.Text);
                                });
                              //  cmd1.Parameters.AddWithValue("@ff", Emupidnum.Text);
                                cmd1.Parameters.AddWithValue("@hh", Emupemail.Text);
                                cmd1.Parameters.AddWithValue("@ii", Emupaddress.Text);
                               // cmd1.Parameters.AddWithValue("@appr", Emname.Text);

                                int klen = cmd1.ExecuteNonQuery();

                                if (klen > 0)
                                {
                                    // MessageBox.Show("null");
                                    // return;


                                    //MessageBox.Show("Updated Successfully", "UPDATED", MessageBoxButtons.OK, MessageBoxIcon.Information);


                                    Invoke((MethodInvoker)delegate
                                    {
                                        if (Application.OpenForms.OfType<Pwait>().Count() == 1)
                                            Application.OpenForms.OfType<Pwait>().First().Close();

                                        Emupstid.Clear();
                                        Emupgender.Clear();
                                        Emupfnaqme.Clear();
                                        Emupaddress.Clear();
                                    //    Emupidnum.Clear();
                                     //   Emupidnum.Clear();
                                        Emupphone.Clear();
                                        Emupemail.Clear();

                                        Emupmale.Checked = false;
                                        Emupfemale.Checked = false;
                                        Emuplable.Text = "Click on image\r\n to Add image";
                                        Emuplable.ForeColor = Color.FromArgb(92, 122, 89);
                                        Emuputype.Text = null;
                                     //   Emupidid.Text = null;
                                     ///   Emupshift.Text = null;
                                       // Emupdepart.Text = null;
                                        Emupaccess.Text = null;
                                        Emupimage.Image = Properties.Resources.Dashreg;
                                        Dashupgrid.DataSource = null;
                                    });

                                    Messagebx MS = new Messagebx();
                                    MS.ShowDialog();

                                }
                            }
                            catch (Exception k)
                            {
                                Invoke((MethodInvoker)delegate
                                {
                                    if (Application.OpenForms.OfType<Pwait>().Count() == 1)
                                        Application.OpenForms.OfType<Pwait>().First().Close();


                                });
                                //  MessageBox.Show("Updated Unsuccessfully please Try again!", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                MessageBox.Show(k.Message);

                            }

                        }).Start();




                    //return;


                }
                else if (kk == DialogResult.Yes)
                {

                    new Thread(() =>
                    {
                        //Thread.Sleep(1000);

                        // doing the update
                        try
                        {



                            MemoryStream mk = new MemoryStream();
                            Emupimage.Image.Save(mk, ImageFormat.Png);
                            byte[] img = mk.ToArray();
                            //MySqlConnection conQQs = new MySqlConnection("SERVER=db4free.net;PORT=3306;DATABASE=banitest1;UID=mrklen;PWD=2468101214;old guids=true");
                            // MySqlConnection conQQs = new MySqlConnection("SERVER=sql2.freemysqlhosting.net;PORT=3306;DATABASE=sql2343909;UID=sql2343909;PWD=qR2!kG6*;old guids=true");
                            // MySqlConnection conQQs = new MySqlConnection("SERVER=db4free.net;PORT=3306;DATABASE=worktest1;UID=mrklen2;PWD=3e429684;old guids=true");





                            Invoke((MethodInvoker)delegate
                            {
                                if (Application.OpenForms.OfType<Pwait>().Count() == 1)
                                    Application.OpenForms.OfType<Pwait>().First().Close();
                                Pwait Up = new Pwait();
                                Up.Waitmesage.Text = "Updating...\r\nPlease Wait...";
                                Up.Show();

                            });


                            MySqlConnection conQQs = new MySqlConnection(Connect.ConnectionString());
                            conQQs.Open();
                            MySqlCommand cmd1;
                            cmd1 = conQQs.CreateCommand();
                            cmd1.CommandText = "UPDATE `staff` SET `IMAGE`=@img,`STAFF ID`=@aa,`FULL NAME`=@bb,`GENDER`=@cc," +
                                     "`PHONE NUMBER`=@dd,`USER TYPE`=@gg" +
                                     ",`EMAIL`=@hh,`ADDRESS`=@ii,`ACCESS TYPE`=@jj WHERE ID    ='" + Emupid.Text + "'";
                            //SET IMAGE=-1,EMPLOYEE_ID=-2,FULL_NAME=-3,GENDER=-4,DATE_OF_BIRTH=-5,POSITION=-6,CONpTACT=-7,ADDRESS=-8,EMAIL=-9,NEXT_OF_KIN_NAME=-10,NEXT_OF_KIN_NUMERBR=-11,USERNAME=-12,PASSWORD=-13 WHERE 1

                            //`IMAGE`, `EMPLOYEE ID`, `FULLNAME`, `SEX`, `AGE`, `EMAIL`, `PERSONAL TELEPHONE`, `OFFICE TELEPHONE`, `EMERGENCY CONTACT`, `NATIONALITY`, `ID TYPE`, `NATIONAL ID`, `CURRENT PLAC OF WORK`, `YEARS OF EXPERIENCE`, `PIN`, `USERNAME`, `PASSWORD`, `ACCESS TYPE`, `OCCUPATIONAL ROLE`

                            cmd1.Parameters.AddWithValue("@img", img);
                            cmd1.Parameters.AddWithValue("@aa", Emupstid.Text);
                            cmd1.Parameters.AddWithValue("@bb", Emupfnaqme.Text);
                            cmd1.Parameters.AddWithValue("@cc", Emupgender.Text);
                            cmd1.Parameters.AddWithValue("@dd", Emupphone.Text);
                            Invoke((MethodInvoker)delegate
                            {
                                //        cmd1.Parameters.AddWithValue("@ee", Emupidid.Text);
                                cmd1.Parameters.AddWithValue("@gg", Emuputype.Text);
                                cmd1.Parameters.AddWithValue("@jj", Emupaccess.Text);
                                //       cmd1.Parameters.AddWithValue("@shift", Emupshift.Text);
                                //      cmd1.Parameters.AddWithValue("@dep", Emupdepart.Text);
                            });
                            //  cmd1.Parameters.AddWithValue("@ff", Emupidnum.Text);
                            cmd1.Parameters.AddWithValue("@hh", Emupemail.Text);
                            cmd1.Parameters.AddWithValue("@ii", Emupaddress.Text);


                            int klen = cmd1.ExecuteNonQuery();

                            if (klen > 0)
                            {


                                //MessageBox.Show("Updated Successfully", "UPDATED", MessageBoxButtons.OK, MessageBoxIcon.Information);


                                Invoke((MethodInvoker)delegate
                                {
                                    if (Application.OpenForms.OfType<Pwait>().Count() == 1)
                                        Application.OpenForms.OfType<Pwait>().First().Close();

                                    Emupstid.Clear();
                                    Emupgender.Clear();
                                    Emupfnaqme.Clear();
                                    Emupaddress.Clear();
                               //     Emupidnum.Clear();
                                //    Emupidnum.Clear();
                                    Emupphone.Clear();
                                    Emupemail.Clear();

                                    Emupmale.Checked = false;
                                    Emupfemale.Checked = false;
                                    Emuplable.Text = "Click on image\r\n to Add image";
                                    Emuplable.ForeColor = Color.FromArgb(92, 122, 89);
                                    Emuputype.Text = null;
                                  //  Emupshift.Text = null;
                                   // Emupdepart.Text = null;
                                    Emupimage.Image = Properties.Resources.Dashreg;
                                    Dashupgrid.DataSource = null;
                                });

                                Messagebx MS = new Messagebx();
                                MS.ShowDialog();
                                // MessageBox.Show("null");
                                //return;
                            }
                        }
                        catch (Exception k)
                        {
                            Invoke((MethodInvoker)delegate
                            {
                                if (Application.OpenForms.OfType<Pwait>().Count() == 1)
                                    Application.OpenForms.OfType<Pwait>().First().Close();


                            });
                            //  MessageBox.Show("Updated Unsuccessfully please Try again!", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            MessageBox.Show(k.Message);

                        }

                    }).Start();

                }


            }

            if (Emuplable.Text == "Image Uploaded")
            {

                //MessageBox.Show("uploads");
                new Thread(() =>
                {
                    //Thread.Sleep(1000);

                    // doing the update
                    try
                    {



                        MemoryStream mk = new MemoryStream();
                        Emupimage.Image.Save(mk, ImageFormat.Png);
                        byte[] img = mk.ToArray();
                        //MySqlConnection conQQs = new MySqlConnection("SERVER=db4free.net;PORT=3306;DATABASE=banitest1;UID=mrklen;PWD=2468101214;old guids=true");
                        // MySqlConnection conQQs = new MySqlConnection("SERVER=sql2.freemysqlhosting.net;PORT=3306;DATABASE=sql2343909;UID=sql2343909;PWD=qR2!kG6*;old guids=true");
                        // MySqlConnection conQQs = new MySqlConnection("SERVER=db4free.net;PORT=3306;DATABASE=worktest1;UID=mrklen2;PWD=3e429684;old guids=true");





                        Invoke((MethodInvoker)delegate {
                            if (Application.OpenForms.OfType<Pwait>().Count() == 1)
                                Application.OpenForms.OfType<Pwait>().First().Close();
                            Pwait Up = new Pwait();
                            Up.Waitmesage.Text = "Updating...\r\nPlease Wait...";
                            Up.Show();

                        });


                        MySqlConnection conQQs = new MySqlConnection(Connect.ConnectionString());
                        conQQs.Open();
                        MySqlCommand cmd1;
                        cmd1 = conQQs.CreateCommand();
                        cmd1.CommandText = "UPDATE `staff` SET `IMAGE`=@img,`STAFF ID`=@aa,`FULL NAME`=@bb,`GENDER`=@cc," +
                                     "`PHONE NUMBER`=@dd,`USER TYPE`=@gg" +
                                     ",`EMAIL`=@hh,`ADDRESS`=@ii,`ACCESS TYPE`=@jj WHERE ID    ='" + Emupid.Text + "'";
                        //SET IMAGE=-1,EMPLOYEE_ID=-2,FULL_NAME=-3,GENDER=-4,DATE_OF_BIRTH=-5,POSITION=-6,CONpTACT=-7,ADDRESS=-8,EMAIL=-9,NEXT_OF_KIN_NAME=-10,NEXT_OF_KIN_NUMERBR=-11,USERNAME=-12,PASSWORD=-13 WHERE 1

                        //`IMAGE`, `EMPLOYEE ID`, `FULLNAME`, `SEX`, `AGE`, `EMAIL`, `PERSONAL TELEPHONE`, `OFFICE TELEPHONE`, `EMERGENCY CONTACT`, `NATIONALITY`, `ID TYPE`, `NATIONAL ID`, `CURRENT PLAC OF WORK`, `YEARS OF EXPERIENCE`, `PIN`, `USERNAME`, `PASSWORD`, `ACCESS TYPE`, `OCCUPATIONAL ROLE`

                        cmd1.Parameters.AddWithValue("@img", img);
                        cmd1.Parameters.AddWithValue("@aa", Emupstid.Text);
                        cmd1.Parameters.AddWithValue("@bb", Emupfnaqme.Text);
                        cmd1.Parameters.AddWithValue("@cc", Emupgender.Text);
                        cmd1.Parameters.AddWithValue("@dd", Emupphone.Text);
                        Invoke((MethodInvoker)delegate
                        {
                            //        cmd1.Parameters.AddWithValue("@ee", Emupidid.Text);
                            cmd1.Parameters.AddWithValue("@gg", Emuputype.Text);
                            cmd1.Parameters.AddWithValue("@jj", Emupaccess.Text);
                            //       cmd1.Parameters.AddWithValue("@shift", Emupshift.Text);
                            //      cmd1.Parameters.AddWithValue("@dep", Emupdepart.Text);
                        });
                        //  cmd1.Parameters.AddWithValue("@ff", Emupidnum.Text);
                        cmd1.Parameters.AddWithValue("@hh", Emupemail.Text);
                        cmd1.Parameters.AddWithValue("@ii", Emupaddress.Text);


                        int klen = cmd1.ExecuteNonQuery();

                        if (klen > 0)
                        {

                            //MessageBox.Show("Updated Successfully", "UPDATED", MessageBoxButtons.OK, MessageBoxIcon.Information);


                            Invoke((MethodInvoker)delegate
                            {
                                if (Application.OpenForms.OfType<Pwait>().Count() == 1)
                                    Application.OpenForms.OfType<Pwait>().First().Close();

                                Emupstid.Clear();
                                Emupgender.Clear();
                                Emupfnaqme.Clear();
                                Emupaddress.Clear();
                                //Emupidnum.Clear();
                                //Emupidnum.Clear();
                                Emupphone.Clear();
                                Emupemail.Clear();

                                Emupmale.Checked = false;
                                Emupfemale.Checked = false;
                                Emuplable.Text = "Click on image\r\n to Add image";
                                Emuplable.ForeColor = Color.FromArgb(92, 122, 89);
                                Emuputype.Text = null;
                               // Emupidid.Text = null;
                                Emupaccess.Text = null;
                                //Emupdepart.Text = null;
                                //Emupshift.Text = null;
                                //Emupshift.Text = null;
                                Emupimage.Image = Properties.Resources.Dashreg;
                                Dashupgrid.DataSource = null;
                            });

                            Messagebx MS = new Messagebx();
                            MS.ShowDialog();

                        }
                    }
                    catch (Exception k)
                    {
                        Invoke((MethodInvoker)delegate {
                            if (Application.OpenForms.OfType<Pwait>().Count() == 1)
                                Application.OpenForms.OfType<Pwait>().First().Close();


                        });
                        //  MessageBox.Show("Updated Unsuccessfully please Try again!", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        MessageBox.Show(k.Message);

                    }

                }).Start();



            }
        }

        private void Emupimage_Click(object sender, EventArgs e)
        {

            try
            {
                OpenFileDialog opfsa = new OpenFileDialog();
                opfsa.Filter = "choose image(*.JPG;*.PNG;*.GIF)|*.jpg;*.png;*.gif";
                if (opfsa.ShowDialog() == DialogResult.OK)
                {
                    this.Emupimage.Image = Image.FromFile(opfsa.FileName);
                    img = Image.FromFile(opfsa.FileName);
                    //Txt_source.Text = opfsa.FileName;
                    Addupdate();
                    Emuplable.Text = "Image Uploaded";
                }
            }
            catch
            {
                MessageBox.Show("Image Upload Unsuccessful, Please try again.", "Upload Error", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }
        }

        private void Addinvent_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Settitle.Text = "ADD SETTINGS";
            bunifuPages8.SelectedTab = tabPage30;
        }

        private void Updateinvent_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Settitle.Text = "UPDATE SETTINGS";
            bunifuPages8.SelectedTab = tabPage31;
        }

        private void Btnupivlocrf_Click(object sender, EventArgs e)
        {
            if (Application.OpenForms.OfType<Pwait>().Count() == 1)
                Application.OpenForms.OfType<Pwait>().First().Close();
            Pwait mk = new Pwait();
            mk.Waitmesage.Text = "Refreshing\r\nPlease Wait...";
            mk.Show();
            new Thread(() =>
            {


                try
                {

                    //Dashupgrid.Visible = true;
                    MySqlConnection copa = new MySqlConnection(Connect.ConnectionString());
                    copa.Open();
                    MySqlCommand cmd1;
                    cmd1 = copa.CreateCommand();
                    cmd1.CommandText = "SELECT  LOCATION FROM inventoryloc ";
                    ////    // cmds.CommandText = "SELECT * FROM employee WHERE CONCAT(Employee_ID, FULL_NAME) LIKE '%" + valuess + "%'";


                    MySqlDataAdapter Adptot = new MySqlDataAdapter(cmd1);
                    DataTable tbq = new DataTable();
                    Adptot.Fill(tbq);
                    Invoke((MethodInvoker)delegate
                    {
                        if (Application.OpenForms.OfType<Pwait>().Count() == 1)
                            Application.OpenForms.OfType<Pwait>().First().Close();

                        upivlocgrid.DataSource = tbq;
                    });
                }
                catch (Exception p)
                {
                    Invoke((MethodInvoker)delegate
                    {
                        if (Application.OpenForms.OfType<Pwait>().Count() == 1)
                            Application.OpenForms.OfType<Pwait>().First().Close();

                    });
                    MessageBox.Show(p.Message);
                }
            }).Start();
        }
        string invencat = "", invenloc = "", invenbin = "", recname = "";
        private void Btnupinvensave_Click(object sender, EventArgs e)
        {
            Edate.ResetText();
            if (Txtupinvenname.Text == "")
            {
                MessageBox.Show("please search data to update");
                Txtupinvenname.Focus();
                return;
            }
            if (invencat == "")
            {
                MessageBox.Show("please search data to update");
                //Txtupinvenname.Focus();
                return;
            }

            if (Application.OpenForms.OfType<Pwait>().Count() == 1)
                Application.OpenForms.OfType<Pwait>().First().Close();
            Pwait mk = new Pwait();
            mk.Waitmesage.Text = "Updating\r\nPlease Wait...";
            mk.Show();
            new Thread(() =>
            {



                try
                {
                    MySqlConnection conQQs = new MySqlConnection(Connect.ConnectionString());
                    conQQs.Open();
                    MySqlCommand cmd2;
                    cmd2 = conQQs.CreateCommand();
                    cmd2.CommandText = "UPDATE inventorycat SET `CATEGORY`=@SSL WHERE  `CATEGORY`  = '" + invencat + "'";




                    // cmd1.Parameters.AddWithValue("@bb", NEWQUANT);
                    cmd2.Parameters.AddWithValue("@SSL", Txtupinvenname.Text);




                    int kks = cmd2.ExecuteNonQuery();

                    if (kks > 0)
                    {
                        // Edate.ResetText();
                        string TITLE = Dashinfo.Text + " / " + "  UPDATE INVENTORY CATEGORY";
                        string desc = "CHANGED INVENTORY CATEGORY '" + recname + "' \r\n  TO '" + Txtupinvenname.Text + "' ";
                        // MessageBox.Show("dones");
                        //MySqlConnection copa = new MySqlConnection(Connect.ConnectionString());
                        //copa.Open();
                        //MySqlCommand cmd1;
                        //cmd1 = copa.CreateCommand();
                        cmd2.CommandText = "INSERT INTO `tracktrace`(`TITTLE`, `DESCRIPTION`, `EMPLOYEE NAME`, `DATE`, `TIME`) VALUES" +
                "(@axD,@ax1, @cxA,@ddA,@axsA)";

                        cmd2.Parameters.AddWithValue("@axD", TITLE);
                        cmd2.Parameters.AddWithValue("@ax1", desc);
                        cmd2.Parameters.AddWithValue("@cxA", Emname.Text);
                        cmd2.Parameters.AddWithValue("@ddA", Edate.Value.ToString("yyyy-M-d"));
                        cmd2.Parameters.AddWithValue("@axsA", Edate.Value.ToString("hh:mm:ss"));
                        int cks = cmd2.ExecuteNonQuery();

                        if (cks > 0)
                        {

                            cmd2.CommandText = "select category from inventorycat ";
                            MySqlDataAdapter Adptot = new MySqlDataAdapter(cmd2);
                            DataTable tbq = new DataTable();
                            Adptot.Fill(tbq);



                            Invoke((MethodInvoker)delegate
                            {
                                if (Application.OpenForms.OfType<Pwait>().Count() == 1)
                                    Application.OpenForms.OfType<Pwait>().First().Close();
                                Messagebx MS = new Messagebx();
                                MS.ShowDialog();
                                Upinvengrid.DataSource = tbq;
                                Txtupinvenname.Clear();
                                invencat = "";

                            });


                        }

                    }


                }
                catch (Exception p)
                {
                    Invoke((MethodInvoker)delegate
                    {
                        if (Application.OpenForms.OfType<Pwait>().Count() == 1)
                            Application.OpenForms.OfType<Pwait>().First().Close();

                    });
                    MessageBox.Show(p.Message);
                }
            }).Start();
        }

        private void Btnupivlocsave_Click(object sender, EventArgs e)
        {
            Edate.ResetText();

            if (Txtupivlocname.Text == "")
            {
                MessageBox.Show("please search data to update");
                Txtupinvenname.Focus();
                return;
            }
            if (invenloc == "")
            {
                MessageBox.Show("please search data to update");
                //Txtupinvenname.Focus();
                return;
            }

            if (Application.OpenForms.OfType<Pwait>().Count() == 1)
                Application.OpenForms.OfType<Pwait>().First().Close();
            Pwait mk = new Pwait();
            mk.Waitmesage.Text = "Updating\r\nPlease Wait...";
            mk.Show();
            new Thread(() =>
            {


                try
                {
                    MySqlConnection conQQs = new MySqlConnection(Connect.ConnectionString());
                    conQQs.Open();
                    MySqlCommand cmd2;
                    cmd2 = conQQs.CreateCommand();
                    cmd2.CommandText = "UPDATE inventoryloc SET `location`=@SSL WHERE  `location`  = '" + invenloc + "'";




                    // cmd1.Parameters.AddWithValue("@bb", NEWQUANT);
                    cmd2.Parameters.AddWithValue("@SSL", Txtupivlocname.Text);




                    int kks = cmd2.ExecuteNonQuery();

                    if (kks > 0)
                    {
                        //Edate.ResetText();
                        string TITLE = Dashinfo.Text + " / " + "UPDATE INVENTORY LOCATION";
                        string desc = "CHANGED INVENTORY LOCATION NAME '" + recname + "'  \r\n  TO '" + Txtupivlocname.Text + "' ";
                        // MessageBox.Show("dones");
                        //MySqlConnection copa = new MySqlConnection(Connect.ConnectionString());
                        //copa.Open();
                        //MySqlCommand cmd1;
                        //cmd1 = copa.CreateCommand();
                        cmd2.CommandText = "INSERT INTO `tracktrace`(`TITTLE`, `DESCRIPTION`, `EMPLOYEE NAME`, `DATE`, `TIME`) VALUES" +
                "(@ax,@ax1, @cxA,@ddA,@axsA)";

                        cmd2.Parameters.AddWithValue("@ax", TITLE);
                        cmd2.Parameters.AddWithValue("@ax1", desc);
                        cmd2.Parameters.AddWithValue("@cxA", Emname.Text);
                        cmd2.Parameters.AddWithValue("@ddA", Edate.Value.ToString("yyyy-M-d"));
                        cmd2.Parameters.AddWithValue("@axsA", Edate.Value.ToString("hh:mm:ss"));
                        int cks = cmd2.ExecuteNonQuery();
                        if (cks > 0)
                        {

                            cmd2.CommandText = "select location from inventoryloc ";
                            MySqlDataAdapter Adptot = new MySqlDataAdapter(cmd2);
                            DataTable tbq = new DataTable();
                            Adptot.Fill(tbq);


                            Invoke((MethodInvoker)delegate
                            {
                                if (Application.OpenForms.OfType<Pwait>().Count() == 1)
                                    Application.OpenForms.OfType<Pwait>().First().Close();

                                Messagebx MS = new Messagebx();
                                MS.ShowDialog();
                                upivlocgrid.DataSource = tbq;
                                Txtupivlocname.Clear();
                                invenloc = "";
                            });

                        }
                    }

                }
                catch (Exception p)
                {
                    Invoke((MethodInvoker)delegate
                    {
                        if (Application.OpenForms.OfType<Pwait>().Count() == 1)
                            Application.OpenForms.OfType<Pwait>().First().Close();

                    });

                    MessageBox.Show(p.Message);
                }
            }).Start();
        }

        private void Txtupivenbinsch_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (upivenbingrid.DataSource == null)
                {
                    MessageBox.Show("Please Load Items");
                    //Btnuplcud.Visible = true;
                    return;
                }
  //`ID TYPE`, `ID NUMBER`
         (upivenbingrid.DataSource as DataTable).DefaultView.RowFilter = String.Format(" `SHELVE/BIN` LIKE '%" + Txtupivenbinsch.Text + "%' ");
                //    (Gridcus.DataSource as DataTable).DefaultView.RowFilter =
            }
            catch (Exception p)
            {
                MessageBox.Show(p.Message);
            }
        }

        private void Btnupivenbinsave_Click(object sender, EventArgs e)
        {
            Edate.ResetText();
            if (Txtupivenbinname.Text == "")
            {
                MessageBox.Show("please search data to update");
                Txtupivenbinname.Focus();
                return;
            }
            if (invenbin == "")
            {
                MessageBox.Show("please search data to update");
                //Txtupinvenname.Focus();
                return;
            }

            if (Application.OpenForms.OfType<Pwait>().Count() == 1)
                Application.OpenForms.OfType<Pwait>().First().Close();
            Pwait mk = new Pwait();
            mk.Waitmesage.Text = "Updating\r\nPlease Wait...";
            mk.Show();
            new Thread(() =>
            {

                try
                {
                    MySqlConnection conQQs = new MySqlConnection(Connect.ConnectionString());
                    conQQs.Open();
                    MySqlCommand cmd2;
                    cmd2 = conQQs.CreateCommand();
                    cmd2.CommandText = "UPDATE inventorybin SET `SHELVE/BIN`=@SSL WHERE  `SHELVE/BIN`  = '" + invenbin + "'";




                                // cmd1.Parameters.AddWithValue("@bb", NEWQUANT);
                                cmd2.Parameters.AddWithValue("@SSL", Txtupivenbinname.Text);




                    int kks = cmd2.ExecuteNonQuery();
                    if (kks > 0)
                    {
                                    //Edate.ResetText();
                                    string TITLE = Dashinfo.Text + " / " + "  UPDATE INVENTORY SHELVE/BIN";
                        string desc = "CHANGED INVENTROY SHELVE/BIN NAMED '" + recname + "' \r\n TO '" + Txtupivenbinname.Text + "' ";
                                    // MessageBox.Show("dones");
                                    //MySqlConnection copa = new MySqlConnection(Connect.ConnectionString());
                                    //copa.Open();
                                    //MySqlCommand cmd1;
                                    //cmd1 = copa.CreateCommand();
                                    cmd2.CommandText = "INSERT INTO `tracktrace`(`TITTLE`, `DESCRIPTION`, `EMPLOYEE NAME`, `DATE`, `TIME`) VALUES" +
                            "(@axD,@ax1, @cxA,@ddA,@axsA)";

                        cmd2.Parameters.AddWithValue("@axD", TITLE);
                        cmd2.Parameters.AddWithValue("@ax1", desc);
                        cmd2.Parameters.AddWithValue("@cxA", Emname.Text);
                        cmd2.Parameters.AddWithValue("@ddA", Edate.Value.ToString("yyyy-M-d"));
                        cmd2.Parameters.AddWithValue("@axsA", Edate.Value.ToString("hh:mm:ss"));
                        int cks = cmd2.ExecuteNonQuery();

                        if (cks > 0)
                        {


                            cmd2.CommandText = "select `SHELVE/BIN` from inventorybin ";
                            MySqlDataAdapter Adptot = new MySqlDataAdapter(cmd2);
                            DataTable tbq = new DataTable();
                            Adptot.Fill(tbq);



                            Invoke((MethodInvoker)delegate
                            {
                                if (Application.OpenForms.OfType<Pwait>().Count() == 1)
                                    Application.OpenForms.OfType<Pwait>().First().Close();

                                Messagebx MS = new Messagebx();
                                MS.ShowDialog();
                                upivenbingrid.DataSource = tbq;
                                Txtupivenbinname.Clear();
                                invenbin = "";
                            });

                        }


                    }


                }
                catch (Exception p)
                {
                    Invoke((MethodInvoker)delegate
                    {
                        if (Application.OpenForms.OfType<Pwait>().Count() == 1)
                            Application.OpenForms.OfType<Pwait>().First().Close();

                    });
                    MessageBox.Show(p.Message);
                }

            }).Start();
        }

        private void Btnupivenbinrf_Click(object sender, EventArgs e)
        {
            if (Application.OpenForms.OfType<Pwait>().Count() == 1)
                Application.OpenForms.OfType<Pwait>().First().Close();
            Pwait mk = new Pwait();
            mk.Waitmesage.Text = "Refreshing\r\nPlease Wait...";
            mk.Show();
            new Thread(() =>
            {


                try
                {

                    //Dashupgrid.Visible = true;
                    MySqlConnection copa = new MySqlConnection(Connect.ConnectionString());
                    copa.Open();
                    MySqlCommand cmd1;
                    cmd1 = copa.CreateCommand();
                    cmd1.CommandText = "SELECT  `SHELVE/BIN` FROM inventorybin ";
                    ////    // cmds.CommandText = "SELECT * FROM employee WHERE CONCAT(Employee_ID, FULL_NAME) LIKE '%" + valuess + "%'";


                    MySqlDataAdapter Adptot = new MySqlDataAdapter(cmd1);
                    DataTable tbq = new DataTable();
                    Adptot.Fill(tbq);
                    Invoke((MethodInvoker)delegate
                    {
                        if (Application.OpenForms.OfType<Pwait>().Count() == 1)
                            Application.OpenForms.OfType<Pwait>().First().Close();

                        upivenbingrid.DataSource = tbq;
                    });
                }
                catch (Exception p)
                {
                    Invoke((MethodInvoker)delegate
                    {
                        if (Application.OpenForms.OfType<Pwait>().Count() == 1)
                            Application.OpenForms.OfType<Pwait>().First().Close();

                    });
                    MessageBox.Show(p.Message);
                }

            }).Start();
        }

        private void Upinvengrid_Click(object sender, EventArgs e)
        {
            try
            {


                invencat = Upinvengrid.CurrentRow.Cells[0].Value.ToString();

                MessageBox.Show("you have selected " + invencat + " ");
                //Lnodays.Focus();
                //return;

                Txtupinvenname.Text = Upinvengrid.CurrentRow.Cells[0].Value.ToString();
                recname = Upinvengrid.CurrentRow.Cells[0].Value.ToString();
                ////MessageBox.Show(reference);
                Txtupinvenname.Focus();
                Txtupinvenname.SelectAll();
            }
            catch (Exception P)
            {
                MessageBox.Show(P.Message);
            }
        }

        private void Ibtnsearch_Click(object sender, EventArgs e)
        {
            if (Application.OpenForms.OfType<Pwait>().Count() == 1)
                Application.OpenForms.OfType<Pwait>().First().Close();
            Pwait mk = new Pwait();
            mk.Waitmesage.Text = "Searching\r\nPlease Wait...";
            mk.Show();
            new Thread(() =>
            {



                try
                {

                    MySqlConnection copa = new MySqlConnection(Connect.ConnectionString());
                    copa.Open();
                    MySqlCommand cmd1;
                    cmd1 = copa.CreateCommand();
                    cmd1.CommandText = "SELECT * FROM inventory where `QUANTITY LEFT` < '" + Isquan.Text +"' ";

                    MySqlDataAdapter Adptot = new MySqlDataAdapter(cmd1);
                    DataTable tbq = new DataTable();
                    Adptot.Fill(tbq);
                    Invoke((MethodInvoker)delegate {

                        if (Application.OpenForms.OfType<Pwait>().Count() == 1)
                            Application.OpenForms.OfType<Pwait>().First().Close();

                        Igrids.DataSource = tbq;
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

        private void UpinvenQS_KeyPress(object sender, KeyPressEventArgs e)
        {




            try
            {
                if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) &&
                    (e.KeyChar != '.') &&
                    (e.KeyChar != ','))
                {

                    //UpinvenQS.Text;

                    e.Handled = true;




                }





                //lunch = LUNCHP * NODAYS;

                // UpinvenQL.Text = string.Format("{0:n}", double.Parse(UpinvenQL.Text));



            }
            catch (Exception p)
            {
                MessageBox.Show(p.Message);
            }
        }

        private void UpinvenQS_TextChanged(object sender, EventArgs e)
        {
            //if (UpinvenQS.Text == "")
            //{
            //   // UpinvenQS.Text = "0";

            //}
            //else
            //{
            //    try
            //    {
            //    double QP = Convert.ToDouble(Upinveninquan.Text);
            //    double QS = Convert.ToDouble(UpinvenQS.Text);
            //    double TQ = Convert.ToDouble(UpinvenQSC.Text);
            //    double TU = Convert.ToDouble(Upinvenuprice.Text);


            //        double QL = 0;
            //        double Qs = 0;

            //        QL = QP - QS;
            //        Qs = TU * QS;
            //        //double sop = PQUAN * TTLS;
            //        UpinvenQL.Text = QL.ToString();
            //        UpinvenQSC.Text = Qs.ToString();

            //    }
            //    catch(Exception p)
            //    {
            //        MessageBox.Show(p.Message);
            //        //UpinvenQS.Text = "0";
            //    }
            //}
        }

        private void Upinveninquan_TextChanged(object sender, EventArgs e)
        {
            //if (Upinveninquan.Text == "")
            //{
            //    // UpinvenQS.Text = "0";

            //}
            //else
            //{
            //    try
            //    {
            //        double QP = Convert.ToDouble(Upinveninquan.Text);
            //        double QS = Convert.ToDouble(UpinvenTTL.Text);
            //        //double TQ = Convert.ToDouble(UpinvenQSC.Text);
            //        double TU = Convert.ToDouble(Upinvenuprice.Text);


            //        double QL = 0;
            //        //double Qs = 0;

            //        QL = QP * TU;
            //    // Qs = TU * QS;
            //    //double sop = PQUAN * TTLS;
            //    UpinvenTTL.Text = QL.ToString();
            //        //UpinvenQSC.Text = Qs.ToString();

            //    }
            //    catch (Exception p)
            //    {
            //        MessageBox.Show(p.Message);
            //        //UpinvenQS.Text = "0";
            //    }
            //}
        }

        private void Upinvenrf_Click(object sender, EventArgs e)
        {

            Upsload.Visible = true;

            new Thread(() =>
            {
                //Thread.Sleep(1000);


                //Invoke((MethodInvoker)delegate
                //{
                //    if (Application.OpenForms.OfType<Pwait>().Count() == 1)
                //        Application.OpenForms.OfType<Pwait>().First().Close();
                //    Pwait Up = new Pwait();
                //    Up.Waitmesage.Text = "Updating...\r\nPlease Wait...";
                //    Up.Show();

                //});


                try
                {
                    MySqlConnection copas = new MySqlConnection(Connect.ConnectionString());
                    copas.Open();
                    MySqlCommand cmd11;
                    cmd11 = copas.CreateCommand();
                    cmd11.CommandText = "SELECT  `SHELVE/BIN` FROM `inventorybin`";
                    MySqlDataAdapter Adptot1 = new MySqlDataAdapter(cmd11);
                    DataTable tbq1 = new DataTable();
                    Adptot1.Fill(tbq1);
                    Invoke((MethodInvoker)delegate {
                        Upinvenshielve.DataSource = tbq1;
                        Upinvenshielve.DisplayMember = "SHELVE/BIN";
                        Upinvenshielve.Text = "";

                        Upsload.Visible = false;
                    });
                    //Bkgrid1.DataSource = tbq;
                    // MessageBox.Show("Refresh successfully");
                }
                catch (Exception p)
                {
                    Upsload.Visible = false;
                    MessageBox.Show(p.Message);
                }
            }).Start();
        }

        private void Upinvenlocrf_Click(object sender, EventArgs e)
        {
            Uplload.Visible = true;
            new Thread(() =>
            {
                //Thread.Sleep(1000);




                try
                {
                    MySqlConnection copas = new MySqlConnection(Connect.ConnectionString());
                    copas.Open();
                    MySqlCommand cmd11;
                    cmd11 = copas.CreateCommand();
                    cmd11.CommandText = "SELECT  `location` FROM `inventoryloc`";
                    MySqlDataAdapter Adptot1 = new MySqlDataAdapter(cmd11);
                    DataTable tbq1 = new DataTable();
                    Adptot1.Fill(tbq1);
                    Invoke((MethodInvoker)delegate {
                        if (Application.OpenForms.OfType<Pwait>().Count() == 1)
                            Application.OpenForms.OfType<Pwait>().First().Close();

                        Upinvenloc.DataSource = tbq1;
                        Upinvenloc.DisplayMember = "location";
                        Upinvenloc.Text = "";
                        Uplload.Visible = false;
                    });
                    //Bkgrid1.DataSource = tbq;
                    //  MessageBox.Show("Refresh successfully");
                }
                catch (Exception p)
                {
                    Invoke((MethodInvoker)delegate {
                    
                    Uplload.Visible = false;
                    });

                    MessageBox.Show(p.Message);
                }
            }).Start();
        }

        private void Upinvencarrf_Click(object sender, EventArgs e)
        {

            Upcload.Visible = true;

            new Thread(() =>
            {
                //Thread.Sleep(1000);


                //Invoke((MethodInvoker)delegate
                //{
                //    if (Application.OpenForms.OfType<Pwait>().Count() == 1)
                //        Application.OpenForms.OfType<Pwait>().First().Close();
                //    Pwait Up = new Pwait();
                //    Up.Waitmesage.Text = "Updating...\r\nPlease Wait...";
                //    Up.Show();

                //});


                try
                {
                    MySqlConnection copas = new MySqlConnection(Connect.ConnectionString());
                    copas.Open();
                    MySqlCommand cmd11;
                    cmd11 = copas.CreateCommand();
                    cmd11.CommandText = "SELECT  `category` FROM `inventorycat`";
                    MySqlDataAdapter Adptot1 = new MySqlDataAdapter(cmd11);
                    DataTable tbq1 = new DataTable();
                    Adptot1.Fill(tbq1);
                    Invoke((MethodInvoker)delegate {
                        Upinvencat.DataSource = tbq1;
                        Upinvencat.DisplayMember = "category";
                        Upinvencat.Text = "";

                        Upcload.Visible = false;
                    });
                    //Bkgrid1.DataSource = tbq;
                    // MessageBox.Show("Refresh successfully");
                }
                catch (Exception p)
                {

                    Invoke((MethodInvoker)delegate {
                    
                    Upcload.Visible = false;
                    });

                    MessageBox.Show(p.Message);
                }
            }).Start();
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
            if(copydata != null)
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

        private void Psales_Click(object sender, EventArgs e)
        {
            Dashinfo.Text = "SALES REPORT";
            bunifuPages1.SelectedTab = tabPage12;
        }

        private void Chartstyle_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (Chartstyle.Text == "PIE")
            {
                chart3.Series["Years"].ChartType = SeriesChartType.Pie;
            }
            else if (Chartstyle.Text == "BAR")
            {
                chart3.Series["Years"].ChartType = SeriesChartType.Bar;
            }
            else if (Chartstyle.Text == "LINE")
            {
                chart3.Series["Years"].ChartType = SeriesChartType.Line;

            }
            else if (Chartstyle.Text == "RANGECOLUMN")
            {
                chart3.Series["Years"].ChartType = SeriesChartType.RangeColumn;
            }
            else if (Chartstyle.Text == "DOUGHNUT")
            {
                chart3.Series["Years"].ChartType = SeriesChartType.Doughnut;
            }
            else if (Chartstyle.Text == "RANGEBAR")
            {
                chart3.Series["Years"].ChartType = SeriesChartType.RangeBar;
            }
            else if (Chartstyle.Text == "Area")
            {
                chart3.Series["Years"].ChartType = SeriesChartType.Area;
            }
        }

        private void Lesstext_KeyPress(object sender, KeyPressEventArgs e)
        {
            try
            {

                if (!char.IsControl(e.KeyChar)
         && !char.IsDigit(e.KeyChar))
                {
                    e.Handled = true;
                }

                // FOR ONE WITH A DOT AND A COMMA
                //if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) &&
                //    (e.KeyChar != '.') &&
                //    (e.KeyChar != ','))
                //{
                //    e.Handled = true;
                //}
                //else
                //{
                //    Error1.Visible = false;
                //}

            }
            catch (Exception param)
            {
                MessageBox.Show(param.Message);
            }
        }

        private void Lessrf_Click(object sender, EventArgs e)
        {
            if (Application.OpenForms.OfType<Pwait>().Count() == 1)
                Application.OpenForms.OfType<Pwait>().First().Close();
            Pwait mk = new Pwait();
            mk.Waitmesage.Text = "Searching\r\nPlease Wait...";
            mk.Show();
            new Thread(() =>
            {



                try
                {

                    MySqlConnection copa = new MySqlConnection(Connect.ConnectionString());
                    copa.Open();
                    MySqlCommand cmd1;
                    cmd1 = copa.CreateCommand();
                    cmd1.CommandText = "SELECT `PRODUCT NAME`, `QUANTITY LEFT`, `UNIT PRICE`, `TOTAL`, `CATEGORY` FROM inventory where `QUANTITY LEFT` < '" + Lesstext.Text + "' ";

                    MySqlDataAdapter Adptot = new MySqlDataAdapter(cmd1);
                    DataTable tbq = new DataTable();
                    Adptot.Fill(tbq);
                    Invoke((MethodInvoker)delegate {

                        if (Application.OpenForms.OfType<Pwait>().Count() == 1)
                            Application.OpenForms.OfType<Pwait>().First().Close();

                        Qlessgrid.DataSource = tbq;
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

        private void Prosale_Click(object sender, EventArgs e)
        {
            if (Application.OpenForms.OfType<Sales>().Count() == 1)
                Application.OpenForms.OfType<Sales>().First().Close();
            Sales se = new Sales();
            se.Emname.Text = Displayname.Text;
            se.Simage.Image = Displaypic1.Image;
            se.Show();
        }





        private void Expirys_Click(object sender, EventArgs e)
        {
            expiry();
        }

        private void Btnrfatt_Click(object sender, EventArgs e)
        {
            if (Application.OpenForms.OfType<Pwait>().Count() == 1)
                Application.OpenForms.OfType<Pwait>().First().Close();
            Pwait mk = new Pwait();
            mk.Waitmesage.Text = "Please Wait...";
            mk.Show();

            new Thread(() =>
            {
                ///Thr

                try
                {
                    // MySqlConnection copas = new MySqlConnection(Connect.ConnectionString());
                    //copas.Open();
                    //    MySqlCommand cmd11;
                    //    cmd11 = copas.CreateCommand();
                    //    cmd11.CommandText = "SELECT * FROM staff";
                    //    MySqlDataAdapter Adptot1 = new MySqlDataAdapter(cmd11);
                    //    DataTable tbq1 = new DataTable();
                    //   // int klen = Adptot2.Fill(tbq1);
                    //    Invoke((MethodInvoker)delegate
                    //    {
                    //        //Numpic.Visible = false;

                    //        if (Application.OpenForms.OfType<Pwait>().Count() == 1)
                    //            Application.OpenForms.OfType<Pwait>().First().Close();

                    //        Adptot1.Fill(tbq1);
                    //        //Bkgrid1.DataSource = tbq;
                    //        Attddown.DataSource = tbq1;
                    //        Attddown.DisplayMember = "FULL NAME";
                    //        Attddown.Text = "";
                    //        //Adptot2.Fill(tbq);
                    //        //Attengrid.DataSource = tbq;

                    //    });

                    MySqlConnection copas = new MySqlConnection(Connect.ConnectionString());
                    copas.Open();
                    MySqlCommand cmd1;
                    cmd1 = copas.CreateCommand();
                    cmd1.CommandText = "SELECT * FROM register_j";
                    MySqlDataAdapter Adptot2 = new MySqlDataAdapter(cmd1);
                    DataTable tbq = new DataTable();
                    Adptot2.Fill(tbq);
                    Invoke((MethodInvoker)delegate
                    {
                        //Numpic.Visible = false;

                        if (Application.OpenForms.OfType<Pwait>().Count() == 1)
                            Application.OpenForms.OfType<Pwait>().First().Close();

                        //Adptot1.Fill(tbq1);
                        ////Bkgrid1.DataSource = tbq;
                        //Attddown.DataSource = tbq1;
                        //Attddown.DisplayMember = "FULL NAME";
                        //Attddown.Text = "";
                        Attengrid.DataSource = tbq;

                    });
                }

                catch (Exception p)
                {
                    Invoke((MethodInvoker)delegate
                    {
                        // Numpic.Visible = false;
                        if (Application.OpenForms.OfType<Pwait>().Count() == 1)
                            Application.OpenForms.OfType<Pwait>().First().Close();

                    });
                    MessageBox.Show(p.Message);
                }


            }).Start();
        }

        private void Attschem_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (Attengrid.DataSource == null)
                {
                    MessageBox.Show("Please Load Items");
                    //Btnuplcud.Visible = true;
                    return;
                }
              //`ID TYPE`, `ID NUMBER`
              (Attengrid.DataSource as DataTable).DefaultView.RowFilter = String.Format(" `EMPLOYEE_ID` LIKE '%" + Attschem.Text + "%' or `FULL_NAME` LIKE '%" + Attschem.Text + "%' or `LOG OUT TIME` LIKE '%" + Attschem.Text + "%' or `USER_TYPE` LIKE '%" + Attschem.Text + "%' ");
                //    `EMPLOYEE_ID``FULL_NAME``USER_TYPE``LOG OUT TIME` or `LOCATION` LIKE '%" + Txtivensearchs.Text + "%' or  `SHILVE/BIN` LIKE '%" + Txtivensearchs.Text + "%' or `RECIEVED FROM` LIKE '%" + Txtivensearchs.Text + "%' 
            }
            catch (Exception p)
            {
                MessageBox.Show(p.Message);
            }
        }

        private void Attendate_ValueChanged(object sender, EventArgs e)
        {
            try
            {
                if (Attengrid.DataSource == null)
                {
                    MessageBox.Show("Please Refresh Items");
                    //Btnuplcud.Visible = true;
                    return;
                }
           //`ID TYPE`, `ID NUMBER`  `EVENT NAME`, `COMPANY NAME`, `INVOICE NUMBER`, `PAYMENT TYPE`, `TOTAL AMOUNT`, `AMOUNT PAID`, `BALANCE`, `DATE CREATED`
           //`CATEGORY`, `PV NUMBER`, `CHEQUE OR RECIEPT`, `PURPOSE`, `AMOUNT`, `COMPANY NAME`, `ADDRESS`, `NUMBER`, `RECIEVED BY`, `ISSUED BY`, `ISSUE DATE
           (Attengrid.DataSource as DataTable).DefaultView.RowFilter = String.Format(" DATE= '" + Attendate.Text + "'  ");
                //    (Gridcus.DataSource as DataTable).DefaultView.RowFilter =
            }
            catch (Exception p)
            {
                MessageBox.Show(p.Message);
            }
        }

        private void Proatt_Click(object sender, EventArgs e)
        {
            Dashinfo.Text = "ATTENDANCE";
            bunifuPages1.SelectedTab = tabPage14;
        }

        private void Deleteinv_Click(object sender, EventArgs e)
        {
            if (Upexpide == "")
            {
                MessageBox.Show("Please select items to edit");
                //  Expupcat.Focus();
                return;
            }

            else if (Upinvenpname.Text == "")
            {
                MessageBox.Show("please enter product name", "Empty field required", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Upinvenpname.Focus();
                return;
            }
            else
            {

         



            new Thread(() =>
            {
                //Thread.Sleep(1000);


                Invoke((MethodInvoker)delegate
                {
                    if (Application.OpenForms.OfType<Pwait>().Count() == 1)
                        Application.OpenForms.OfType<Pwait>().First().Close();
                    Pwait Up = new Pwait();
                    Up.Waitmesage.Text = "Deleting...\r\nPlease Wait...";
                    Up.Show();

                    
                });

                Invoke((MethodInvoker)delegate
                {
                    if (Application.OpenForms.OfType<Pwait>().Count() == 1)
                        Application.OpenForms.OfType<Pwait>().First().Close();
                 
                });
                DialogResult ks = MessageBox.Show("YOU ARE DELETING INVENTORY WITH PRODUCT NAME '"+ Upinvenpname.Text +"' " +
              "\r\n ARE YOU SURE YOU WANT TO PROCEED?", "PLEASE READ THROUGH BEFORE YOU PROCEED!", MessageBoxButtons.YesNo);

                if(ks == DialogResult.Yes)
                {


                    try
                    {

                        MySqlConnection conQQs = new MySqlConnection(Connect.ConnectionString());
                        conQQs.Open();
                        MySqlCommand cmd1;
                        cmd1 = conQQs.CreateCommand();
                        cmd1.CommandText = "DELETE FROM `inventory` WHERE `ID`  ='" + Upexpide + "'";
                        // `QUANTITY PURCHASED`,`QUANTITY SOLD`, `QUANTITY SOLD COST`, `QUANTITY LEFT`

                        int kks = cmd1.ExecuteNonQuery();

                        if (kks > 0)
                        {
                            string TITLE = Dashinfo.Text + " / " + "DELETE INVENTORY";
                            string desc = "DELETED INVENTORY WITH PRODUCT NAME  \r\n '" + Upinvenpname.Text + "'  ";

                            cmd1.CommandText = "INSERT INTO `tracktrace`(`TITTLE`, `DESCRIPTION`, `EMPLOYEE NAME`, `DATE`, `TIME`) VALUES" +
                                "(@ax,@ax1, @cx,@ddS,@axs)";

                            cmd1.Parameters.AddWithValue("@ax", TITLE);
                            cmd1.Parameters.AddWithValue("@ax1", desc);
                            cmd1.Parameters.AddWithValue("@cx", Emname.Text);
                            cmd1.Parameters.AddWithValue("@ddS", Edate.Value.ToString("yyyy-M-d"));
                            cmd1.Parameters.AddWithValue("@axs", Edate.Value.ToString("hh:mm:ss"));

                            int cks = cmd1.ExecuteNonQuery();

                            if (cks > 0)
                            {

                                cmd1.CommandText = "SELECT `ID`, `PRODUCT CODE`, `PRODUCT NAME`, `DESCRIPTION`, `QUANTITY PURCHASED`, `UNIT PRICE`, `TOTAL`," +
                   " `QUANTITY SOLD`, `QUANTITY SOLD COST`, `QUANTITY LEFT`, `CATEGORY`, `LOCATION`, `SHILVE/BIN`, `PRODUCTION DATE`, `BEST BEFORE` FROM `inventory`";
                                MySqlDataAdapter Adptot1 = new MySqlDataAdapter(cmd1);
                                DataTable tbq1 = new DataTable();
                                Adptot1.Fill(tbq1);


                                Invoke((MethodInvoker)delegate {
                                    if (Application.OpenForms.OfType<Pwait>().Count() == 1)
                                        Application.OpenForms.OfType<Pwait>().First().Close();
                                    Gridinvent.DataSource = tbq1;
                                    Messagebx MS = new Messagebx();
                                    MS.ShowDialog();


                                    Upexpide = "";
                                    Upinvenshielve.Text = null;
                                    Upinvencat.Text = null;
                                    Upinvenloc.Text = null;
                                    Upinvenloc.Text = null;
                                    Upinvenpname.Clear();
                                    Txtupdes.Clear();
                                    UpinvenQL.Text = "0";
                                    UpinvenTTL.Text = "0";
                                    UpinvenQS.Text = "0";
                                    Upinvenpcode.Clear();
                                    Upinveninquan.Clear();
                                    Upinvenuprice.Clear();
                                    UpinvenRECIEVE.Clear();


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

                }
                else
                {
                    Invoke((MethodInvoker)delegate
                    {
                        if (Application.OpenForms.OfType<Pwait>().Count() == 1)
                            Application.OpenForms.OfType<Pwait>().First().Close();

                    });
                    return;
                }

            }).Start();
        }
    }

        private void Displaypic1_Click(object sender, EventArgs e)
        {
            Form1 fs = new Form1();
            fs.ShowDialog();
        }

        private void ADMIN_FormClosing(object sender, FormClosingEventArgs e)
        {


            new Thread(() =>
            {

            try
            {
                String dates = DateTime.UtcNow.ToString("yyyy-M-d");
                String TIME = DateTime.UtcNow.ToString("hh:mm:ss");
                MySqlConnection con1 = new MySqlConnection(Connect.ConnectionString());

                con1.Open();
                MySqlCommand cmd1;
                cmd1 = con1.CreateCommand();
                //INSERT INTO add_patient (PATIENT_ID, FULL_NAME, GENDER, DATE_OF_BIRTH, AGE, MARITAL_STATUS, EMAIL, CONTACT, CITY, RESIDENCIAL_ADDRESS) VALUES (, , , , , , , , , )
                //SELECT * FROM `register_j` WHERE `STATUS`,`LOG OUT TIME``ID`,`ID`
                cmd1.CommandText = "UPDATE register_j SET `LOG OUT TIME`=@QP,`STATUS`=@TT WHERE  `ID`  = '" + Program.regid + "'";
               // cmd1.Parameters.AddWithValue("@QP", Cal);
                cmd1.Parameters.AddWithValue("@QP", TIME);
                cmd1.Parameters.AddWithValue("@TT", "OFFLINE");

               int KO =  cmd1.ExecuteNonQuery();
                if (KO > 0)
                {
                    Application.Exit();

                }
            }
            catch(Exception p)
            {
                MessageBox.Show(p.Message);
            }



            }).Start();



        }

        private void Ssum_Click(object sender, EventArgs e)
        {
            Double sum1 = 0;
            for (int i = 0; i < Sgrid.Rows.Count; i++)
            {
                sum1 += Convert.ToDouble(Sgrid.Rows[i].Cells[5].Value);

            }
            Stotal.Text = sum1.ToString();
            Stotal.Text = string.Format("{0:n}", double.Parse(Stotal.Text));
        }

        private void Inexport_Click(object sender, EventArgs e)
        {
            Igrids.SelectAll();

            DataObject copydata = Igrids.GetClipboardContent();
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

        private void Reexport_Click(object sender, EventArgs e)
        {
            Irecgrid.SelectAll();

            DataObject copydata = Irecgrid.GetClipboardContent();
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

        private void Csearchall_Click(object sender, EventArgs e)
        {
            if (Application.OpenForms.OfType<Pwait>().Count() == 1)
                Application.OpenForms.OfType<Pwait>().First().Close();
            Pwait mk = new Pwait();
            mk.Waitmesage.Text = "Filtering Inventory\r\nPlease Wait...";
            mk.Show();
            new Thread(() =>
            {



                try
                {

                    MySqlConnection copa = new MySqlConnection(Connect.ConnectionString());
                    copa.Open();
                    MySqlCommand cmd1;
                    cmd1 = copa.CreateCommand();
                    cmd1.CommandText = "SELECT `PRODUCT NAME`,CATEGORY,`QUANTITY PURCHASED`, `QUANTITY SOLD`,`QUANTITY LEFT` FROM inventory  ";

                    MySqlDataAdapter Adptot = new MySqlDataAdapter(cmd1);
                    DataTable tbq = new DataTable();
                    Adptot.Fill(tbq);
                    Invoke((MethodInvoker)delegate {

                        if (Application.OpenForms.OfType<Pwait>().Count() == 1)
                            Application.OpenForms.OfType<Pwait>().First().Close();

                        Cgrid.DataSource = tbq;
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

        private void Repissrep_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Reptittle.Text = "INVENTORY LIST";
            bunifuPages2.SelectedTab = tabPage13;
        }

        private void Csearch_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (Cgrid.DataSource == null)
                {
                    MessageBox.Show("Please Load Items");
                    //Btnuplcud.Visible = true;
                    return;
                }
              //`ID TYPE`, `ID NUMBER`
              (Cgrid.DataSource as DataTable).DefaultView.RowFilter = String.Format(" `PRODUCT NAME` LIKE '%" + Csearch.Text + "%'  ");
                //                 (Irecgrid.DataSource as DataTable).DefaultView.RowFilter = String.Format(" `EMPLOYEE NAME` LIKE '%" + Irecsearch.Text + "%' or `PRODUCT NAME` LIKE '%" + Irecsearch.Text + "%' or `PRODUCT CODE` LIKE '%" + Irecsearch.Text + "%' or `RECIEVED FROM` LIKE '%" + Irecsearch.Text + "%' ");

            }
            catch (Exception p)
            {
                MessageBox.Show(p.Message);
            }
        }

        private void Ccload_Click(object sender, EventArgs e)
        {
            //Sheload.Visible = true;

            new Thread(() =>
            {
                //Thread.Sleep(1000);


                //Invoke((MethodInvoker)delegate
                //{
                //    if (Application.OpenForms.OfType<Pwait>().Count() == 1)
                //        Application.OpenForms.OfType<Pwait>().First().Close();
                //    Pwait Up = new Pwait();
                //    Up.Waitmesage.Text = "Updating...\r\nPlease Wait...";
                //    Up.Show();

                //});


                try
                {
                    MySqlConnection copas = new MySqlConnection(Connect.ConnectionString());
                    copas.Open();
                    MySqlCommand cmd11;
                    cmd11 = copas.CreateCommand();
                    cmd11.CommandText = "SELECT  `category` FROM `inventorycat`";
                    MySqlDataAdapter Adptot1 = new MySqlDataAdapter(cmd11);
                    DataTable tbq1 = new DataTable();
                    Adptot1.Fill(tbq1);
                    Invoke((MethodInvoker)delegate
                    {
                        if (Application.OpenForms.OfType<Pwait>().Count() == 1)
                            Application.OpenForms.OfType<Pwait>().First().Close();
                        Cccat.DataSource = tbq1;
                        Cccat.DisplayMember = "category";
                        Cccat.Text = "";
                        //Catload.Visible = false;
                    });
                    //Bkgrid1.DataSource = tbq;
                    // MessageBox.Show("Refresh successfully");
                }
                catch (Exception p)
                {
                   // Sheload.Visible = false;
                    MessageBox.Show(p.Message);
                }
            }).Start();
        }

        private void Ccsearch_Click(object sender, EventArgs e)
        {

            if(Cccat.Text == null)
            {
                MessageBox.Show("Please select category first", "Category Field Requird",MessageBoxButtons.OK,MessageBoxIcon.Information);
                return;
            }



            if (Application.OpenForms.OfType<Pwait>().Count() == 1)
                Application.OpenForms.OfType<Pwait>().First().Close();
            Pwait mk = new Pwait();
            mk.Waitmesage.Text = "Filtering Inventory\r\nPlease Wait...";
            mk.Show();
            new Thread(() =>
            {



                try
                {

                    MySqlConnection copa = new MySqlConnection(Connect.ConnectionString());
                    copa.Open();
                    MySqlCommand cmd1;
                    cmd1 = copa.CreateCommand();
                    cmd1.CommandText = "SELECT `PRODUCT NAME`,CATEGORY,`QUANTITY PURCHASED`, `QUANTITY SOLD`,`QUANTITY LEFT` FROM inventory WHERE CATEGORY = '" + Cccat.Text +"' ";

                    MySqlDataAdapter Adptot = new MySqlDataAdapter(cmd1);
                    DataTable tbq = new DataTable();
                    Adptot.Fill(tbq);
                    Invoke((MethodInvoker)delegate {

                        if (Application.OpenForms.OfType<Pwait>().Count() == 1)
                            Application.OpenForms.OfType<Pwait>().First().Close();

                        Ccgrid.DataSource = tbq;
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

        private void Cexp_Click(object sender, EventArgs e)
        {
            Cgrid.SelectAll();

            DataObject copydata = Cgrid.GetClipboardContent();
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

        private void Ccexp_Click(object sender, EventArgs e)
        {
            Ccgrid.SelectAll();

            DataObject copydata = Ccgrid.GetClipboardContent();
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

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void ADMIN_Load(object sender, EventArgs e)
        {
            //MessageBox.Show(Program.regid);
            Referesh();
            Getmonths();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            //RenderChart1();
        }

        private void Txtupivlocsch_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (upivlocgrid.DataSource == null)
                {
                    MessageBox.Show("Please Load Items");
                    //Btnuplcud.Visible = true;
                    return;
                }
             //`ID TYPE`, `ID NUMBER`
             (upivlocgrid.DataSource as DataTable).DefaultView.RowFilter = String.Format(" `LOCATION` LIKE '%" + Txtupivlocsch.Text + "%' ");
                //    (Gridcus.DataSource as DataTable).DefaultView.RowFilter =
            }
            catch (Exception p)
            {
                MessageBox.Show(p.Message);
            }
        }

        private void upivlocgrid_Click(object sender, EventArgs e)
        {
            try
            {


                invenloc = upivlocgrid.CurrentRow.Cells[0].Value.ToString();
                recname = upivlocgrid.CurrentRow.Cells[0].Value.ToString();
                MessageBox.Show("you have selected " + invenloc + " ");
                //Lnodays.Focus();
                //return;

                Txtupivlocname.Text = upivlocgrid.CurrentRow.Cells[0].Value.ToString();
                ////MessageBox.Show(reference);
                Txtupivlocname.Focus();
                Txtupivlocname.SelectAll();
            }
            catch (Exception P)
            {
                MessageBox.Show(P.Message);
                //            }
            }   
        }

        private void upivenbingrid_Click(object sender, EventArgs e)
        {
            try
            {


                invenbin = upivenbingrid.CurrentRow.Cells[0].Value.ToString();
                recname = upivenbingrid.CurrentRow.Cells[0].Value.ToString();
                MessageBox.Show("you have selected " + invenbin + " ");
                //Lnodays.Focus();
                //return;

                Txtupivenbinname.Text = upivenbingrid.CurrentRow.Cells[0].Value.ToString();
                ////MessageBox.Show(reference);
                Txtupivenbinname.Focus();
                Txtupivenbinname.SelectAll();
            }
            catch (Exception P)
            {
                MessageBox.Show(P.Message);
            }
        }
    }
}
