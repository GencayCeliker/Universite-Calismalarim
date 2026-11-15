using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Ders_4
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
            int a = int.Parse(textBox1.Text);
            int b = int.Parse(textBox2.Text);
            int toplam;
            toplam = a + b;
            label3.Text = toplam.ToString();

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            int a = int.Parse(textBox1.Text);
            int b = int.Parse(textBox2.Text);
            int fark;
            fark = a - b;
            label3.Text = fark.ToString();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            float a = float.Parse(textBox1.Text);
            float b = float.Parse(textBox2.Text);
            float bolum;
            bolum = a / b;
            label3.Text = bolum.ToString();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            int a = int.Parse(textBox1.Text);
            int b = int.Parse(textBox2.Text);
            int carp;
            carp = a * b;
            label3.Text = carp.ToString();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            float a = float.Parse(textBox1.Text);
            float b = float.Parse(textBox2.Text);
            float ort;
            ort = ((a + b) / 2);
            label3.Text = ort.ToString();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            int yas = int.Parse(textBox3.Text);

            if (yas < 18)
            {
                MessageBox.Show("Reşit Değil!");
            }
            else
            {
                MessageBox.Show("REŞİTSİNİZ");
            }

        }

        private void button7_Click(object sender, EventArgs e)
        {
            int s1 = int.Parse(textBox4.Text);
            int s2 = int.Parse(textBox5.Text);

            if (s1 > s2)
            {
                MessageBox.Show("Sayı 1 Daha Büyük.");
                label4.Text = ("Sayı 1 Daha Büyük.");
            }
            else
            {
                MessageBox.Show("Sayı 2 Daha Büyük.");
                label4.Text = ("Sayı 2 Daha Büyük.");
            }
        }

        private void button8_Click(object sender, EventArgs e)
        {
            int s3 = int.Parse(textBox6.Text);

            if (s3 > 0)
            {
                MessageBox.Show("Sayı Pozitif");
            }

            else if (s3 == 0)
            {
                MessageBox.Show("Sayı SIFIR");
            }
            else
            {
                MessageBox.Show("Sayı Negatif");
            }
        }

        private void button9_Click(object sender, EventArgs e)
        {
            int yas = int.Parse(textBox7.Text);

            if (yas <= 1)
            {
                MessageBox.Show("Bebek!");
            }
            else if (yas > 1 & yas < 15)
            {
                MessageBox.Show("ÇOCUK");
            }
            else if (yas >= 15 & yas <= 18)
            {
                MessageBox.Show("ERGEN");
            }
            else if (yas > 18 & yas <= 40)
            {
                MessageBox.Show("GENÇ");
            }
            else if (yas > 40 & yas <= 60)
            {
                MessageBox.Show("ORTA YAŞ");
            }
            else
            {
                MessageBox.Show("İHTİYARSSSS");
            }
        }

        private void button10_Click(object sender, EventArgs e)
        {
            int ehli = int.Parse(textBox8.Text);

            if (ehli < 18)
            {
                MessageBox.Show("Ehliyet Alabilmeniz için 18 Yaşını Doldurmalısınız..");
            }
            else if (ehli >= 18 & ehli <= 60)
            {
                MessageBox.Show("Alabilirsiniz.");
            }
            else
            {
                MessageBox.Show("Geç Kaldın Liberal :(  ");
            }
        }

        private void button11_Click(object sender, EventArgs e)
        {
            if (radioButton1.Checked)
            {
                this.BackColor = Color.Red;
            }

            if (radioButton2.Checked)
            {
                this.BackColor = Color.Blue;
            }

            if (radioButton3.Checked)
            {
                this.BackColor = Color.Yellow;
            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            listBox1.Items.Clear();
            if (comboBox1.SelectedIndex == 0)//ilk eleman seçildiyse 0
            {
                listBox1.Items.Add("Mart");
                listBox1.Items.Add("Nisan");
                listBox1.Items.Add("Mayıs");
            }
            if (comboBox1.SelectedIndex == 1)//2 eleman seçildiyse 1
            {
                listBox1.Items.Add("Haziran");
                listBox1.Items.Add("Temmuz");
                listBox1.Items.Add("Ağustos");
            }
            if (comboBox1.SelectedIndex == 2)//3 eleman seçildiyse 2
            {
                listBox1.Items.Add("Eylül");
                listBox1.Items.Add("Ekim");
                listBox1.Items.Add("Kasım");
            }
            if (comboBox1.SelectedIndex == 3)//4 eleman seçildiyse 3
            {
                listBox1.Items.Add("Aralık");
                listBox1.Items.Add("Ocak");
                listBox1.Items.Add("Şubat");
            }
        }
    }
}