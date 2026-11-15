using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Ders1_Methodlar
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

        //bir method oluşturalım
        public void selamver()
        {
            MessageBox.Show("2.Döneme Hoşgeldiniz");
            MessageBox.Show("Umarım daha çok çalışırsınız");
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            selamver();
        }
        private void button2_Click(object sender, EventArgs e)
        {
            selamver();
        }
        private void button3_Click(object sender, EventArgs e)
        {
            selamver();
        }

        //method2

        private void adimaselamver()
        {
            string isim = Microsoft.VisualBasic.Interaction.InputBox("Adınızı yazar mısınız?");

            MessageBox.Show("Oooooooo bugün harika görünüyorsun " + isim);
        }

        private void button4_Click(object sender, EventArgs e)
        {
            adimaselamver();
        }

        //method3

        private void harfsay()
        {
            string mesaj = Microsoft.VisualBasic.Interaction.InputBox("Bana bir mesaj yazarsan bende sana kaç harften oluştuğunu söylerim");

            int adet = mesaj.Length;

            MessageBox.Show("Mesajınızda " + adet + " karakter var");
        }
        private void button5_Click(object sender, EventArgs e)
        {
            harfsay();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            parametreliharfsay("elma");

            string mesaj = Microsoft.VisualBasic.Interaction.InputBox("Bir mesaj yazınız");

            parametreliharfsay(mesaj);

            parametreliharfsay(textBox1.Text);
        }

        private void parametreliharfsay(string a)
        {
            MessageBox.Show("mesajınızda " + a.Length + " adet karakter mevcut");
        }

        private void button7_Click(object sender, EventArgs e)
        {
            mesajyaz(5, "zile");
        }
        private void mesajyaz(int adet, string mesaj)
        {
            for (int i = 0; i < adet; i++)
            {
                listBox1.Items.Add((i+1) +"  " + mesaj);
            }
        }

        private void button8_Click(object sender, EventArgs e)
        {
            mesajyaz(Convert.ToInt32(numericUpDown1.Value),textBox2.Text);
        }

        //geriye değer döndüren ve parametre alan bir method
        private int karealanbul(int kenar)
        {
            int alan = kenar * kenar;

            return alan;
        }
        private void button9_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Bir kenarı 5 olan bir karenin alanı= " + karealanbul(5));
        }

        private void button10_Click(object sender, EventArgs e)
        {
            int kk = Convert.ToInt32(textBox3.Text);
            int uk = Convert.ToInt32(textBox4.Text);

            label5.Text = dikdortgencevrebul(kk, uk).ToString();
        }

        private int dikdortgencevrebul(int a,int b)
        {
            int cevre = a * 2 + b * 2;

            return cevre;
        }

    }
}
