using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Ders_2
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
            MessageBox.Show("Günaydınnn:)");
        }

        private void button2_Click(object sender, EventArgs e)
        {
            textBox2.Text = "FenerBahçe";
            textBox2.ForeColor = Color.Yellow;
            textBox2.BackColor = Color.Blue;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            int a, b, c;
            a = 4;
            b = 8;
            c = a + b;
            MessageBox.Show(c.ToString());
            MessageBox.Show("Sayılarınızın Toplamı:" + c);
        }

        private void button5_Click(object sender, EventArgs e)
        {
            textBox1.Text = "Gencay";
        }

        private void button4_Click(object sender, EventArgs e)
        {
            int x = int.Parse(Microsoft.VisualBasic.Interaction.InputBox("Bir Sayı Giriniz"));
            int y = int.Parse(Microsoft.VisualBasic.Interaction.InputBox("2. Sayıyı Giriniz"));
            int sonuc = x + y;
            MessageBox.Show("Sayıların Toplamı:" + sonuc);
            label1.Text = sonuc.ToString();
            label2.Text = "Sayılarınızın Toplamı" + sonuc;
            label3.Text = x + " ve " + y + " Sayıların Toplamı Ve sonucu " + sonuc + " Buldum ";
        }

        private void button6_Click(object sender, EventArgs e)
        {
            int s1, s2, snc;
            s1 = int.Parse(textBox3.Text);
            s2 = int.Parse(textBox4.Text);
            label6.Text = (s1 + s2).ToString();
            
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            int a, b;
            a = int.Parse(textBox5.Text);
            b = int.Parse(textBox6.Text);
            label12.Text = (a - b).ToString();
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            int a, b;
            a = int.Parse(textBox5.Text);
            b = int.Parse(textBox6.Text);
            label12.Text = (a + b).ToString();
        }

        private void radioButton3_CheckedChanged(object sender, EventArgs e)
        {
            int a, b;
            a = int.Parse(textBox5.Text);
            b = int.Parse(textBox6.Text);
            label12.Text = (a * b).ToString();
        }

        private void radioButton4_CheckedChanged(object sender, EventArgs e)
        {
            int a, b;
            a = int.Parse(textBox5.Text);
            b = int.Parse(textBox6.Text);
            label12.Text = (a / b).ToString();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            int s1, s2;
            s1 = int.Parse(textBox7.Text);
            s2 = int.Parse(textBox8.Text);
            label9.Text = (s1 * s2).ToString();
        }

        private void radioButton5_CheckedChanged(object sender, EventArgs e)
        {
            int a, b;
            a = int.Parse(textBox5.Text);
            b = int.Parse(textBox6.Text);
            label12.Text = a + "+" + b + "=" + (a + b);
        }

        private void label12_Click(object sender, EventArgs e)
        {

        }
    }
}
