using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Ders3_Devam
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int s1 = int.Parse(textBox1.Text);
            int s2 = int.Parse(textBox2.Text);
            int s3 = int.Parse(textBox3.Text);

            int toplam = s1 + s2 + s3;
            int ORT = toplam / 3;

            textBox4.Text=toplam.ToString();
            textBox5.Text=ORT.ToString();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
            textBox5.Clear();
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            float s1=float.Parse(textBox1.Text);
            float s2=float.Parse(textBox2.Text);
            float s3=float.Parse(textBox3.Text);

            float toplam = s1 + s2 + s3;
            float ORT = toplam / 3;
            textBox4.Text=toplam.ToString();
            textBox5.Text=ORT.ToString();
        }
    }
}
