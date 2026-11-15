using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;

namespace UygulamaSinavi
{
    public partial class Form1 : Form
    {
        DBUOGTSEntities db=new DBUOGTSEntities();
        public Form1()
        {
            InitializeComponent();
            ogrencidoldur();
            devamsızlıkdoldur();
        }
        public void ogrencidoldur()
        {
            var ogrenci = from x in db.TBLOGRENCI
                          where x.Durum== true
                          select new
                           {
                               x.OgrenciId,
                               x.AdSoyad,
                               x.Numara,
                               x.Sinif
                           };
            dataGridView1.DataSource = ogrenci.OrderByDescending(x => x.OgrenciId).ToList();
            dataGridView1.Columns[0].Visible = false;
        }
        public void devamsızlıkdoldur()
        {
            var devamsızlık = from x in db.TBLDEVAMSİZLİK
                           
                           select new
                           {
                             OgrenciAdSoyad=  x.TBLOGRENCI.AdSoyad,
                               x.Tarih,
                               x.Durum,
                              Açıklama= x.Aciklama,
                               x.DevamsizlikId,
                               x.OgrenciId
                           };
            dataGridView2.DataSource = devamsızlık.OrderByDescending(x => x.DevamsizlikId).ToList();
            dataGridView2.Columns[4].Visible = false;
            dataGridView2.Columns[5].Visible = false;
            dataGridView2.Columns[2].Visible = false;
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }

        private void button1_Click(object sender, EventArgs e)
        {
            TBLOGRENCI yeni=new TBLOGRENCI();
            yeni.AdSoyad=textBox2.Text;
            yeni.Numara=textBox3.Text;
            yeni.Sinif=textBox4.Text;
            yeni.Durum = true;
            db.TBLOGRENCI.Add(yeni);
            db.SaveChanges();
            ogrencidoldur();

            textBox1.Text = "";
            textBox2.Text = "";
            textBox3.Text = "";
            textBox4.Text = "";

        }

        private void dataGridView1_CellClick_1(object sender, DataGridViewCellEventArgs e)
        {
            var secilenindex = dataGridView1.SelectedCells[0].RowIndex;

            //seçilen kaydın ID si
            int secilen = Convert.ToInt32(dataGridView1.Rows[secilenindex].Cells[0].Value.ToString());

            //bu personeli bul
            var bukim = db.TBLOGRENCI.Find(secilen);

            //bulunan personeli kontrollere taşıyalım
            textBox1.Text =bukim.OgrenciId.ToString();
            textBox2.Text = bukim.AdSoyad;
            textBox3.Text = bukim.Numara;
            textBox4.Text = bukim.Sinif;

            var devamsızlık = from x in db.TBLDEVAMSİZLİK
                              where x.DevamsizlikId==secilen
                              select new
                              {
                                  OgrenciAdSoyad = x.TBLOGRENCI.AdSoyad,
                                  x.Tarih,
                                  x.Durum,
                                  Açıklama = x.Aciklama,
                                  x.DevamsizlikId,
                                  x.OgrenciId
                              };
            dataGridView2.DataSource = devamsızlık.OrderByDescending(x => x.DevamsizlikId).ToList();
            dataGridView2.Columns[4].Visible = false;
            dataGridView2.Columns[5].Visible = false;
            dataGridView2.Columns[2].Visible = false;


        }

        private void button2_Click(object sender, EventArgs e)
        {
                var silinecek = db.TBLOGRENCI.Find(int.Parse(textBox1.Text));

                silinecek.Durum = false;
               
                db.SaveChanges();
                MessageBox.Show("Öğrenci Kaydı Silindi");
                ogrencidoldur();

                textBox1.Text = "";
                textBox2.Text = "";
                textBox3.Text = "";
                textBox4.Text = "";

            
        }

        private void button3_Click(object sender, EventArgs e)
        {
            int guncellenecekkayitID = Convert.ToInt32(textBox1.Text);

            var guncellenecekkayitbul = db.TBLOGRENCI.Find(guncellenecekkayitID);

            guncellenecekkayitbul.OgrenciId = Convert.ToInt32(textBox1.Text);
            guncellenecekkayitbul.AdSoyad = textBox2.Text;
            guncellenecekkayitbul.Numara = textBox3.Text;
            guncellenecekkayitbul.Sinif = textBox4.Text;

            db.SaveChanges();
            MessageBox.Show("Kayıt Güncellendi");
            ogrencidoldur();
            textBox1.Text = "";
            textBox2.Text = "";
            textBox3.Text = "";
            textBox4.Text = "";
        }

        private void button4_Click(object sender, EventArgs e)
        {
            var devamsizlik = from x in db.TBLDEVAMSİZLİK
                               where x.Durum == false
                               select new
                               {
                                   OgrenciAdSoyad = x.TBLOGRENCI.AdSoyad,
                                   x.Tarih,
                                   DURUM = x.Durum == true,
                                   x.Aciklama
                               };
            dataGridView2.DataSource = devamsizlik.ToList();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            int id = int.Parse(textBox1.Text);
            var gun = db.TBLDEVAMSİZLİK.Where(x => x.OgrenciId == id && x.Durum == false).Count();
            MessageBox.Show("Öğrenci " + gun + " gün kadar gelmedi.");
        }

        private void button6_Click(object sender, EventArgs e)
        {
            var enCok = db.TBLDEVAMSİZLİK.GroupBy(x => x.OgrenciId)
                                           .OrderByDescending(say => say.Count())
                                           .Select(say => say.Key)
                                           .FirstOrDefault();
            var ogrenci = db.TBLOGRENCI.Where(x => x.OgrenciId == enCok).FirstOrDefault();
            MessageBox.Show(ogrenci.AdSoyad);



        }

        private void button7_Click(object sender, EventArgs e)
        {
            DateTime hafta = DateTime.Now.AddDays(-7);
            var sonhafta = from x in db.TBLDEVAMSİZLİK
                           where x.Tarih >= hafta && x.Durum == false
                           select new
                           {
                              
                               OgrenciAdSoyad=x.TBLOGRENCI.AdSoyad,
                               x.Tarih,
                               DURUM = x.Durum,
                               x.Aciklama,
                               x.OgrenciId,
                               x.DevamsizlikId
                           };
            dataGridView2.DataSource = sonhafta.ToList();
            
        }

        private void button8_Click(object sender, EventArgs e)
        {
            textBox1.Text = "";
            textBox2.Text = "";
            textBox3.Text = "";
            textBox4.Text = "";
        }
    }
}
