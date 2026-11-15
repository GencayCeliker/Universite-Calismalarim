using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Entity;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using uygulamax.ENTITY;

namespace uygulamax
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        UYGULAMAxEntities uxe= new UYGULAMAxEntities(); // veri tabanını adı atrık uxe temsil ediyor
        private void Form1_Load(object sender, EventArgs e)
        {
            dgvPersonel_Doldur();
        }

        private void dgvPersonel_Doldur()
        {
            //dgvPersonel.DataSource=uxe.dgvPersonel_Doldur().ToList(); // liste ettik bağladık

            var sonuc = from p in uxe.PERSONEL
                        join b in uxe.BOLUM
                      on p.Bolum equals b.Sira
                        select new
                        {
                            p.Ad,
                            p.Soyad,
                            p.TCKimlik,
                            b.BolumAdi
                        };
            dgvPersonel.DataSource = sonuc.ToList();
        }
    }
}
