using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Media;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using System.Security.Cryptography;

namespace Ders_6__Progressbar_
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //progressBar1.Value = progressBar1.Value + 10;
            
            if (progressBar1.Value < 100)
            {
                progressBar1.Value += 10;

                label1.Text = "% " + progressBar1.Value;
            }
            else
            {
                progressBar1.Value = 0;
            }


        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (progressBar1.Value >0)
            {
                progressBar1.Value -= 10;

                label1.Text = "% " + progressBar1.Value;
            }
            else
            {
                progressBar1.Value = 100;
            }
        }
        private void timer1_Tick(object sender, EventArgs e)
        {
            if (progressBar2.Value<100)
            {
                progressBar2.Value += 10;

                label2.Text="% " + progressBar2.Value;
            }
            else
            {
                progressBar2.Value = 0;
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            timer1.Start();
        }

        private void timer2_Tick(object sender, EventArgs e)
        {
            int sayac = int.Parse(label4.Text);

            sayac++;

            label4.Text=sayac.ToString();
        }
        private void button4_Click(object sender, EventArgs e)
        {
            timer2.Start();
            button5.Visible = true;
        }

        private void button5_Click(object sender, EventArgs e)
        {
            timer2.Stop();
        }
        private void button6_Click(object sender, EventArgs e)
        {
            timer2.Stop();
            label4.Text ="0";           
        }

        SoundPlayer player=new SoundPlayer();
        private void timer3_Tick(object sender, EventArgs e)
        {
            DateTime simdi = DateTime.Now;
           
            DateTime alarmsaati = dateTimePicker1.Value;

            if (simdi.Hour==alarmsaati.Hour && simdi.Minute==alarmsaati.Minute && simdi.Second==alarmsaati.Second)
            {
                timer3.Stop();
                label7.Text = "Uyan Lütfen.... :)  ";

                player.SoundLocation = @"E:\Alarm06.wav";
                player.PlayLooping();
            }
        }
        private void button9_Click(object sender, EventArgs e)
        {
            timer3.Start();
            label7.Text = "Seni " + dateTimePicker1.Value.Hour + ":" + dateTimePicker1.Value.Minute + "\n 'da uyandıracağım!";
        }
    }
}
