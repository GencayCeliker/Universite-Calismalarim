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

namespace ders5_progressBar_
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //progressBar1.Value += 1;

            progressBar1.Value = progressBar1.Value+1;

            label1.Text= progressBar1.Value.ToString();
            if (progressBar1.Value==10)
            {
                progressBar1.Value = 0;
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (progressBar2.Value<=10)
            {
                progressBar2.Value += 1; //değerini 1 artır
                label2.Text= progressBar2.Value.ToString();
            }
            if(progressBar2.Value>=10)
            {
                progressBar2.Value = 0;
                label2.Text = progressBar2.Value.ToString();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            timer1.Start(); // basıldığı zaman çalışacak
        }

        private void button3_Click(object sender, EventArgs e)
        {   //başlat
            timer2.Start();
            button5.Visible = Enabled;
        }

        private void timer2_Tick(object sender, EventArgs e)
        {
            int sayac = int.Parse(label4.Text);

            sayac++;

            label4.Text= sayac.ToString();
        }

        private void button4_Click(object sender, EventArgs e)
        {   //dur
            timer2.Stop();

            label4.Text = "0";

            button5.Visible= false;
            button6.Visible= false;
        }

        private void button5_Click(object sender, EventArgs e)
        {   //duraklat
            timer2.Stop();
            button6.Visible = Enabled;

        }

        private void button6_Click(object sender, EventArgs e)
        {   //devam et
            timer2.Start();
        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void button8_Click(object sender, EventArgs e)
        {
            timer3.Start();
            label7.Text = "Alarm Kuruldu!";
            button8.Enabled = false;
        }
        SoundPlayer alarm= new SoundPlayer();
        
        
        private void timer3_Tick(object sender, EventArgs e)
        {
            DateTime simdi = DateTime.Now; //simdiki zamanı al tarih
            DateTime alarmzamanı = dateTimePicker1.Value;

            if (simdi.Hour==alarmzamanı.Hour && simdi.Minute==alarmzamanı.Minute && simdi.Second==alarmzamanı.Second)
            {
                timer3.Stop();
                label7.Text = "Alarm Çalıyor...";

                alarm.SoundLocation = @"C:\Users\Excalibur\Desktop\Alarm07.wav";
                alarm.PlayLooping();

                if (DateTime.Now>=alarmzamanı)
                {
                    alarm.Play();
                    timer3.Stop();
                }
            }


        }

        private void button7_Click(object sender, EventArgs e)
        {
            timer3.Stop();
            button8.Enabled = Enabled;
            label7.Text = "Alarm yok";
            alarm.Stop();

        }
        private DateTime alarmzamanı;
        private void button9_Click(object sender, EventArgs e)
        {
            alarm.Stop();
            int erteleme=(int)numericUpDown1.Value;
            alarmzamanı=DateTime.Now.AddMinutes(erteleme);
            dateTimePicker1.Value=dateTimePicker1.Value.AddMinutes(erteleme);
            if (DateTime.Now>=alarmzamanı)
            {
                alarm.Play();
                timer3.Stop();
            }
            timer3.Start();
            label7.Text = " ";
        }
    }
}
