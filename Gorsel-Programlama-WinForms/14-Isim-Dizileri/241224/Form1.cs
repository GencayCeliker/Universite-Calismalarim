using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _241224
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        string[] isimler = { "Ayşe", "Kerim", "Kamil", "Melisa", "Kadir", "Berk", "Mustafa", "Muhammet" };
        private void button1_Click(object sender, EventArgs e)
        {   
            for (int i = 0; i <isimler.Length; i++)
            {
                listBox1.Items.Add("İsimler["+i+"] = "+isimler[i]+"");
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string arama = textBox1.Text;
            string cevap = "Yok";
            int indis = 0;
            for (int i = 0; i < isimler.Length; i++)
            {
                if (isimler[i]==arama)
                {
                    cevap = "Var";
                    indis = i;
                    break;
                }
            }
            MessageBox.Show(arama+" İsim Listede "+cevap);
            if (cevap=="Var")
            {
                MessageBox.Show("Bu İsim Listenin "+indis+" .Elemanıdır.");
            }
        }
        int[] dizi = new int[21];
        private void button3_Click(object sender, EventArgs e)
        {
            Random s = new Random();
            for (int i = 1; i < 21; i++)
            {
                dizi[i] = s.Next(1, 21);
                listBox1.Items.Add("dizi[" + i + "]" + dizi[i]);
            }
            int cd = 0;
            int td = 0;
            for (int i = 1; i < 20; i++)
            {
                if (i % 2 == 0) cd ++;

                if (i % 2 != 0) td ++;

            }
            MessageBox.Show("Çift İndex Sayılar " + td + "  Tek İndex Sayılar" + cd);
        }
        int[] a = new int[20];
        int[] tekl = new int[20];
        int[] ciftl= new int[20];
        int l = 0;
        int k = 0;
        private void button4_Click(object sender, EventArgs e)
        {
            Random r=new Random();
            //Diziyi Oluşturalım
            for (int i = 0; i <20; i++)
            {
                a[i] = r.Next(1, 21);
                listBox1.Items.Add("a[" + i + "]" + a[i]);
            }
            //Dizinin Çiftler Kısmını Oluşturalım
           
            for (int i = 0; i < 20; i++)
            {
                if (a[i]%2==0)
                {
                    ciftl[k] = a[i];
                    k++;
                }
            }
            //dizinin Tekler Kısmı
            
            for (int i = 0; i < 20; i++)
            {
                if (a[i] % 2 != 0)
                {
                    tekl[l] = a[i];
                    l++;
                }
            }
            //Dizinin Çiftler Kısmını Yaz
            for (int i = 0; i < k; i++)
            {
                listBox1.Items.Add("Çiftler ["+i+"] = "+ciftl[i]);
            }
            //Dizinin Tekler Kısmını Yaz
            for (int i = 0; i < l; i++)
            {
                listBox1.Items.Add("Tekler [" + i + "] = " + tekl[i]);
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            Random r = new Random();
            for (int i = 0; i <isimler.Length; i++)
            {
                int random = r.Next(isimler.Length); 
                listBox1.Items.Add("isim[" + random + "] = " + isimler[random]);
            }

        }

        private void button6_Click(object sender, EventArgs e)
        {
            string c;
           c= isimler[0];
           isimler[0] = isimler[7];
           isimler[7] = c;
           for (int i = 0; i < isimler.Length; i++)
           {
               listBox1.Items.Add("İsimler["+i+"] = "+isimler[i]+"");
           }

        }

        private void button7_Click(object sender, EventArgs e)
        {  
            int eb = a[0];
            for (int i = 1; i <20; i++)
            {
                if (a[i] > eb) eb = a[i];
            } label2.Text = eb.ToString();

        }

        private void button8_Click(object sender, EventArgs e)
        {
            int ek = a[0];
            for (int i = 1; i < 20; i++)
            {
                if (a[i] < ek) ek = a[i];
            } label3.Text = ek.ToString();
        }
        int top = 0;
        private void button9_Click(object sender, EventArgs e)
        {
            
            for (int i = 1; i < 20; i++)
            {
                top = top + a[i];
            } label4.Text = top.ToString();
        }

        private void button10_Click(object sender, EventArgs e)
        {
            label5.Text = (top / 20).ToString();
        }

        private void button11_Click(object sender, EventArgs e)
        {
            listBox1.Items.Clear();
            for (int i = 0; i < 19; i++)
            {
                for (int j = i+1; j < 20; j++)
                {
                    if (a[i] > a[j])
                    {
                        int c;
                        c = a[i];
                        a[i]=a[j];
                        a[j]=c;
                    }
                }
            } 
            for (int i = 0; i < 20; i++)
            {
                listBox1.Items.Add("a[" + i + "]" + a[i]);
            }
        }

        private void button12_Click(object sender, EventArgs e)
        {
            // İsim dizisini alfabetik olarak (küçükten büyüğe) sırala: seçmeli sıralama
            for (int i = 0; i < isimler.Length - 1; i++)
            {
                for (int j = i + 1; j < isimler.Length; j++)
                {
                    if (string.Compare(isimler[i], isimler[j], StringComparison.CurrentCulture) > 0)
                    {
                        string c = isimler[i];
                        isimler[i] = isimler[j];
                        isimler[j] = c;
                    }
                }
            }
            listBox1.Items.Clear();
            for (int i = 0; i < isimler.Length; i++)
            {
                listBox1.Items.Add("isimler[" + i + "] " + isimler[i]);
            }
        }
        
    }
}
