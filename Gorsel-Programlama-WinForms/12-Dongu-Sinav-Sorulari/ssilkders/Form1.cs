using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ssilkders
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (textBox1.Text!="")// != Farklı ve Eşit Değil Demek
            {
                listBox1.Items.Clear();

                int a = int.Parse(textBox1.Text);

                for (int i = 1; i <= 10; i++)
                {
                    listBox1.Items.Add(a + "*" + i + "=" + a * i);
                }
            }
            else
            {
                MessageBox.Show("Önce Sayı Yazmalısınız!");
            }

            
        }

        private void button2_Click(object sender, EventArgs e)
        {
            int sayac = 0;

            for (int i = 0; i <9999; i++)
            {
                int a = int.Parse(Microsoft.VisualBasic.Interaction.InputBox("Lütfen Bir Sayı Giriniz"));
                if (a!=0)
                {
                    listBox1.Items.Add(a*a);
                    sayac = sayac + 1;
                }
                else
                {
                    break;
                }
            }
            listBox1.Items.Add("");
            listBox1.Items.Add("Toplam" + sayac + "Adet sayı girdiniz");
        }

        private void button3_Click(object sender, EventArgs e)
        {
            listBox1.Items.Add("Tek     Çift");
            for (int i = 1; i < 20; i=i+2)
            {
                listBox1.Items.Add(i+"          "+ (i+1));
            }

           
        }

        private void button4_Click(object sender, EventArgs e)
        {
            int top = 0;
            for (int i = 1; i <=10; i++)
            {
                if (i!=2 & i!=4)
                {
                    top = top + i;
                }
               
            }
            MessageBox.Show("Sonuc :  " + top);
        }

        private void button5_Click(object sender, EventArgs e)
        {
            int eb = int.Parse(Microsoft.VisualBasic.Interaction.InputBox("Bir Sayı Giriniz:"));
            for (int i = 0; i < 9999999; i++)
            {
                DialogResult cevap = MessageBox.Show("Başka Sayı Girişi Yapcak mısınız?","Sayı Girişi",MessageBoxButtons.YesNo,MessageBoxIcon.Question);//ilk soru mesaj sonrası virgül başlık virgül sonrası evet hayır sordu
                if (cevap == DialogResult.Yes)
                {
                    int sayi = int.Parse(Microsoft.VisualBasic.Interaction.InputBox("Sayınızı Giriniz"));
                    if (sayi>eb)
                    {
                        eb = sayi;
                    }
                }
                else
                {
                    MessageBox.Show("En Büyük Sayı :  "+eb);
                    break;
                }
                
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            int ps = 0, ns = 0, pt = 0, nt = 0;
           
            for (int i = 1; i < 10; i++)
            {
                int sayi = int.Parse(Microsoft.VisualBasic.Interaction.InputBox(i+"Sayınızı Giriniz:"));
                if (sayi>0)
                {
                    ps++;
                    pt = pt + sayi;
                }
                else if (sayi<0)
                {
                    ns++;
                    nt = nt + ns;
                }
                else
                {
                    MessageBox.Show("Lütfen 0 Dışında Bir Sayı Giriniz ");
                    i--;
                }
                
            }
            listBox1.Items.Add("Poz. Sayıların top:"+pt);
            listBox1.Items.Add("Neg. Sayıların top:" + nt);
            listBox1.Items.Add("Poz. Sayısı:" + ps);
            listBox1.Items.Add("Neg  Sayısı:" + ns);
            listBox1.Items.Add("Poz Sayısı Ort:" + pt/ps);
            listBox1.Items.Add("Neg Sayısı ort:" + nt/ns);
        }

        private void button7_Click(object sender, EventArgs e)
        {
            int t = 0, tt = 0, c = 0, ct = 0;
            for (int i = 1; i <= 10; i++)
            {
                int sayi = int.Parse(Microsoft.VisualBasic.Interaction.InputBox(i + "Sayınızı Giriniz:"));
                if (sayi % 2 == 0)
                {
                    c++;
                    ct = ct + sayi;


                }
                else if (sayi % 2 == 1)
                {
                    t++;
                    tt = tt + sayi;
                }
                else
                {
                    listBox1.Items.Add("Girilen Sayı 0" + sayi);
                }
            }
            listBox1.Items.Add("Tek Sayıların top:" + tt);
            listBox1.Items.Add("Çift Sayıların top:" + ct);
            listBox1.Items.Add("Tek Sayı Adedi:" + t);
            listBox1.Items.Add("Çift Sayı Adedi:" + c);
            listBox1.Items.Add("Tek Sayıların Ort:" + tt / t);
            listBox1.Items.Add("Çift Sayısı ort:" + ct / c);
   
        }

        private void button8_Click(object sender, EventArgs e)
        {// Sınav Sorusu 
            int fak = 1;
            for (int i = 1; i <=5; i++)
            {
                fak = fak* i;
                
            }
          listBox1.Items.Add("5! = "+fak);
        }

        private void button9_Click(object sender, EventArgs e)
        {
            int fak = 1;
            for (int i = 1; i <= 10; i++)
            {
                fak = fak * i;
                listBox1.Items.Add(i + "! = " + fak);
            }
        }

        private void button10_Click(object sender, EventArgs e)
        {
            for (int j = 1; j <=10; j++)
            {
                int fak = 1;
            for (int i = 1; i <= j; i++)
            {
                fak = fak * i;
                listBox1.Items.Add(i + "! = " + fak);
            }
            
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

    }
}
