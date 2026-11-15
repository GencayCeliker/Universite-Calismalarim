using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Ders3_Ders4__Sınıf_ve_Formlar_arası_veri_taşıma_
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            TasitSinifim benimtasitim = new TasitSinifim();

            benimtasitim.Marka = "Ford";

            benimtasitim.Yakit = "Dizel";

            benimtasitim.Renk = "Beyaz";

            benimtasitim.Yas = 3;

            MessageBox.Show("Benim " + benimtasitim.Renk + " arabam" + benimtasitim.Yas + " yaşında ve " + benimtasitim.Yakit);

        }

        private void button2_Click(object sender, EventArgs e)
        {
            TasitSinifim senintasitin = new TasitSinifim();

            senintasitin.Marka = "Mercedes";

            senintasitin.Renk = "Kırmızı";

            senintasitin.Yakit = "LPG";

            senintasitin.Yas = 1;

            MessageBox.Show("Senin " + senintasitin.Renk + " arabam" + senintasitin.Yas + " yaşında ve " + senintasitin.Yakit);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            insan ali = new insan();

            ali.ad = "MEHMET ALİ";

            ali.soyad = "YILDIRIM";

            ali.yas = 21;

            ali.TC = "111111111111";

            MessageBox.Show(ali.ad + " nin soyadı: " + ali.soyad + " " + ali.yas + " yaşında ve tc si :" + ali.TC);

            insan ayse = new insan();
            ayse.ad = "AYŞE ELİF";

            ayse.soyad = "GÜNEŞ";

            ayse.yas = 18;

            ayse.TC = "464575678687";

            MessageBox.Show(ayse.ad + " nin soyadı: " + ayse.soyad + " " + ayse.yas + " yaşında ve tc si :" + ayse.TC);

        }
        int z;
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
            MessageBox.Show(z.ToString());
        }

        private void button7_Click(object sender, EventArgs e)
        {
            Form2 f = new Form2();
            f.Show();
        }

        private void button8_Click(object sender, EventArgs e)
        {
            Form2 f = new Form2();
            f.gelenZdegeri = z;
            f.Show();
        }

        private void button9_Click(object sender, EventArgs e)
        {
            Form2 f=new Form2();
            f.gonderdigindeger = int.Parse(textBox1.Text);
            f.Show();

        }

        private void button10_Click(object sender, EventArgs e)
        {
            Form2 f=new Form2();
            f.gonderdiginmesaj = textBox2.Text;
            f.Show();
        }

        private void button11_Click(object sender, EventArgs e)
        {
            string mesaj = Microsoft.VisualBasic.Interaction.InputBox("Mesajınızı Yazınız");

            Form2 f= new Form2();
            f.button2.BackColor = Color.Red;
            f.button2.ForeColor = Color.Green;
            f.button2.Text = "MESAJINIZ VAR!!!";
            f.gonderdiginmesaj2= mesaj;
            f.Show();


        }
    }
}
