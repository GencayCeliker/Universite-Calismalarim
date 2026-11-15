using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ders8_DöngüÖrnekleri
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (textBox1.Text != "")
            {
                listBox1.Items.Clear();

                int sayi = int.Parse(textBox1.Text);

                for (int i = 1; i <= 10; i++)
                {
                    listBox1.Items.Add(sayi + " X " + i + " = " + sayi * i);
                }
            }
            else
            {
                MessageBox.Show("Lütfen Sayi Giriniz.");
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            int sayac = 0;
            for (int i = 1; i < 999999; i++)
            {
                int sayi = int.Parse(Microsoft.VisualBasic.Interaction.InputBox("1.Sayıyı Giriniz."));

                if (sayi!=0)  // != değil ise
                {
                    listBox1.Items.Add(sayi * sayi);
                    sayac++;
                }
                else
                {
                    break;  // döngüden çık
                }
            }
            listBox1.Items.Add("Toplam " + sayac + "adet sayı girdiniz");
        }

        private void button3_Click(object sender, EventArgs e)
        {
            listBox1.Items.Add("TEK     ÇİFT");
            listBox1.Items.Add("____________");
            for (int q = 1; q <= 20; q=q+2)
            {
                listBox1.Items.Add(q + "                       " + (q+1));
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            int toplam = 0;

            for (int i = 1; i <= 10; i++) //i++ 1 er i=i+2 2 şer
            {
                if (i!= 2 & i!= 4)
                {
                    toplam = toplam + i;
                }
            }
            MessageBox.Show("Sonuç: " + toplam);
        }

        private void button5_Click(object sender, EventArgs e)
        {
            int eb = int.Parse(Microsoft.VisualBasic.Interaction.InputBox("Sayi Giriniz."));

            for (int i = 0; i < 999999; i++)
            {
                DialogResult cevap = MessageBox.Show("Başka sayı girişi yapacakmısınız ?", "SAYI GİRİŞİ", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (cevap == DialogResult.Yes) //cevap evet ise
                {
                    int sayi = int.Parse(Microsoft.VisualBasic.Interaction.InputBox("Sayi Giriniz."));

                    if (sayi > eb) //sayı en büyük sayıdan büyükmü
                    {
                        eb = sayi;
                    }

                }
                else
                {
                    break;
                }
            }
            MessageBox.Show("EB: " + eb);

        }

        private void button6_Click(object sender, EventArgs e)
        {
            int ps = 0, pt = 0,nt = 0, ns = 0;

            for (int i = 1; i <= 10; i++)
            {
                int sayi=int.Parse(Microsoft.VisualBasic.Interaction.InputBox(i+ " . Sayıyı Giriniz."));

                if (sayi>0)
                {
                    pt = pt + sayi;
                    ps++;
                }
                else if (sayi<0)
                {
                    nt = +sayi;
                    ns++;
                }
                else //sıfırsa
                {
                    MessageBox.Show("Please zero not input!");
                    i--;
                }
            }
            listBox1.Items.Add("PT: " + pt);
            listBox1.Items.Add("NT: " + nt);
            listBox1.Items.Add("PS: " + ps);
            listBox1.Items.Add("NS: " + ns);
            listBox1.Items.Add("P0: " + pt/ps);
            listBox1.Items.Add("NO: " + nt/ns);
        }

        private void button7_Click(object sender, EventArgs e)
        {
            int f = 1;

            for (int i = 1; i <= 5; i++)
            {
                f = f * i;
            }
            listBox1.Items.Add("5 != " + f);
        }

        private void button8_Click(object sender, EventArgs e)
        {
            for (int j = 1; j <= 10; j++)
            {
                int f = 1;

                for (int i = 1; i <= j; i++)
                {
                    f = f * i;
                }
                listBox1.Items.Add(j+" != " + f);
            }
        }

        private void button9_Click(object sender, EventArgs e)
        {

        }
    }
}
