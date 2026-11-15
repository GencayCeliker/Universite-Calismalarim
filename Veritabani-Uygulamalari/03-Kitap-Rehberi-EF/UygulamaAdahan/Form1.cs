using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography.Pkcs;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace UygulamaAdahan
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        DbAdahanEntities db=  new  DbAdahanEntities();
        private void Form1_Load(object sender, EventArgs e)
        {
            var kitaplar =db.TBLKITAP.ToList();

            dataGridView1.DataSource = kitaplar;

            dataGridView1.Font = new Font("verdana", 12, FontStyle.Bold);

            dataGridView1.Columns[0].Width = 60;

            dataGridView1.Columns[0].HeaderText = "ID";

            dataGridView1.ForeColor = Color.Green;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            TBLKITAP yeni = new TBLKITAP();
            yeni.KTAPADI=textBox2.Text;
            yeni.YAZAR=textBox3.Text;
            yeni.TURU=textBox4.Text;

            db.TBLKITAP.Add(yeni);
            db.SaveChanges();
            MessageBox.Show("Başarıyla kaydedildi");

            var kitaplar = db.TBLKITAP.ToList();
            dataGridView1.DataSource = kitaplar;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            int silinecekkitapID=Convert.ToInt32(textBox1.Text);
            var silinecekkitap=db.TBLKITAP.Find(silinecekkitapID);

            db.TBLKITAP.Remove(silinecekkitap);
            db.SaveChanges();
            MessageBox.Show("Kitap Başarıyla silindi!");
            var kitaplar =db.TBLKITAP.ToList();
            dataGridView1.DataSource = kitaplar;

            textBox1.Text = " ";
            textBox2.Text = " ";
            textBox3.Text = " ";
            textBox4.Text = " ";
        }

        private void button3_Click(object sender, EventArgs e)
        {
            var guncellencekkitap=db.TBLKITAP.Find(int.Parse(textBox1.Text));

            guncellencekkitap.KTAPADI = textBox2.Text;
            guncellencekkitap.YAZAR = textBox3.Text;
            guncellencekkitap.TURU= textBox4.Text;

            db.SaveChanges();
            MessageBox.Show("Kitap Güncellendi!");

            var kitaplar=db.TBLKITAP.ToList();
            dataGridView1.DataSource= kitaplar;
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
           
            int satirno = dataGridView1.SelectedCells[0].RowIndex;

           
            int secilenKitapID = int.Parse(dataGridView1.Rows[satirno].Cells[0].Value.ToString());
  



            var guncellenecekKitap = db.TBLKITAP.Find(secilenKitapID);

            textBox1.Text = guncellenecekKitap.ID.ToString();
            textBox2.Text = guncellenecekKitap.KTAPADI.ToString();
            textBox3.Text = guncellenecekKitap.YAZAR.ToString();
            textBox4.Text = guncellenecekKitap.TURU.ToString();
        }
    }
}
