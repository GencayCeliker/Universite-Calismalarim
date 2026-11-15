using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Ders5__Tarih_ve_Saat_Fonksiyonları_Timer_
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            label1.Text = DateTime.Now.ToString();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            label1.Text = DateTime.Now.ToShortDateString();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            label1.Text = DateTime.Now.ToLongDateString();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            label3.Text = DateTime.Now.Year.ToString();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            label3.Text = DateTime.Now.Month.ToString();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            label3.Text = DateTime.Now.Day.ToString();
        }
        private void button7_Click(object sender, EventArgs e)
        {
            label3.Text = DateTime.Now.Hour.ToString();
        }
        private void button8_Click(object sender, EventArgs e)
        {
            label3.Text = DateTime.Now.Minute.ToString();
        }

        private void button9_Click(object sender, EventArgs e)
        {
            label3.Text = DateTime.Now.DayOfWeek.ToString();
        }

        private void button10_Click(object sender, EventArgs e)
        {
            label3.Text = DateTime.Now.ToString("dddd");
        }

        private void button11_Click(object sender, EventArgs e)
        {
            label3.Text = DateTime.Now.ToString("MMMM");
        }

        private void button12_Click(object sender, EventArgs e)
        {
            DateTime bugun = DateTime.Now;

            label3.Text = bugun.AddDays(10).ToString("dd-MMMM-yy");
        }

        private void button13_Click(object sender, EventArgs e)
        {
            label3.Text = DateTime.Now.AddDays(-5).ToString("yyyy.MMM.dd");
        }

        private void button14_Click(object sender, EventArgs e)
        {
            DateTime bugun = DateTime.Now;

            DateTime songun = new DateTime(2025, 05, 04, 15, 38, 10);

            label4.Text = bugun.ToString("dd MMMM yyyy hh:mm:ss");
            label5.Text = songun.ToString("dd MMMM yyyy hh:mm:ss");

            TimeSpan tarihfarki = songun - bugun;
            label6.Text = "Gün Farkı:" + tarihfarki.Days.ToString();

            label7.Text = "Saat Farkı:" + tarihfarki.Hours.ToString();

            label8.Text = "Dakika Farkı:" + tarihfarki.Minutes.ToString();

            label9.Text = "Saniye Farkı:" + tarihfarki.Seconds.ToString();

        }

        private void button15_Click(object sender, EventArgs e)
        {
            label3.Text = DateTime.Now.AddDays(1487).ToString("dddd");
        }

        private void button16_Click(object sender, EventArgs e)
        {
            DateTime dg = new DateTime(2001, 8, 14);
            label3.Text = dg.ToString("dddd");
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            // interval özeelliğini 1000 yaptığımız için aşağıdaki kodları her saniye çalıştırır

            label11.Text = DateTime.Now.ToLongTimeString();

            button16.Width = button16.Width + 10;

            button15.Location= new Point(button15.Location.X+10,button15.Location.Y);   

            int sayac=int.Parse(label12.Text);

            sayac++;

            label12.Text = sayac.ToString();

            if (sayac==10)
            {
                panel1.BackColor = Color.Red;
            }

        }
    } 
}
