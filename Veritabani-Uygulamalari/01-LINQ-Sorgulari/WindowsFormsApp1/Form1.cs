using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        DBLINQSORGULAR25BEntities db = new DBLINQSORGULAR25BEntities();
        private void button1_Click(object sender, EventArgs e)
        {
            //İki tur sorgu var Query Syntax
            //var ogrenciler=from x in db.TBLOGRENCİ
            //             select x;
            //dataGridView1.DataSource = ogrenciler.ToList();

            //Method Syntax
            var ogrenciler = db.TBLOGRENCİ.ToList();
            dataGridView1.DataSource = ogrenciler;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            //query
            /* var ogrenciler = from x in db.TBLOGRENCİ
                              select new
                              {
                              x.OGRID,
                              x.OGRADI,
                              x.OGRSOYAD,
                              x.OGRSINIF
                              };
             dataGridView1.DataSource = ogrenciler.ToList();
            */
            var ogrenciler = db.TBLOGRENCİ.Select(x => new
            {
                ID = x.OGRID,
                ADI = x.OGRADI,
                SOYADI = x.OGRSOYAD,
                SEHİRRR = x.OGRSEHIR
            });
            dataGridView1.DataSource = ogrenciler.ToList();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            var ogrenciler = from x in db.TBLOGRENCİ
                             where x.OGRSINIF == 2
                             select new
                             {
                                 x.OGRADI,
                                 x.OGRSOYAD,
                                 x.OGRSINIF
                             };
            dataGridView1.DataSource = ogrenciler.ToList();

        }

        private void button4_Click(object sender, EventArgs e)
        {
            var ogrenciler = db.TBLOGRENCİ.Where(x => x.OGRSINIF == 1 && x.OGRSEHIR == "ANKARA").Select(c => new
            {
                c.OGRADI,
                c.OGRSOYAD,
                c.OGRSINIF,
                c.OGRSEHIR
            });
            dataGridView1.DataSource = ogrenciler.ToList();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            var bul = from x in db.TBLOGRENCİ
                      where x.OGRADI == textBox1.Text
                      select x;
            dataGridView1.DataSource = bul.ToList();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            var bul = db.TBLOGRENCİ.Where(x => x.OGRADI.Contains(textBox2.Text) || x.OGRSOYAD.Contains(textBox2.Text)).ToList();
            dataGridView1.DataSource = bul;
        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {
            var bul = db.TBLOGRENCİ.Where(x => x.OGRADI.Contains(textBox3.Text)
            || x.OGRSOYAD.Contains(textBox3.Text)).ToList();
            dataGridView1.DataSource = bul;
        }

        private void button7_Click(object sender, EventArgs e)
        {
            var listele = from x in db.TBLOGRENCİ
                          select new
                          {
                              x.OGRID,
                              adı = x.OGRADI.ToUpper(),
                              soyadı = x.OGRSOYAD.ToLower(),
                          };
            dataGridView1.DataSource = listele.ToList();
        }

        private void button8_Click(object sender, EventArgs e)
        {
            var listele = db.TBLOGRENCİ.OrderBy(x => x.OGRADI).ToList();
            dataGridView1.DataSource = listele.ToList();
        }

        private void button9_Click(object sender, EventArgs e)
        {
            var listele = (from x in db.TBLOGRENCİ
                           select x).OrderByDescending(x => x.OGRADI).ToList();

            dataGridView1.DataSource = listele;
        }

        private void button10_Click(object sender, EventArgs e)
        {//İlk Üç
            var ilküc = db.TBLOGRENCİ.OrderBy(x => x.OGRID).Take(3).ToList();
            dataGridView1.DataSource = ilküc;
        }

        private void button11_Click(object sender, EventArgs e)
        {//Son üç
            var sonüc = db.TBLOGRENCİ.OrderByDescending(x => x.OGRID).Take(3).ToList();
            dataGridView1.DataSource = sonüc;

        }

        private void button12_Click(object sender, EventArgs e)
        {//4. kaydı atla 1 tane getir

            var bul = db.TBLOGRENCİ.OrderByDescending(x => x.OGRID).Skip(4).Take(1).ToList();

            dataGridView1.DataSource = bul;

        }

        private void button13_Click(object sender, EventArgs e)
        {
            //var bul=db.TBLOGRENCİ.Where(x=>x.OGRADI.StartsWith("A")).ToList(); A İLE BAŞLAYANLAR STARTWİTH
            var bul = db.TBLOGRENCİ.Where(x => x.OGRADI.EndsWith("A")).ToList();// A İLE BİTENLER ENDSWİTH

            dataGridView1.DataSource = bul;
        }

        private void button14_Click(object sender, EventArgs e)
        {
            var bul = db.TBLOGRENCİ.Where(x => x.OGRSEHIR == "Ankara");
            dataGridView1.DataSource = bul.ToList();
            
            label3.Text = bul.Count().ToString();
            MessageBox.Show("Ankaralı " + bul.Count() + " Öğrencimiz var");
        }

        private void button15_Click(object sender, EventArgs e)
        {
            var klb = from x in db.TBLKULUP
                      select x;
            dataGridView1.DataSource = klb.ToList();
            label3.Text = klb.Count().ToString();
        }

        private void button19_Click(object sender, EventArgs e)
        {
            bool varmi = db.TBLDERS.Where(x => x.DERSID == 10).Any();//Hiç kayıt var mı
            MessageBox.Show(varmi.ToString(), "Ders Kaydı Var mı?", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void button18_Click(object sender, EventArgs e)
        {
            var degerler = db.TBLNOTLAR.ToList();
            dataGridView1.DataSource = degerler;
        }

        private void button17_Click(object sender, EventArgs e)
        {
            var degerler = from x in db.TBLNOTLAR
                           select new
                           {
                               x.NOTEID,
                               // x.TBLOGRENCİ.OGRADI,
                               //x.TBLOGRENCİ.OGRSOYAD,
                               ogrenciiii = x.TBLOGRENCİ.OGRADI + x.TBLOGRENCİ.OGRSOYAD,
                               x.TBLDERS.DERSAD,
                               x.VIZE,
                               x.FINAL,
                               x.BUTUNLEME,
                               x.ORTALAMA,
                               gectikaldi = x.DURUM == true ? "Geçti" : "Kaldı"//false ise : koyduk
                           };
            dataGridView1.DataSource = degerler.ToList();
        }

        private void button16_Click(object sender, EventArgs e)
        {
            var bul = from x in db.TBLNOTLAR
                      where x.VIZE < 50
                      select new
                      {
                          x.NOTEID,
                          x.TBLOGRENCİ.OGRADI,
                          x.TBLOGRENCİ.OGRSOYAD,
                          x.TBLDERS.DERSAD,
                          x.VIZE,
                          gectikaldi = x.DURUM == true ? "Geçti" : "Kaldı"
                      };
            dataGridView1.DataSource = bul.ToList();
        }

        private void button23_Click(object sender, EventArgs e)
        {
            
            var ortalama = db.TBLNOTLAR.Where(x => x.DERSID == 1).Average(x => x.FINAL);//A
            var gcnlerkim = from x in db.TBLNOTLAR
                            where x.DERSID == 1 && x.FINAL > ortalama
                            select new
                            {
                                x.NOTEID,
                                x.TBLOGRENCİ.OGRADI,
                                x.TBLOGRENCİ.OGRSOYAD,
                                x.TBLDERS.DERSAD,
                                x.FINAL
                            };
            dataGridView1.DataSource = gcnlerkim.ToList();

            label4.Text = "FinalOrtalaması: " + ortalama;
        }

        private void button22_Click(object sender, EventArgs e)
        {
            var notlar = db.TBLNOTLAR.Where(x => x.TBLOGRENCİ.OGRSEHIR == "Ankara").Average(x => x.ORTALAMA);
            label5.Text = notlar.ToString();
        }

        private void button21_Click(object sender, EventArgs e)
        {
            var gecenler = db.TBLNOTLAR.Where(x => x.DERSID == 3 && x.DURUM == true).Count();
            var kalanlar = db.TBLNOTLAR.Where(x => x.DERSID == 3 && x.DURUM == false).Count();
            label6.Text = "Geçenler " + gecenler.ToString();
            label7.Text = "Kalanlar " + kalanlar.ToString();
        }

        private void button25_Click(object sender, EventArgs e)
        {//bOrçlar falan toplanabilir
            var notlar = db.TBLNOTLAR.Sum(x => x.VIZE);
            label9.Text = notlar.ToString();
        }

        private void button24_Click(object sender, EventArgs e)
        {
            var max = db.TBLNOTLAR.Where(x => x.DERSID == 1).Max(x => x.FINAL);
            label8.Text = max.ToString();
        }

        private void button20_Click(object sender, EventArgs e)
        {
            var minogr = db.TBLNOTLAR.Where(x => x.DERSID == 1).Min(x => x.ORTALAMA);
            var kimler = from x in db.TBLNOTLAR
                         where x.ORTALAMA == minogr && x.DERSID == 1
                         select new
                         {
                             x.NOTEID,
                             x.TBLOGRENCİ.OGRADI,
                             x.TBLOGRENCİ.OGRSOYAD,
                             x.TBLDERS.DERSAD,
                             x.ORTALAMA
                         };
            dataGridView1.DataSource = kimler.ToList();

        }

        private void button28_Click(object sender, EventArgs e)
        {
            var klnogr = db.TBLNOTLAR.Where(x => x.DURUM == false).Max(x => x.ORTALAMA);
            label12.Text = klnogr.ToString();

        }

        private void button27_Click(object sender, EventArgs e)
        {
            //BU KOD BİZE 
            label11.Text = db.TBLOGRENCİ.OrderByDescending(x => x.OGRID).FirstOrDefault().OGRSOYAD;
        }

        private void button26_Click(object sender, EventArgs e)
        {
            label10.Text = db.TBLOGRENCİ.OrderBy(x => x.OGRID == 1).FirstOrDefault().OGRSEHIR;
        }

        private void button31_Click(object sender, EventArgs e)
        {
            //Distinct bize 
            var sehir = db.TBLOGRENCİ.Select(y => new
            {
                y.OGRSEHIR
            }).Distinct();//farklı olan şehirleri getirir
            dataGridView1.DataSource = sehir.ToList();
            MessageBox.Show(sehir.Count().ToString() + " Farklı Şehir Var");
        }

        private void button30_Click(object sender, EventArgs e)
        {
            //GroupBy aynı grupları bir araya toplar 
            var drsogrdglm = db.TBLNOTLAR.GroupBy(x => x.TBLDERS.DERSAD).Select(a => new
            {
                dersssss = a.Key,
                ogreciiiiiiiiii = a.Count()
            });
            dataGridView1.DataSource = drsogrdglm.ToList();
        }

        private void button29_Click(object sender, EventArgs e)
        {
            var drsogrdglm = db.TBLOGRENCİ.GroupBy(x => x.TBLKULUP.KULUPADI).Select(a => new
            {
                //a.KEY kulup adlarını verir
                dersssss = a.Key,
                ogreciiiiiiiiii = a.Count()
            });
            dataGridView1.DataSource = drsogrdglm.ToList();
        }

        private void button32_Click(object sender, EventArgs e)
        {
            var drsogrdglm = db.TBLNOTLAR.GroupBy(x => x.TBLOGRENCİ.OGRSEHIR).Select(a => new
            {
                Şehir = a.Key,
                Ortalamaaaaa = a.Average(c => c.ORTALAMA)
            }).OrderByDescending(z => z.Ortalamaaaaa);
            dataGridView1.DataSource = drsogrdglm.ToList();
            MessageBox.Show(drsogrdglm.FirstOrDefault().Şehir.ToUpper());
        }

        private void button33_Click(object sender, EventArgs e)
        {
            var drsogrdglm = db.TBLNOTLAR.GroupBy(x => x.TBLDERS.DERSAD).Select(a => new
            {
                Şehir = a.Key,
                Ortalamaaaaa = a.Average(c => c.ORTALAMA)
            }).OrderBy(z => z.Ortalamaaaaa);
            dataGridView1.DataSource = drsogrdglm.ToList();
            MessageBox.Show(drsogrdglm.FirstOrDefault().Şehir.ToUpper());
        }

        private void button34_Click(object sender, EventArgs e)
        {
            var kulup = db.TBLOGRENCİ.GroupBy(x => x.TBLKULUP.KULUPADI).Select(a => new
            {
                Şehir = a.Key,
                Ortalamaaaaa = a.Average(c => c.OGRYAS)
            }).OrderBy(z => z.Ortalamaaaaa);
            dataGridView1.DataSource = kulup.ToList();
            MessageBox.Show(kulup.FirstOrDefault().Şehir.ToUpper());
        }

        private void button35_Click(object sender, EventArgs e)
        {
            var yas = db.TBLOGRENCİ.Where(x => x.OGRSINIF == 2 && x.OGRYAS == 20).ToList();
            if (yas.Count() > 0)
            {
                dataGridView1.DataSource = yas.ToList();
            }
            else
            {
                MessageBox.Show("YOOOOK");
            }
        }

        private void button38_Click(object sender, EventArgs e)
        {

            dataGridView1.DataSource = db.TBLKULUP.ToList();
        }

        private void button39_Click(object sender, EventArgs e)
        {
            var ders = from x in db.TBLDERS
                       select x;
            dataGridView1.DataSource = ders.ToList();
        }

        private void button40_Click(object sender, EventArgs e)
        {
            var klb = from x in db.TBLOGRENCİ
                      select new
                      {
                          x.OGRID,
                          x.OGRADI,
                          x.OGRSOYAD,
                          x.TBLKULUP.KULUPADI,
                          x.OGRSINIF,
                          x.OGRSEHIR,
                          x.OGRYAS
                      };
            dataGridView1.DataSource = klb.ToList();
        }

        private void button36_Click(object sender, EventArgs e)
        {
            TBLKULUP yeni = new TBLKULUP();
            yeni.KULUPADI = textBox4.Text;
            db.TBLKULUP.Add(yeni);
            db.SaveChanges();
            MessageBox.Show("Yeni Kulüp Ekendi ");
            textBox4.Text = "";
            dataGridView1.DataSource = db.TBLKULUP.ToList();
        }

        private void button37_Click(object sender, EventArgs e)
        {
            TBLDERS yeni = new TBLDERS();
            yeni.DERSAD = textBox5.Text;
            db.TBLDERS.Add(yeni);
            db.SaveChanges();
            MessageBox.Show("Yeni Dera Ekendi ");
            textBox5.Text = "";
            dataGridView1.DataSource = db.TBLDERS.ToList();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            //1. işlem kulupler comboboxa gelsin
            var klb = db.TBLKULUP.ToList();

            comboBox1.DataSource = klb;
            comboBox1.DisplayMember = "KULUP ADI";
            comboBox1.ValueMember = "KULUPID";

            //2. işlem kulupler comboboxa gelsin
            var ders = db.TBLDERS.ToList();

            comboBox3.DataSource = ders;
            comboBox3.DisplayMember = "DERSAD";
            comboBox3.ValueMember = "DERSID";
            //3. İşlem Öğrenci 
            var ogr = (from x in db.TBLOGRENCİ
                       select new
                       {
                           x.OGRID,
                           ogrenciii = x.OGRADI + " " + x.OGRSOYAD
                       }).ToList();

            cBogrenci.DataSource = ogr;
            cBogrenci.DisplayMember = "ogrenciii";
            cBogrenci.ValueMember = "OGRID";
        }
        public void OGRGETIR() 
        {
            dataGridView1.DataSource = (from x in db.TBLOGRENCİ
                                        select new
                                        {
                                            x.OGRID,
                                            x.OGRADI,
                                            x.OGRSOYAD,
                                            x.TBLKULUP.KULUPADI,
                                            x.OGRSINIF,
                                            x.OGRSEHIR,
                                            x.OGRYAS
                                        }).ToList();

        }

        private void button41_Click(object sender, EventArgs e)
        {
            TBLOGRENCİ yeni = new TBLOGRENCİ();

            yeni.OGRADI = textBox6.Text;
            yeni.OGRSOYAD = textBox7.Text;
            yeni.OGRSEHIR = textBox9.Text;
            yeni.OGRKULUP = Convert.ToInt32(comboBox1.SelectedValue);
            yeni.OGRYAS = Convert.ToInt16(numericUpDown1.Value);

            if (radioButton1.Checked) yeni.OGRSINIF = Convert.ToInt16(radioButton1.Text);
            if (radioButton2.Checked) yeni.OGRSINIF = Convert.ToInt16(radioButton2.Text);
            if (radioButton3.Checked) yeni.OGRSINIF = Convert.ToInt16(radioButton3.Text);
            if (radioButton4.Checked) yeni.OGRSINIF = Convert.ToInt16(radioButton4.Text);
            db.TBLOGRENCİ.Add(yeni);
            db.SaveChanges();
            MessageBox.Show("Yeni Öğrenci eklendi");
            OGRGETIR();

        }

        private void button43_Click(object sender, EventArgs e)
        {
            NoteGetir();
        }
        public void NoteGetir() 
        {
            var degerler = from x in db.TBLNOTLAR
                           select new
                           {
                               x.NOTEID,
                               // x.TBLOGRENCİ.OGRADI,
                               //x.TBLOGRENCİ.OGRSOYAD,
                               ogrenciiii = x.TBLOGRENCİ.OGRADI + x.TBLOGRENCİ.OGRSOYAD,
                               x.TBLDERS.DERSAD,
                               x.VIZE,
                               x.FINAL,
                               x.BUTUNLEME,
                               x.ORTALAMA,
                               gectikaldi = x.DURUM == true ? "Geçti" : "Kaldı"//false ise : koyduk
                           };
            dataGridView1.DataSource = degerler.ToList();
        }


        private void tabPage5_Click(object sender, EventArgs e)
        {

        }

        private void button45_Click(object sender, EventArgs e)
        {
            TBLNOTLAR yeni = new TBLNOTLAR();
            yeni.VIZE = Convert.ToInt32(textBox8.Text);
            yeni.FINAL = Convert.ToInt32(textBox10.Text);
            yeni.OGRENCI = Convert.ToInt32(cBogrenci.SelectedValue);
            yeni.DERSID = Convert.ToInt32(comboBox3.SelectedValue);

            decimal ort;
            ort = Convert.ToDecimal(yeni.VIZE * 0.40 + yeni.FINAL * 0.60);
            if (ort < 60)
            {
                int but = Convert.ToInt32(Microsoft.VisualBasic.Interaction.InputBox("Bütünleme Notunu Giriniz"));
                ort = Convert.ToDecimal(yeni.VIZE * 0.40 + but * 0.60);

                yeni.BUTUNLEME = but;


            }
            yeni.ORTALAMA = ort;

            if (ort < 60)
            {
                yeni.DURUM = false;

            }
            else
            {
                yeni.DURUM = true;
            }
            db.TBLNOTLAR.Add(yeni);
            db.SaveChanges();

            MessageBox.Show("Yeni Not Eklendi");
            NoteGetir();
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int secilensatirindeksi=dataGridView1.SelectedCells[0].RowIndex;
            int secilenkayitid = Convert.ToInt32(dataGridView1.Rows[secilensatirindeksi].Cells[0].Value.ToString());
            label28.Text=secilenkayitid.ToString();
            var kayitbul = db.TBLKULUP.Find(secilenkayitid);//find sadece id arar
            textBox12.Text = kayitbul.KULUPID.ToString();
            textBox13.Text=kayitbul.KULUPADI;

            var Dersbul = db.TBLDERS.Find(secilenkayitid);
            textBox16.Text = Dersbul.DERSID.ToString();
            textBox17.Text = Dersbul.DERSAD;

            
        }

        private void button47_Click(object sender, EventArgs e)
        {
            int guncellenecekkayitid=Convert.ToInt32(textBox12.Text);
            var güncellenecekayitbul=db.TBLKULUP.Find(guncellenecekkayitid);
            güncellenecekayitbul.KULUPADI=textBox13.Text;
            db.SaveChanges();
            MessageBox.Show("Kulüp Güncellendi");
            dataGridView1.DataSource=db.TBLKULUP.ToList();
        }

        private void button44_Click(object sender, EventArgs e)
        {
            DialogResult cevap = MessageBox.Show("Seçili kaydı silmek istediğinize emin misiniz?"
                ,"NOT SİLME",MessageBoxButtons.YesNo,MessageBoxIcon.Question);

            int verilenid=Convert.ToInt32(textBox14.Text);

            var silinecekayit=db.TBLNOTLAR.Find(verilenid);

            if (cevap==DialogResult.Yes)
            {
                db.TBLNOTLAR.Remove(silinecekayit);
                db.SaveChanges();
                MessageBox.Show("Sildim");
            }
            NoteGetir();
        }

        private void button48_Click(object sender, EventArgs e)
        {
            DialogResult cevap = MessageBox.Show("Seçili kaydı silmek istediğinize emin misiniz?"
                , "Ders Silme", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            int verilenid = Convert.ToInt32(textBox15.Text);

            var silinecekayit = db.TBLDERS.Find(verilenid);

            if (cevap == DialogResult.Yes)
            {
                db.TBLDERS.Remove(silinecekayit);
                db.SaveChanges();
                MessageBox.Show("Sildim");
            }
        }

        private void button49_Click(object sender, EventArgs e)
        {
            int guncellenecekkayitID = Convert.ToInt32(textBox16.Text);

            var guncellenecekkayitbul = db.TBLDERS.Find(guncellenecekkayitID);

            guncellenecekkayitbul.DERSAD = textBox17.Text;

            db.SaveChanges();

            MessageBox.Show("Kulüp Güncellendi");

            dataGridView1.DataSource = db.TBLDERS.ToList();
        }
    }
}
