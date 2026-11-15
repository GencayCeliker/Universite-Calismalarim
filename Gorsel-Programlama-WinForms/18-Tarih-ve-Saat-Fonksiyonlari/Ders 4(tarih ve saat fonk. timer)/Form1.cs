using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Ders_4_tarih_ve_saat_fonk.timer_
{
    public partial class Form1 : Form
    {
        private int currentLight = 0;
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            label1.Text = DateTime.Now.ToString();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            label1.Text = DateTime.Now.ToShortDateString();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            label1.Text=DateTime.Now.ToLongDateString();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            label2.Text="Bu Günün: " +DateTime.Today.Year.ToString();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            label2.Text = "Bu Günün: " + DateTime.Today.Month.ToString();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            label2.Text = "Bu Günün: " + DateTime.Today.Day.ToString();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            label2.Text = "Bu Günün: " + DateTime.Now.Hour.ToString();
        }

        private void button8_Click(object sender, EventArgs e)
        {
            label2.Text = "Bu Günün: " + DateTime.Now.Minute.ToString();
        }

        private void button9_Click(object sender, EventArgs e)
        {
            label3.Text=DateTime.Now.DayOfWeek.ToString();
        }

        private void button10_Click(object sender, EventArgs e)
        {
            label3.Text = DateTime.Now.ToString("MMM");//4 M uzun
        }

        private void button11_Click(object sender, EventArgs e)
        {
            label3.Text = DateTime.Now.ToString("dddd");
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void button12_Click(object sender, EventArgs e)
        {
            DateTime bugun = DateTime.Now;
            //label3.Text = bugun.AddDays(6).ToShortDateString();

            label3.Text=bugun.AddDays(6).ToString("|dddd | MMMM | yyy|");
        }

        private void button13_Click(object sender, EventArgs e)
        {
           
            label3.Text =DateTime.Now.AddDays(-10).ToString("dddd MMMM yyy");
        }

        private void button14_Click(object sender, EventArgs e)
        {
            DateTime bugun=DateTime.Now;  //yıl ay  gün saat dakka saniye
            DateTime songun = new DateTime(2025, 3, 30,15,25,40);
            label4.Text = "Bugün: " + bugun.ToString();
            label5.Text="Songün: "+songun.ToString();
            TimeSpan tarihfarki = songun - bugun;
            label6.Text="Gün Farkı: "+tarihfarki.Days.ToString();
            label7.Text="Saat Farkı: "+tarihfarki.Hours.ToString();
            label8.Text="Dakika Farkı: "+tarihfarki.Minutes.ToString();
            label9.Text="Saniye Farkı: "+tarihfarki.Seconds.ToString();

            
        }

        private void button15_Click(object sender, EventArgs e)
        {
            label3.Text = DateTime.Now.AddDays(1587).ToString("dddd");
            
        }

        private void button16_Click(object sender, EventArgs e)
        {
            DateTime dogumgunum = new DateTime(2006, 04, 04);
            label3.Text=dogumgunum.ToString("dddd");

        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            //her saniye ne yapmasını isteyeyim
            button16.Width = button16.Width + 10;

            label2.Text = label2.Text + " Scania";

            label10.Text = DateTime.Now.ToLongTimeString();

            label10.Location = new Point(label10.Location.X,label10.Location.Y+10);
            label11.Location = new Point(label10.Location.X, label11.Location.Y + -10);

            int sayac=int.Parse(label12.Text);

            label12.Text = (sayac+1).ToString();
        }

        private void label10_Click(object sender, EventArgs e)
        {

        }
        
        private void timer2_Tick(object sender, EventArgs e)
        {
            switch (currentLight)
            {
                case 0: 
                    panel1.BackColor = System.Drawing.Color.Red;
                    panel2.BackColor = System.Drawing.Color.Black;
                    panel3.BackColor = System.Drawing.Color.Black;
                    currentLight = 1;
                    break;

                case 1:
                    panel1.BackColor = System.Drawing.Color.Red;
                    panel2.BackColor = System.Drawing.Color.Yellow;
                    panel3.BackColor = System.Drawing.Color.Black;
                    currentLight = 2;
                    break;

                case 2: 
                    panel1.BackColor = System.Drawing.Color.Black;
                    panel2.BackColor = System.Drawing.Color.Black;
                    panel3.BackColor = System.Drawing.Color.Green;
                    currentLight = 0;
                    break;
                  
            }
        }
        private void label11_Click(object sender, EventArgs e)
        {

        }
    }


}

     

