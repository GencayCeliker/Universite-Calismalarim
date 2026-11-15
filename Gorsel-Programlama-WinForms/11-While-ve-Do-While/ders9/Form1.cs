using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ders9
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            for (int i = 1; i <= 50; i++)
            {
                listBox1.Items.Add(" sayı= " + i);  
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {

             int i = 1;
            do
            {
                listBox1.Items.Add(" sayi= " + i);  
                i++;
            }
            while (i<=50);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            int fak = 1;
            int sayi= 5;
            while (sayi>=1)
            {
                fak = fak * sayi;
                sayi--;
            }
            listBox1.Items.Add(" 5!= " +  fak);
        }

        private void button4_Click(object sender, EventArgs e)
        {
            int toplam = 0;
            int adet = 0;
            int sayi = 99;
            
            while (sayi!=0) 
            {
                sayi = int.Parse(Microsoft.VisualBasic.Interaction.InputBox("bir sayı giriniz"));

                if (sayi!=0)
                {

                    toplam = toplam + sayi;
                    adet++;
                    listBox1.Items.Add(sayi);
                    listBox1.Items.Add("top: " + toplam);
                }

            }
           

            listBox1.Items.Add(adet + " adet sayı girdiniz");
        }

        private void button5_Click(object sender, EventArgs e)
        {
           int sayi = int.Parse(Microsoft.VisualBasic.Interaction.InputBox("bir sayı giriniz"));

            int eb = sayi;
            int ek = sayi;
            int i = 2;
            DialogResult cevap = DialogResult.Yes;
            while (cevap!=DialogResult.No)
            {
                 sayi = int.Parse(Microsoft.VisualBasic.Interaction.InputBox(i + ". sayı giriniz"));
                if (sayi > eb) eb = sayi;

                if (sayi < ek) ek = sayi;

                
                cevap = MessageBox.Show("başka sayı girişi yapacakmısınız?", "sayın girişi ", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                i++;
            }
            listBox1.Items.Add("eb: " + eb);
            listBox1.Items.Add("ek: " + ek);

        }

        private void button6_Click(object sender, EventArgs e)
        {
            for (int i = 1; i <=6; i++)
            {
                for (int j = 1; j <= 6; j++)
                {
                    label1.Text = label1.Text + i;
                    

                }
                label1.Text = label1.Text + "\n";
            }
        }

        private void button7_Click(object sender, EventArgs e)
        {
            for (int i = 1; i <= 6; i++)
            {
                for (int j = 1; j <= 6; j++)
                {
                    label1.Text = label1.Text + j;


                }
                label1.Text = label1.Text + "\n";
            }
        }

        private void button8_Click(object sender, EventArgs e)
        {
            for (int i = 1; i <= 6; i++)
            {
                for (int j = 1; j <= i; j++)
                {
                    label1.Text = label1.Text + j ;


                }
                label1.Text = label1.Text + "\n";
            }
        }

        private void button9_Click(object sender, EventArgs e)
        {
            for (int i = 1; i <= 6; i++)
            {
                for (int j = 1; j <= i; j++)
                {
                    label1.Text = label1.Text + i ;


                }
                label1.Text = label1.Text + "\n";
            }
        }

        private void button10_Click(object sender, EventArgs e)
        {
            for (int i = 6; i >= 1; i--)
            {
                for (int j = 1; j <= i; j++)
                {
                    label1.Text = label1.Text + i;


                }
                label1.Text = label1.Text + "\n";
            }
        }

        private void button11_Click(object sender, EventArgs e)
        {
            for (int i = 6; i >= 1; i--)
            {
                for (int j = 6; j >= i; j--)
                {
                    label1.Text = label1.Text + i;


                }
                label1.Text = label1.Text + "\n";
            }
        }

        private void button12_Click(object sender, EventArgs e)
        {


            for (int i = 10; i >= 1; i--)
            {

                listBox1.Items.Add(i);
                

            }


            for (int j = 1; j <= 10; j++)
            {

                listBox1.Items.Add(j);
       

            }
            

        }
    }
}
    

