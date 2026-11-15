using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ders_12_karisikuygulama
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        int tutulansayi;
        int sayac;
        private void button1_Click(object sender, EventArgs e)
        {
            Random r= new Random(); // random oluştur
            tutulansayi = r.Next(1,101); // 1 ile 100 arası oluştur
            sayac = 10;
            label1.Text=sayac.ToString();//sayacın değeri yaz
            label3.Text = "-";
            button2.Enabled = true;
            label1.Text = "-";
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (textBox1.Text==" ")
            {
                label3.Text = "Lütfen Sayı Gir";
            }
            else
            {   
                int tahmin=int.Parse(textBox1.Text);
                if (tahmin<tutulansayi)
                {
                    label3.Text="YUKARI";
                    textBox1.Text = " ";
                    sayac--;
                    label1.Text=sayac.ToString() ;
                }
                else if(tahmin>tutulansayi)
                {
                    label3.Text = "AŞAĞI";
                    textBox1.Text = " ";
                    sayac--;
                    label1.Text=sayac.ToString() ;
                }
                else
                {
                    label3.Text = "TEBRİKLER!!! \n" +(10-sayac) + ". tahiminizde bildiniz xd";
                }
            }
            if (sayac==0)
            {
                label3.Text = "HAK YEDİN BİTTİ \n Malesef 10 tahmininde tutmadı abdest al tekrar dene!!";
                
                button2.Enabled = false;
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            label4.Text = " ";
            for (int i = 1; i <= 20; i++)
            {
                label4.Text = label4.Text + i + " - ";
            }
            string son = label4.Text;
            label4.Text=son.Substring(0,son.Length-2);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            label4.Text = " ";
            for (int i = 1; i <= 10; i++)
            {
                label4.Text= label4.Text+" 1 ,";
                label4.Text= label4.Text+" -1 ,";
            }
            string yazi=label4.Text;
            label4.Text=yazi.Substring(0,yazi.Length-1);
        }

        private void button5_Click(object sender, EventArgs e)
        {
            label4.Text = " ";
            for (int i = 1; i <= 99; i=i+2)
            {
                label4.Text = label4.Text +i+",";
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            label4.Text = " ";
            for (int i = 2; i <= 20; i = i + 2)
            {
                label4.Text = label4.Text +" 1/"+i;
            }
        }

        private void button7_Click(object sender, EventArgs e)
        {
            label4.Text = " ";
            for (int i = 1; i < 100; i++)
            {

                label4.Text = label4.Text + i+ "/" +(i+1) +" ";

                if (i % 11 == 0)
                {
                    label4.Text = label4.Text + "\n";
                }
            }

        }

        private void button8_Click(object sender, EventArgs e)
        {
            int bs = 1;
            for (int i = 3; i <= 30; i=i+3)
            {
                bs = bs * 2;    
            }
            label4.Text = "Toplam bakteri sayısı: " + bs;
        }

        private void button9_Click(object sender, EventArgs e)
        {
            int bkk= int.Parse(textBox2.Text);

            int TA= (bkk/4) * (bkk/4);

            label4.Text = "TARALI ALAN: " + TA;
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void button10_Click(object sender, EventArgs e)
        {
            int r= int.Parse(textBox3.Text);  // yarıcap

            int KA=(r*2)*(r*2); // kare alanı

            int DA = 3 * r * r; // daire alanı

            double TA=(Convert.ToDouble(KA)-Convert.ToDouble(DA))/4;
            label4.Text = "TARALI ALAN: " + TA;
        }

        private void button11_Click(object sender, EventArgs e)
        {
            int r = int.Parse(textBox4.Text);

            double BDY = 3 * (2 * r) * (2 * r) /2;

            double KDY = 3 * r * r /2;

            double TA = BDY - KDY;

            label4.Text = "Taralı Alan: " + TA;

        }

        private void button12_Click(object sender, EventArgs e)
        {
            int r = int.Parse(textBox5.Text);

            double BDA = 3 * (2 * r) * (2 * r);

            double KDA = 3 * r * r;

            double TA = (BDA - KDA)/4;

            label4.Text = "Taralı Alan: " + TA;
        }
    }
}
