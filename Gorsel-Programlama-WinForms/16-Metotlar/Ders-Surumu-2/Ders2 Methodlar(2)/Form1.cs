using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Ders2_Methodlar_2_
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

        private void Selam()
        {
            MessageBox.Show("Merhaba arkadaşlar iyi dersler");
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Selam();
        }

        private void Selam2(string ad)
        {
            MessageBox.Show("OOOOO " + ad + " Bugün harika görünüyorsun :)  ");
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "")
            {
                MessageBox.Show("Lütfen isminizi yazar mısınız? ");
            }
            else
            {
                Selam2(textBox1.Text);
            }
        }
        private int KareAlanHesapla()
        {
            int karekenar=int.Parse(textBox2.Text);

            int alan = karekenar * karekenar;

            return alan;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            label1.Text = KareAlanHesapla().ToString();            
        }

        private int KareAlanBul2 (int k)
        {
            int alan = k * k;

            return alan;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            int kenar=int.Parse(textBox3.Text);

            label2.Text = KareAlanBul2(kenar).ToString();
        }

        private int DikdortgenCevre(int kk,int uk)
        {
            return (kk + kk + uk + uk);
        }

        private void button10_Click(object sender, EventArgs e)
        {
            int kısak=int.Parse(textBox4.Text);
            int uzunk=int.Parse(textBox5.Text);

            label5.Text = DikdortgenCevre(kısak, uzunk).ToString();
        }

        private void Yaz(int adet,string mesaj)
        {
            for (int i = 0; i < adet; i++)
            {
                listBox1.Items.Add(mesaj);
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            listBox1.Items.Clear();
            int a = Convert.ToInt32(numericUpDown1.Value);
            string mesaj = textBox6.Text;

            Yaz(a,mesaj);
        }

        private int Bul(int sayi)
        {
            int toplam = 0;
            for (int i = 1;i <= sayi ; i++)
            {
                toplam=toplam + i;
            }
            return toplam;
        }
        private void button6_Click(object sender, EventArgs e)
        {
            label7.Text=Bul(int.Parse(textBox7.Text)).ToString();
        }

        int[] sayilar = new int[20]; 

        //parametre almayan ve değer döndürmeyen method
        private void DiziOlustur()
        {
            Random r=new Random();

            for (int i = 0; i < 20; i++)
            {
                sayilar[i] = r.Next(1, 31);
                listBox1.Items.Add(sayilar[i]);
            }
        }
        private void button7_Click(object sender, EventArgs e)
        {
            DiziOlustur();
        }

        //parametre alan ve değer döndüren method
        private int DiziyiTopla(int[] x)
        {
            int toplam = 0;
            for (int i = 0; i < x.Length; i++)
            {
                toplam = toplam + x[i];
            }
            return toplam;
        }
        private void button11_Click(object sender, EventArgs e)
        {
            label10.Text = DiziyiTopla(sayilar).ToString();
        }

        //parametre alan ve değer döndüren method
        private decimal DiziOrtalamaBul(int[] a)
        {
            decimal toplam = DiziyiTopla(a);

            decimal ortalama = toplam / a.Length;

            return ortalama;
        }

        private void button9_Click(object sender, EventArgs e)
        {
            label9.Text=DiziOrtalamaBul(sayilar).ToString();
        }
    }
}
