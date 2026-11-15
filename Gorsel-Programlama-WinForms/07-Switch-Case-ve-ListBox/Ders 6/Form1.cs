using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Ders_6
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button9_Click(object sender, EventArgs e)
        {
            int sayı = int.Parse(Microsoft.VisualBasic.Interaction.InputBox("Bir Sayı Giriniz."));
            if (sayı%2==0)    //kalan 0 ise ÇİFT
            {
                listBox1.Items.Add(sayı);
            }
            if (sayı%2 !=0)  //kalan 0 değilse TEK (!=)>DEĞİLSE
            {
                listBox2.Items.Add(sayı);
            }
            if (sayı % 3 == 0)  //3 e tam Bölünür
            {
                listBox3.Items.Add(sayı);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int s1 = int.Parse(Microsoft.VisualBasic.Interaction.InputBox("1.Sayıyı Giriniz."));
            int s2 = int.Parse(Microsoft.VisualBasic.Interaction.InputBox("2.Sayıyı Giriniz."));
            int s3 = int.Parse(Microsoft.VisualBasic.Interaction.InputBox("3.Sayıyı Giriniz."));

            if (s1>s2 & s1>s3)  // sayı 1 sayı 2 den büyükse ve sayı 1 sayı 3 den büyükse
            {
                MessageBox.Show("En Büyük: " + s1);
            }
            else if (s2>s3)  //sayı 2 sayı 3 den büyükse
            {
                MessageBox.Show("En Büyük: " + s2);
            }
            else  // değilse
            {
                MessageBox.Show("En Büyük: " + s3);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            int sayi = int.Parse(Microsoft.VisualBasic.Interaction.InputBox("Bir Sayı Giriniz.(NOT:1-2-3)"));

            switch (sayi) // neyi kontrol etsin
            {
                case 1:
                    MessageBox.Show("BİR");
                    break;  // case yi kapatır

                case 2:
                    MessageBox.Show("İKİ");
                    break;  // case yi kapatır

                case 3:
                    MessageBox.Show("ÜÇ");
                    break;   // case yi kapatır

                default:  // Hiçbiri değilse
                    MessageBox.Show("1 2 3 Dışında Bir rakam girdiniz.");
                    break;  // default u kapatır
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            double s1 = double.Parse(Microsoft.VisualBasic.Interaction.InputBox("1.Sayıyı Giriniz"));
            double s2 = double.Parse(Microsoft.VisualBasic.Interaction.InputBox("2.Sayıyı Giriniz."));

            char islem=Convert.ToChar(Microsoft.VisualBasic.Interaction.InputBox("Bir işlem Giriniz ( / * - +)")); // Herhangi karakter(character) girmek için chart kullanılır örn: / * - +

            double sonuc = 0;

            switch (islem)
            {
                case '+':
                    sonuc = s1 + s2;
                    break;

                case '-':
                        sonuc = s1 - s2;
                    break;

                case '*':
                        sonuc = s1 * s2;
                    break;
                case '/':
                        sonuc = s1 / s2;
                    break;
                    
                default:
                    MessageBox.Show("Hatalı işlem girdiniz!");
                    break;
            }
            MessageBox.Show("Sonuç: " + sonuc);
        }

        private void button4_Click(object sender, EventArgs e)
        {
            char k=Convert.ToChar(textBox1.Text);

            switch (k)
            {
                case char n when (n >= '0' && n <= '9'):  //karakter 0 ile 9 arasında ise
                    MessageBox.Show("Rakam Girdiniz.");
                    break;

                case char n when (n >= 'a' && n <= 'z'):  //Karakter a ile z arasında ise
                    MessageBox.Show("Küçük Harf Girdiniz.");
                    break;

                case char n when (n >= 'A' && n <= 'Z'):  //karakter(n) A ile Z arasında ise
                    MessageBox.Show("Büyük Harf Girdiniz.");
                    break;

                default:  //hiçbiri değilse
                    MessageBox.Show("Özel Karakter Girdiniz.");
                    break;
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            int s1 = int.Parse(Microsoft.VisualBasic.Interaction.InputBox("Bir Sayı Giriniz."));
            int sonuc = (s1 * s1) + (s1*s1*s1);
            label4.Text=sonuc.ToString();
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            int s=int.Parse(textBox2.Text);

            if (s % 2==0)  //cift
            {
                radioButton2.Checked=true;
            }
            else  // TEKSE
            {
                radioButton1.Checked=true;
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            int s1 = int.Parse(Microsoft.VisualBasic.Interaction.InputBox("Bir Sayı Giriniz."));

            int sonuc = ((s1 * s1) * 3) + 5;
            label5.Text=sonuc.ToString();   
        }
    }
}
