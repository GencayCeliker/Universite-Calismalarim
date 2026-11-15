using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Ders3_Ders4
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            tasitsinifim1 benimtasitim = new tasitsinifim1();
            benimtasitim.Marka = "Ford";
            benimtasitim.Yakit = "Dizel";
            benimtasitim.Renk = "Beyaz";
            benimtasitim.Yas = 3;
            MessageBox.Show("Benim " + benimtasitim.Renk + " arabam " + benimtasitim.Yas + " yaşında ve " + benimtasitim.Yakit);

        }

        private void button2_Click(object sender, EventArgs e)
        {
            tasitsinifim1 senintasit = new tasitsinifim1();
            senintasit.Marka = "Mersedes";
            senintasit.Renk = "Kırmızı";
            senintasit.Yakit = "LPG";
            senintasit.Yas = 1;
            MessageBox.Show("Senin " + senintasit.Renk + " arabam " + senintasit.Yas + " yaşında ve " + senintasit.Yakit);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            insan ali = new insan();
            ali.ad = "Mehmet ali";
            ali.soyad = "Yıldırım";
            ali.yas = 21;
            ali.TC = "111111111111111111";
            MessageBox.Show(ali.ad + " nin soyadı: " + ali.soyad + " " + ali.yas + " yaşında ve TC si: " + ali.TC);

            insan ayse = new insan();
            ayse.ad = "Mehmet ali";
            ayse.soyad = "Yıldırım";
            ayse.yas = 21;
            ayse.TC = "111111111111111111";
            MessageBox.Show(ayse.ad + " nin soyadı: " + ayse.soyad + " " + ayse.yas + " yaşında ve TC si: " + ayse.TC);


        }int z;

        private void button4_Click(object sender, EventArgs e)
        {
            z = 3;

        }

        private void button5_Click(object sender, EventArgs e)
        {
            z = 5;
        }

        private void button6_Click(object sender, EventArgs e)
        {
            MessageBox.Show(z+"");
            
        }
       
        private void button7_Click(object sender, EventArgs e)
        {
            Form2 f = new Form2();
            f.Show();//Form 2 yi göster

        }

        private void button8_Click(object sender, EventArgs e)
        {
            Form2 f = new Form2();
            f.gelenZdegeri = z;
            f.Show();//Form 2 yi göster
        }

        private void button9_Click(object sender, EventArgs e)
        {
            Form2 f = new Form2();
            f.gonderdigindeger = int.Parse(textBox1.Text);
            f.Show();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button10_Click(object sender, EventArgs e)
        {
            Form2 f = new Form2();
            f.gelmesaj = textBox2.Text;
            f.Show();
        }

        private void button11_Click(object sender, EventArgs e)
        {
            string mesaj = Microsoft.VisualBasic.Interaction.InputBox("Mesajınızı Yazın");
            Form2 f = new Form2();
            f.button2.BackColor = Color.Aqua;
            f.button2.ForeColor = Color.Red;
            f.button2.Text = "Mesajınız Var";
            f.gelmesaj2 = mesaj;
            f.Show();
        }
    }
}
