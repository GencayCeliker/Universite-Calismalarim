using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ders1
{
    public partial class Ders1 : Form
    {
        public Ders1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            label3.Text = "Çalışıyor";
            label3.ForeColor = Color.Green;
            MessageBox.Show("Aleyküm Selam", "SELAMLAMA", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
        }

        private void label2_Click(object sender, EventArgs e)
        {
        }

        private void label3_Click(object sender, EventArgs e)
        {
        }

        private void label1_Click(object sender, EventArgs e)
        {
        }

        private void button2_Click(object sender, EventArgs e)
        {
            label1.Text = "GELMEEE!!!";
            label1.ForeColor = Color.Pink;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            int sonuc;
            int c = Convert.ToInt32(textBox1.Text);
            int b = Convert.ToInt32(textBox2.Text);
            sonuc = c + b;

            textBox3.Text = sonuc.ToString();


        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {
            string isim = Microsoft.VisualBasic.Interaction.InputBox("İsminiz nedir?");
            MessageBox.Show("Okulumuza Hoşgeldin " + isim);
            MessageBox.Show(isim + " Okulumuzu Sevdinmi?", "Ders Sonu");
        }
    }
}
