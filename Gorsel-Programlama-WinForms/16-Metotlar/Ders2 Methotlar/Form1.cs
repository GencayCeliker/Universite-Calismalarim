using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Ders2_Methotlar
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
        private void Selam()//void boş
        {
            MessageBox.Show("Merhaba Arkadaşlar İyi Dersler");
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Selam();
        }
        private void Selam2(string ad)
        {

            MessageBox.Show("OOOOOOO "+ad+" Bügün Harika Görünüyorsun");
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (textBox1.Text=="")
            {
                MessageBox.Show("Lütfen Yandaki Kutucuğa İsminizi yazın");
            }
            else
            {
                Selam2(textBox1.Text);
            }
            textBox1.Clear();
            
        }
        private int KareAlanHesapla()//Geriye değer döndürecek
        {
            int karekenar = int.Parse(textBox2.Text);
            int alan = karekenar * karekenar;
            return alan;
        }
        private void button3_Click(object sender, EventArgs e)
        {
            label1.Text=KareAlanHesapla().ToString();//Sayıyı Text Özelliği veremediğiimiz için .Tostring konulur
        }
        private int Karealanbul2(int kenar)
        {
            int alan = kenar * kenar;
            return alan;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            int kenar = int.Parse(textBox3.Text);
            label2.Text = Karealanbul2(kenar).ToString();
        }
        private int dikdortgencevre(int kk,int uk)
        {
            return (kk+kk+uk+uk);
        }
        private void button5_Click(object sender, EventArgs e)
        {

            int kisakenear = int.Parse(textBox4.Text);
            int uzunkenear = int.Parse(textBox5.Text);
            label5.Text = dikdortgencevre(kisakenear, uzunkenear).ToString();
        }
        private void yaz(int adet ,string mesaj)
        {
            for (int i = 0; i < adet; i++)
            {
                listBox1.Items.Add(mesaj);
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            listBox1.Items.Clear();
            int a = Convert.ToInt32(numericUpDown1.Value);
            string mesaj = textBox6.Text;
            yaz(a,mesaj);
        }
        private int top(int say)
        {
            int top = 0;
            for (int i = 1; i <=say; i++)
            {
                top = top + i;
            }
            return top;
        }
        private void button7_Click(object sender, EventArgs e)
        {
            label7.Text = top(int.Parse(textBox7.Text)).ToString();
        }
       int[] sayilar=new int[20];

        //Paremetere alamayan ve değer döndürmeyen method
        private void olus()
       {
           Random r = new Random();
           for (int i = 0; i < 20; i++)
           {
               sayilar[i] = r.Next(1, 31);
               listBox1.Items.Add(sayilar[i]);
           }
       }

        private void button8_Click(object sender, EventArgs e)
        {
            olus();
        }
        //Paremetre alan ve değre döndüren method
        private int dizitopla(int[] x)
        {
            int top = 0;
            for (int i = 0; i < x.Length; i++)
            {
                top = top + x[i];
            }
            return top;
        }

        private void button9_Click(object sender, EventArgs e)
        {
            label8.Text = dizitopla(sayilar).ToString();

        }
        private decimal diziort(int[] y)
        {
            decimal toplam = dizitopla(y);
            decimal ort = toplam / y.Length;
            return ort;
           
        }
        private void button10_Click(object sender, EventArgs e)
        {
            label9.Text = diziort(sayilar).ToString();
        }
        private int dizicift(int[] a)
        {
            int top = 0;
            for (int i = 0; i < a.Length; i++)
            {
                int say = a[i];
                if (say % 2 == 0)
                {
                    top++;
                    listBox2.Items.Add(a[i]);
                }
            }
            return top;
        }

        private void button11_Click(object sender, EventArgs e)
        {
            label10.Text = dizicift(sayilar).ToString();
        }
    }
}
