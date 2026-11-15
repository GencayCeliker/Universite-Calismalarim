using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _13112024Odev
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        #region BOŞ
        private void Form1_Load(object sender, EventArgs e)
        {

        }
        private void button8_Click(object sender, EventArgs e)
        {

        }
        #endregion

        #region Vize Final
        private void BtnOrt_Click(object sender, EventArgs e)
        {
            float vize = float.Parse(TbVize.Text);
            float Final =float.Parse(TbFinal.Text);

            float c = ((vize * 40) / 100);
            float a = ((Final * 60) / 100);
            float d = a + c;
            if (d >= 60)
            {
                MessageBox.Show("Geçtin");
            }
            else
            {
                MessageBox.Show("Kaldın");
            }
            lblVizefinal.Text=d.ToString();
        }

        #endregion

        #region sayının karesi
        private void BtnSayiKaresi_Click(object sender, EventArgs e)
        {
            int sayi = int.Parse(Microsoft.VisualBasic.Interaction.InputBox("Bir sayı gir"));

            BtnSayiKaresi.Text = ((sayi * sayi) * 2).ToString();

        }
        #endregion

        #region karışık
        private void BtnKarısk_Click(object sender, EventArgs e)
        {
            int a = int.Parse(Microsoft.VisualBasic.Interaction.InputBox("1.Sayıyı Giriniz"));
            int b = int.Parse(Microsoft.VisualBasic.Interaction.InputBox("2.Sayıyı Giriniz"));
            int c = int.Parse(Microsoft.VisualBasic.Interaction.InputBox("3.Sayıyı Giriniz"));

            int ort = (a + b + c) / 3;
            int Top = (a + b + c);
            int carp = (a * b * c);

            this.Text = ort.ToString();
            BtnKarısk.Text=Top.ToString();
            MessageBox.Show(carp.ToString());
        }
        #endregion

        #region Input MessageBox
        private void BtnInputBox_Click(object sender, EventArgs e)
        {
            string yazi = (Microsoft.VisualBasic.Interaction.InputBox("Bir Metin giriniz"));

            MessageBox.Show(yazi + "");
        }
        #endregion

        #region Operatör Çağırma
        private void BtnOperator_Click(object sender, EventArgs e)
        {
            // InputBox ile iki sayı ve bir işlem alır, sonucu gösterir
            double sayi1, sayi2;
            if (!double.TryParse(Microsoft.VisualBasic.Interaction.InputBox("1.Sayıyı Giriniz"), out sayi1) ||
                !double.TryParse(Microsoft.VisualBasic.Interaction.InputBox("2.Sayıyı Giriniz"), out sayi2))
            {
                MessageBox.Show("Lütfen geçerli bir sayı giriniz.");
                return;
            }
            string islem = Microsoft.VisualBasic.Interaction.InputBox("Bir işlem giriniz (* , / , + , -)");
            double sonuc;
            switch (islem)
            {
                case "+": sonuc = sayi1 + sayi2; break;
                case "-": sonuc = sayi1 - sayi2; break;
                case "*": sonuc = sayi1 * sayi2; break;
                case "/":
                    if (sayi2 == 0) { MessageBox.Show("Sıfıra bölme yapılamaz."); return; }
                    sonuc = sayi1 / sayi2; break;
                default:
                    MessageBox.Show("Geçersiz işlem. Lütfen * , / , + , - giriniz.");
                    return;
            }
            MessageBox.Show(sayi1 + " " + islem + " " + sayi2 + " = " + sonuc);
        }
        #endregion

        #region Sayının Katını Bulma
        private void BtnKatınıBulma_Click(object sender, EventArgs e)
        {
            int sayi = int.Parse(Microsoft.VisualBasic.Interaction.InputBox("Bir Sayı Giriniz"));

            if (sayi % 4 == 0)
            {
                MessageBox.Show("Sayı 4'ün katı");
            }
            if (sayi % 6 == 0)
            {
                MessageBox.Show("Sayı 6'nın Katı");
            }
            if(sayi%4!=0 & sayi%6 != 0) 
            {
                MessageBox.Show("4 ve 6'nın katı değil");
            }
        }

        #endregion

        #region En küçük sayı bulma
        private void BtnKucukSayiBul_Click(object sender, EventArgs e)
        {
            int a = int.Parse(Microsoft.VisualBasic.Interaction.InputBox("1.Sayıyı Giriniz"));
            int b = int.Parse(Microsoft.VisualBasic.Interaction.InputBox("2.Sayıyı Giriniz"));
            int c = int.Parse(Microsoft.VisualBasic.Interaction.InputBox("3.Sayıyı Giriniz"));

            if (a < b || a < c)
            {
                MessageBox.Show("En küçük sayı = " +a);
            }
            else if (b < a || b < c)
            {
                MessageBox.Show("En küçük sayı = " + b);
            }
            else if(c<a||c<b)
            {
                MessageBox.Show("En küçük sayı = " + c);
            }
        }


        #endregion

        #region büyükden küçüğü çıkarma
        private void button1_Click(object sender, EventArgs e)
        {
            int a = int.Parse(Microsoft.VisualBasic.Interaction.InputBox("1.Sayıyı Giriniz"));
            int b = int.Parse(Microsoft.VisualBasic.Interaction.InputBox("2.Sayıyı Giriniz"));

            if (a >= b)
            {
                MessageBox.Show(a - b+"").ToString();
            }
            else if(b >= a)
            {
                MessageBox.Show(b - a + "").ToString();
            }
        }

        #endregion

        #region Sayının küpünün 2 katının 5 eksiği
        private void button2_Click(object sender, EventArgs e)
        {
            int sayi = int.Parse(textBox1.Text);
            MessageBox.Show((((sayi * sayi * sayi) *2) - 5).ToString());

        }

        #endregion

        #region Sayının küpünün karesini bul
        private void button3_Click(object sender, EventArgs e)
        {
            int sayi = int.Parse(textBox2.Text);
            int kupu = (sayi * sayi * sayi);
            MessageBox.Show((kupu * kupu).ToString());
        }

        #endregion

        #region Tek Çift
        private void button4_Click(object sender, EventArgs e)
        {
            int a = int.Parse(textBox3.Text);

            if (a % 2 == 0)
            {
                label3.Text = "Çift Sayı";
            }
            else
            {
                label3.Text = "Tek Sayı";
            }
        }

        #endregion

        #region Pozitif Negatif
        private void button5_Click(object sender, EventArgs e)
        {
            int a = int.Parse(textBox4.Text);

            if (a == 0)
            {
                label4.Text = "Sayı Sıfır";
            }
            else if (a < 0)
            {
                label4.Text = "Sayı Negatif";
            }
            else
            {
                label4.Text = "Sayı Pozitif";
            }
        }

        #endregion

        #region %20 indirim bulma
        private void button6_Click(object sender, EventArgs e)
        {
            double a = double.Parse(textBox5.Text);

            double b = a * 20 / 100;
            label5.Text = b.ToString();
        }
        #endregion

        #region sayı 3 ve 5 in katı mı
        private void button7_Click(object sender, EventArgs e)
        {
            int sayi = int.Parse(Microsoft.VisualBasic.Interaction.InputBox("Bir Sayı Giriniz"));

            if (sayi % 3 == 0 & sayi % 5 == 0)
            {
                MessageBox.Show("Sayı 3 ve 5 in katı");
            }
            else
            {
                MessageBox.Show("Sayı 3 ve 5 in katı değil");
            }

        }

        #endregion

        
    }
}