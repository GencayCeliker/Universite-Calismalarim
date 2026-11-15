using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ders_3_uygulama_1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            // Sınav İçin Buraya Çalış
            int s1, s2, top;
            s1 = int.Parse(textBox1.Text);
            s2 = int.Parse(textBox2.Text);
            top = s1 + s2;
            label3.Text = top.ToString();

        }

        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {
            int a, b, cik;
            a = int.Parse(textBox1.Text);
            b = int.Parse(textBox2.Text);
            cik = a - b;
            label4.Text = cik.ToString();
        }

        private void checkBox3_CheckedChanged(object sender, EventArgs e)
        {
            int s1,s2, carp;
            s1 = int.Parse(textBox1.Text);
            s2 = int.Parse(textBox2.Text);
            carp = s1 * s2;
            label5.Text = carp.ToString();
            
        }

        private void checkBox4_CheckedChanged(object sender, EventArgs e)
        {
            int say1, say2, bol;
            say1 = int.Parse(textBox1.Text);
            say2 = int.Parse(textBox2.Text);
            bol = say1 / say2;
            label6.Text = bol.ToString();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            String adi, sadi, bolum;
            adi = textBox3.Text;
            sadi = textBox4.Text;
            bolum = textBox5.Text;
            listBox1.Items.Add(adi + "    " + sadi + "     " + bolum);
            
        }

        private void button2_Click(object sender, EventArgs e)
        {
            textBox3.Text = "";
            textBox4.Text = "";
            textBox5.Text = "";
            listBox1.Items.Clear();

        }

        private void button11_Click(object sender, EventArgs e)
        {
            
        }

        private void button10_Click(object sender, EventArgs e)
        {
            button11.Text = "M E R H A B A ";
        }

        private void button3_Click(object sender, EventArgs e)
        {
            button11.ForeColor = Color.Green;
            button11.BackColor = Color.Yellow;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            button11.Width=button11.Width+10;
        }

        private void button5_Click(object sender, EventArgs e)
        {
            button11.Enabled = false;
        }

        private void button6_Click(object sender, EventArgs e)
        {
            button11.Enabled = true;
        }

        private void button7_Click(object sender, EventArgs e)
        {
            button11.Visible= false;
        }

        private void button8_Click(object sender, EventArgs e)
        {
            button11.Visible = true;
        }

        private void button9_Click(object sender, EventArgs e)
        {
            button11.TextAlign = ContentAlignment.BottomRight;
        }

        private void textBox7_TextChanged(object sender, EventArgs e)
        {
            int s1, s2;
            s1 = int.Parse(textBox6.Text);
            s2 = int.Parse(textBox7.Text);
            label12.Text = "Toplam :" + (s1 + s2);
            label13.Text = "Fark :" + (s1 - s2);
        }

        private void textBox6_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
