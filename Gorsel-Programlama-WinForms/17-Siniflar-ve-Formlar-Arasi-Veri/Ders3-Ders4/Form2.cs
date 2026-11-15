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
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }
        public int gelenZdegeri;
        public int gonderdigindeger;
        public string gelmesaj;
        public string gelmesaj2;
        
        private void button6_Click(object sender, EventArgs e)
        { 
            
            Form1 f = new Form1();
            f.Show();//Form 1 i göster ve git
            
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            label3.Text = gelenZdegeri.ToString();
            label4.Text = gonderdigindeger.ToString();

        }

        private void button1_Click(object sender, EventArgs e)
        {
            label6.Text = gelmesaj;

        }

        private void button2_Click(object sender, EventArgs e)
        {//modiers public yapınca formlar arası gözükür
            MessageBox.Show(gelmesaj2 + "");
        }
    }
}
