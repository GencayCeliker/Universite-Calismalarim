using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace _30._10._2024_dersi
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            int karekenar = int.Parse(textBox1.Text);
            int alan = karekenar * karekenar;
            int çevre = karekenar * 4;

            label4.Text = çevre.ToString();

            label5.Text = alan.ToString();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            int uk = int.Parse(textBox2.Text);

            int kk = int.Parse(textBox3.Text);

            textBox4.Text = (uk + uk + kk).ToString();

            label10.Text = (kk * uk).ToString();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            int taban = int.Parse(textBox5.Text);

            int yukseklik = int.Parse(textBox6.Text);

            label14.Text = ((taban * yukseklik / 2)).ToString();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            MessageBox.Show("kalan:" + (10 % 3));    //KALAN BULMA

        }

        private void button5_Click(object sender, EventArgs e)
        {
            int a = int.Parse(textBox7.Text);

            int b = int.Parse(textBox8.Text);

            MessageBox.Show("kalan:" + (a % b));
        }

        private void button6_Click(object sender, EventArgs e)
        {
            int k1 = int.Parse(Microsoft.VisualBasic.Interaction.InputBox("kenar 1i giriniz"));
            int k2 = int.Parse(Microsoft.VisualBasic.Interaction.InputBox("kenar 2yi giriniz"));
            int k3 = int.Parse(Microsoft.VisualBasic.Interaction.InputBox("kenar 3ü giriniz"));

            if (k1 == k2 & k1==k3 & k2==k3)  // & ve demek(3ü de dahil)
            { MessageBox.Show("eşkenar üçgen"); }

            else if(k1 == k2 || k1==k2 || k2==k3)  //  || veya demek
            { MessageBox.Show("ikizkenar üçgen"); }

            else
            { MessageBox.Show("çeşitkenar üçgen"); }




        }

        private void button7_Click(object sender, EventArgs e)
        {
            int s1 = int.Parse(Microsoft.VisualBasic.Interaction.InputBox("sayı 1i giriniz"));
            int s2 = int.Parse(Microsoft.VisualBasic.Interaction.InputBox("sayı 2yi giriniz"));

            if(s1 % s2 ==0)
            { MessageBox.Show("sayı tam bölünür" + "kalan = " + s1 % s2); }

            else
            { MessageBox.Show( "kalan = " + s1 % s2); }

        }

        private void button8_Click(object sender, EventArgs e)
        {
            int a = int.Parse(textBox9.Text);

            if (radioButton1.Checked)    //artır isaretli ise
            {
                a = a + 10;
                textBox9.Text = a.ToString();
            }

            if (radioButton2.Checked)//azalt işaretli ise
            {
                a = a - 10;
                textBox9.Text = a.ToString();
            }
        }

        private void button9_Click(object sender, EventArgs e)
        {
            int a = int.Parse(textBox9.Text);

            if (radioButton1.Checked)
            {
                a = a + 20;
                textBox9.Text = a.ToString();
            }
            if (radioButton2.Checked)
            {
                a = a - 20;
                textBox9.Text = a.ToString();
            }


        }

        private void button10_Click(object sender, EventArgs e)
        {
            int a = int.Parse(textBox9.Text);

            if (radioButton1.Checked)
            {
                a = a + 30;
                textBox9.Text = a.ToString();
            }
            if (radioButton2.Checked)
            {
                a = a - 30;
                textBox9.Text = a.ToString();
            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

            listBox1.Items.Clear();

            if (comboBox1.SelectedIndex == 0)
            {
                listBox1.Items.Add("ocak");
                listBox1.Items.Add("şubat");
                listBox1.Items.Add("mart");
            }

            else if (comboBox1.SelectedIndex == 1)
            {
                listBox1.Items.Add("nisan");
                listBox1.Items.Add("mayıs");
                listBox1.Items.Add("haziran");
            }

            else if (comboBox1.SelectedIndex == 2)
            {
                listBox1.Items.Add("temmuz");
                listBox1.Items.Add("ağustos");
                listBox1.Items.Add("eylül");
            }

            else if (comboBox1.SelectedIndex == 3)

            {
                listBox1.Items.Add("ekim");
                listBox1.Items.Add("kasım");
                listBox1.Items.Add("aralık");

            }

        }
    }
}
