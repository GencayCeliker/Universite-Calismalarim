using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Ders_7__Döngüler_
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            for (int i = 1; i <= 10; i++)
            {
                listBox1.Items.Add(i);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            for (int i = 2; i <= 10; i=i+2)
            {
                listBox2.Items.Add(i);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            for (int i = 1; i < 10; i=i+2)
            {
                listBox3.Items.Add(i);
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            int toplam = 0;

            for (int i = 1; i <= 10; i++)
            {
                toplam = toplam + i;
                label1.Text = toplam.ToString();
            }
            listBox1.Items.Add("Toplam: " + toplam);

        }

        private void button5_Click(object sender, EventArgs e)
        {
            int toplam = 0;

            for (int i = 2; i <= 10; i=i+2)
            {
                toplam=toplam + i;
            }
            label2.Text= toplam.ToString();
            listBox2.Items.Add("Toplam: "+ toplam);
        }

        private void button6_Click(object sender, EventArgs e)
        {
            int toplam = 0;

            for (int i = 1; i < 10; i=i+2)
            {
                toplam = toplam + i;
                label3.Text = toplam.ToString();
            }
            listBox3.Items.Add("Toplam: "+toplam);
        }

        private void button7_Click(object sender, EventArgs e)
        {
            int toplam = 0;

            for (int i = 1; i <= 5; i++)
            {
                int sayi =int.Parse(Microsoft.VisualBasic.Interaction.InputBox(i +". Sayıyı Giriniz."));
                toplam = sayi + toplam;

            }
            listBox4.Items.Add("Toplam: " + toplam);
        }

        private void button8_Click(object sender, EventArgs e)
        {
            for (double i = 0; i <= 0.1; i = i + 0.01)
            {
                listBox5.Items.Add("Sayı: "+i);
            }
        }

        private void button9_Click(object sender, EventArgs e)
        {
            for (int i = 10; i >= 1; i--)
            {
                listBox6.Items.Add("Sayı: " + i);
            }
        }

        private void button10_Click(object sender, EventArgs e)
        {
            for (int i = 42; i < 80; i=i+3)
            {
                listBox7.Items.Add("Sayı: " + i);
            }
        }

        private void button11_Click(object sender, EventArgs e) //2. YOL
        {
            for (int i = 40; i < 80; i++)
            {
                if (i % 3==0)
                {
                    listBox7.Items.Add("SAYI: " + i);
                }
            }
        }

        private void button12_Click(object sender, EventArgs e)
        {
            for (int i = 1; i <= 50; i++)
            {
                if (i % 4!= 0)
                {
                    listBox8.Items.Add("SAYI: " + i);
                }
            }
        }

        private void button13_Click(object sender, EventArgs e)
        {
            for (int i = 1; i <= 10; i++)
            {
                listBox9.Items.Add("3 X " + i + " = " + 3 * i);
            }
        }
    }
}
