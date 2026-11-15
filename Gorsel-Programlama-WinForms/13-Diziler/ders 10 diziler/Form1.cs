using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ders_10_diziler
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            int[] a=new int[11];// dizi tanımı

            for (int i = 0; i < 10; i++)
            {
                a[i] = i+1;
                listBox1.Items.Add("a[" + i + "]=" + a[i]);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            int[] dizi = { 2, 5, 9, 3, 7, 1, 0, 9, 7, 2, 5 };

            //listBox1.Items.Add(dizi[0]);
            //listBox1.Items.Add(dizi[1]);
            //listBox1.Items.Add(dizi[2]);
            //listBox1.Items.Add(dizi[3]);
            //listBox1.Items.Add(dizi[4]);
            //listBox1.Items.Add(dizi[5]);
            //listBox1.Items.Add(dizi[6]);

            for (int i = 0; i < 11; i++)
            {
                listBox1.Items.Add("dizi[" + i + "]=" + dizi[i]);
            }

        }

        private void button3_Click(object sender, EventArgs e)
        {
            int[] a=new int[11];

            for (int i = 0; i < 10; i=i+2)
            {
                a[i] = 1; // a dizisinin 1. elemanı
                listBox1.Items.Add("dizi[" + i + "]=" + a[i]);
                a[i+1] = -1;
                listBox1.Items.Add("dizi[" + (i+1) + "]=" + a[i+1]);

            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            int[] b=new int[11];

            Random r=new Random();

            //dizi elemanlarını oluştur ve yaz
            for (int i = 0; i < 10; i++)
            {
                b[i]=r.Next(1,51);// 1,50 arası rakam salla (en büyük 50 ise 49 oluşturur)
                listBox1.Items.Add("b[" + i + "]=" + b[i]);
            }

            //bu dizinin en küçük elemanını bul
            int ek = b[0];

            for (int i = 1; i < 10; i++) 
            {
                if (b[i]< ek) ek = b[i];
            }
            listBox1.Items.Add("EK:" + ek);

            //bu dizinin en büyük elemanını bul
            int eb = b[0];
            for (int i = 1; i < 10; i++)
            {
                if (b[i] > eb) eb = b[i];
            }
            listBox1.Items.Add("EB:" + eb);
            listBox1.Items.Add("EB,EK Toplamı: "+(ek + eb));

            //bu dizinin toplamını bul
            int toplam = 0;

            for (int i = 0; i < 10; i++)
            {
                toplam = toplam + b[i];
            }
            listBox1.Items.Add("Toplamı: " +toplam);
        }
        int[] c = new int[21];
        private void button11_Click(object sender, EventArgs e)
        {
            int ek = c[0];
            int eb = c[0];

            for (int i = 0; i < 20; i++)
            {
                if (c[i] < ek) ek = c[i];
                if (c[i] > eb) eb = c[i];

            }
            MessageBox.Show("Dizinin EK: " + ek + "Dizinin EB: " + eb);
        }
        
        private void button5_Click(object sender, EventArgs e)
        {
            Random r = new Random();

            for (int i = 0; i < 20; i++)
            {
                c[i] = r.Next(1,21);
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < 20; i++)
            {
                listBox1.Items.Add("c [" + i+" ]=" + c[i]);
            }
        }

        private void button7_Click(object sender, EventArgs e)
        {
            string cevap = "yok";

            for (int i = 0; i < 20; i++)
            {
                if (c[i]==10)
                {
                    cevap = "VAR";
                    break;
                }
            }
            MessageBox.Show("Bu dizide 10 sayısı "+cevap);
        }

        private void button9_Click(object sender, EventArgs e)
        {
            int indis=0;

            int ek = c[0];

            for (int i = 1; i < 20; i++)
            {
                if (c[i]<ek)
                {
                    ek = c[i];
                    indis = i;
                }
            }
            MessageBox.Show("bu dizinin en küçük elemanın: " + ek + " VE İNDİSİ: " + indis);
        }

        private void button8_Click(object sender, EventArgs e)
        {
            int sayac = 0;

            for (int i = 0; i < 20; i++)
            {
                if (c[i]==10)
                {
                    sayac++;
                    break;
                }
            }
            MessageBox.Show("Bu dizide " + sayac + " adet 10 sayısı var");
        }

        private void button13_Click(object sender, EventArgs e)
        {
            int ts=0,cs=0;

            for (int i = 0; i < 20; i++)
            {
                if (c[i] % 2==0)cs++;
                if (c[i] % 2!=0)ts++;

            }
            MessageBox.Show(cs+" Adet cift sayı var, " + ts + " Adet tek sayı var");
        }

        private void button12_Click(object sender, EventArgs e)
        {
            int tektop = 0, ts = 0, cifttop = 0, cs = 0;
            for (int i = 0; i < 20; i++)
            {
                if (c[i] % 2 == 0)
                {
                    cs++;
                    cifttop = cifttop + c[i];
                }
                else
                {
                    ts++;
                    tektop = tektop + c[i];
                }

            }
            listBox1.Items.Add("ÇO: " +cifttop/cs );
            listBox1.Items.Add("TO: " +tektop/ts );
        }

        private void button10_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < 20; i++)
            {
                if (c[i] % 3 == 0) label1.Text = label1.Text + c[i]+" , ";
            }
        }

        //ÖDEV
        private void button14_Click(object sender, EventArgs e)
        {
            int ctoplam = 0, ttoplam = 0;

            for (int i = 0; i < 20; i=i+2)
            {
                c[i] = i;
                ctoplam = ctoplam + c[i];
            }
            listBox1.Items.Add("Çift indis Top: "+ctoplam);
            for (int k = 1; k < 20; k=k+2)
            {
                c[k] = k;
                ttoplam = ttoplam + c[k];
            }
            listBox1.Items.Add("Tek indis Top: " + ttoplam);
        }
    }
}
