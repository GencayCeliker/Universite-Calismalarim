namespace _13112024Odev
{
    partial class Form1
    {
        /// <summary>
        ///Gerekli tasarımcı değişkeni.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///Kullanılan tüm kaynakları temizleyin.
        /// </summary>
        ///<param name="disposing">yönetilen kaynaklar dispose edilmeliyse doğru; aksi halde yanlış.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer üretilen kod

        /// <summary>
        /// Tasarımcı desteği için gerekli metot - bu metodun 
        ///içeriğini kod düzenleyici ile değiştirmeyin.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.TbVize = new System.Windows.Forms.TextBox();
            this.TbFinal = new System.Windows.Forms.TextBox();
            this.BtnOrt = new System.Windows.Forms.Button();
            this.lblVizefinal = new System.Windows.Forms.Label();
            this.BtnSayiKaresi = new System.Windows.Forms.Button();
            this.BtnKarısk = new System.Windows.Forms.Button();
            this.BtnInputBox = new System.Windows.Forms.Button();
            this.BtnOperator = new System.Windows.Forms.Button();
            this.BtnKatınıBulma = new System.Windows.Forms.Button();
            this.BtnKucukSayiBul = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.button3 = new System.Windows.Forms.Button();
            this.textBox3 = new System.Windows.Forms.TextBox();
            this.button4 = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.textBox4 = new System.Windows.Forms.TextBox();
            this.button5 = new System.Windows.Forms.Button();
            this.label5 = new System.Windows.Forms.Label();
            this.textBox5 = new System.Windows.Forms.TextBox();
            this.button6 = new System.Windows.Forms.Button();
            this.button7 = new System.Windows.Forms.Button();
            this.button8 = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label1.Location = new System.Drawing.Point(14, 17);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(55, 26);
            this.label1.TabIndex = 0;
            this.label1.Text = "Vize";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label2.Location = new System.Drawing.Point(137, 17);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(59, 26);
            this.label2.TabIndex = 1;
            this.label2.Text = "Final";
            // 
            // TbVize
            // 
            this.TbVize.Location = new System.Drawing.Point(7, 60);
            this.TbVize.Multiline = true;
            this.TbVize.Name = "TbVize";
            this.TbVize.Size = new System.Drawing.Size(115, 38);
            this.TbVize.TabIndex = 2;
            // 
            // TbFinal
            // 
            this.TbFinal.Location = new System.Drawing.Point(142, 60);
            this.TbFinal.Multiline = true;
            this.TbFinal.Name = "TbFinal";
            this.TbFinal.Size = new System.Drawing.Size(101, 38);
            this.TbFinal.TabIndex = 3;
            // 
            // BtnOrt
            // 
            this.BtnOrt.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.BtnOrt.Location = new System.Drawing.Point(249, 22);
            this.BtnOrt.Name = "BtnOrt";
            this.BtnOrt.Size = new System.Drawing.Size(120, 75);
            this.BtnOrt.TabIndex = 4;
            this.BtnOrt.Text = "Geçti Mi ?      Kaldı Mı ?";
            this.BtnOrt.UseVisualStyleBackColor = true;
            this.BtnOrt.Click += new System.EventHandler(this.BtnOrt_Click);
            // 
            // lblVizefinal
            // 
            this.lblVizefinal.AutoSize = true;
            this.lblVizefinal.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblVizefinal.Location = new System.Drawing.Point(92, 114);
            this.lblVizefinal.MinimumSize = new System.Drawing.Size(75, 0);
            this.lblVizefinal.Name = "lblVizefinal";
            this.lblVizefinal.Size = new System.Drawing.Size(75, 20);
            this.lblVizefinal.TabIndex = 5;
            this.lblVizefinal.Text = "____";
            this.lblVizefinal.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // BtnSayiKaresi
            // 
            this.BtnSayiKaresi.Location = new System.Drawing.Point(7, 150);
            this.BtnSayiKaresi.Name = "BtnSayiKaresi";
            this.BtnSayiKaresi.Size = new System.Drawing.Size(358, 48);
            this.BtnSayiKaresi.TabIndex = 6;
            this.BtnSayiKaresi.Text = "Bir sayı iste bu sayının karesinin 2 katını butona yaz";
            this.BtnSayiKaresi.UseVisualStyleBackColor = true;
            this.BtnSayiKaresi.Click += new System.EventHandler(this.BtnSayiKaresi_Click);
            // 
            // BtnKarısk
            // 
            this.BtnKarısk.Location = new System.Drawing.Point(7, 204);
            this.BtnKarısk.Name = "BtnKarısk";
            this.BtnKarısk.Size = new System.Drawing.Size(358, 48);
            this.BtnKarısk.TabIndex = 7;
            this.BtnKarısk.Text = "3 sayı iste ortalamasını formun başlığına,toplamını buton  üzerine çarpımlarını m" +
    "essagebox ile yaz";
            this.BtnKarısk.UseVisualStyleBackColor = true;
            this.BtnKarısk.Click += new System.EventHandler(this.BtnKarısk_Click);
            // 
            // BtnInputBox
            // 
            this.BtnInputBox.Location = new System.Drawing.Point(7, 258);
            this.BtnInputBox.Name = "BtnInputBox";
            this.BtnInputBox.Size = new System.Drawing.Size(358, 48);
            this.BtnInputBox.TabIndex = 8;
            this.BtnInputBox.Text = "InputBox ile alınan mesajı MessageBox ile yaz";
            this.BtnInputBox.UseVisualStyleBackColor = true;
            this.BtnInputBox.Click += new System.EventHandler(this.BtnInputBox_Click);
            // 
            // BtnOperator
            // 
            this.BtnOperator.Location = new System.Drawing.Point(7, 312);
            this.BtnOperator.Name = "BtnOperator";
            this.BtnOperator.Size = new System.Drawing.Size(358, 48);
            this.BtnOperator.TabIndex = 9;
            this.BtnOperator.Text = "2 sayı ve bir operatör (+,-,/,*)isteyip sonucu yaz()if ile yap";
            this.BtnOperator.UseVisualStyleBackColor = true;
            this.BtnOperator.Click += new System.EventHandler(this.BtnOperator_Click);
            // 
            // BtnKatınıBulma
            // 
            this.BtnKatınıBulma.Location = new System.Drawing.Point(7, 366);
            this.BtnKatınıBulma.Name = "BtnKatınıBulma";
            this.BtnKatınıBulma.Size = new System.Drawing.Size(358, 48);
            this.BtnKatınıBulma.TabIndex = 10;
            this.BtnKatınıBulma.Text = "Benden aldığın sayının 4 ve 6 nın katı olup olmadığını yaz";
            this.BtnKatınıBulma.UseVisualStyleBackColor = true;
            this.BtnKatınıBulma.Click += new System.EventHandler(this.BtnKatınıBulma_Click);
            // 
            // BtnKucukSayiBul
            // 
            this.BtnKucukSayiBul.Location = new System.Drawing.Point(462, 22);
            this.BtnKucukSayiBul.Name = "BtnKucukSayiBul";
            this.BtnKucukSayiBul.Size = new System.Drawing.Size(358, 48);
            this.BtnKucukSayiBul.TabIndex = 11;
            this.BtnKucukSayiBul.Text = "3 farklı sayı isteyip en küçük sayıyı bul";
            this.BtnKucukSayiBul.UseVisualStyleBackColor = true;
            this.BtnKucukSayiBul.Click += new System.EventHandler(this.BtnKucukSayiBul_Click);
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(462, 76);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(358, 48);
            this.button1.TabIndex = 12;
            this.button1.Text = "2 Sayı isteyip Büyük Sayıdan Küçük Sayıyı çıkarıp sonucu söyle";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(462, 130);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(358, 48);
            this.button2.TabIndex = 13;
            this.button2.Text = "Yandaki Sayının küpünün 2 katının 5 eksiğini bul";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(380, 130);
            this.textBox1.Multiline = true;
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(76, 48);
            this.textBox1.TabIndex = 14;
            // 
            // textBox2
            // 
            this.textBox2.Location = new System.Drawing.Point(380, 184);
            this.textBox2.Multiline = true;
            this.textBox2.Name = "textBox2";
            this.textBox2.Size = new System.Drawing.Size(76, 48);
            this.textBox2.TabIndex = 16;
            // 
            // button3
            // 
            this.button3.Location = new System.Drawing.Point(462, 184);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(358, 48);
            this.button3.TabIndex = 15;
            this.button3.Text = "Yandaki Sayının küpünün karesini bul";
            this.button3.UseVisualStyleBackColor = true;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // textBox3
            // 
            this.textBox3.Location = new System.Drawing.Point(380, 238);
            this.textBox3.Multiline = true;
            this.textBox3.Name = "textBox3";
            this.textBox3.Size = new System.Drawing.Size(76, 48);
            this.textBox3.TabIndex = 18;
            // 
            // button4
            // 
            this.button4.Location = new System.Drawing.Point(462, 238);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(281, 48);
            this.button4.TabIndex = 17;
            this.button4.Text = "Yandaki Sayı Tek mi ? Çift mi ?";
            this.button4.UseVisualStyleBackColor = true;
            this.button4.Click += new System.EventHandler(this.button4_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label3.Location = new System.Drawing.Point(750, 246);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(0, 26);
            this.label3.TabIndex = 19;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label4.Location = new System.Drawing.Point(750, 300);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(0, 26);
            this.label4.TabIndex = 22;
            // 
            // textBox4
            // 
            this.textBox4.Location = new System.Drawing.Point(380, 292);
            this.textBox4.Multiline = true;
            this.textBox4.Name = "textBox4";
            this.textBox4.Size = new System.Drawing.Size(76, 48);
            this.textBox4.TabIndex = 21;
            // 
            // button5
            // 
            this.button5.Location = new System.Drawing.Point(462, 292);
            this.button5.Name = "button5";
            this.button5.Size = new System.Drawing.Size(281, 48);
            this.button5.TabIndex = 20;
            this.button5.Text = "Sayı Pozitif mi ? Negatif Mi  ? Sıfır Mı?";
            this.button5.UseVisualStyleBackColor = true;
            this.button5.Click += new System.EventHandler(this.button5_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label5.Location = new System.Drawing.Point(750, 354);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(0, 26);
            this.label5.TabIndex = 25;
            // 
            // textBox5
            // 
            this.textBox5.Location = new System.Drawing.Point(380, 346);
            this.textBox5.Multiline = true;
            this.textBox5.Name = "textBox5";
            this.textBox5.Size = new System.Drawing.Size(76, 48);
            this.textBox5.TabIndex = 24;
            // 
            // button6
            // 
            this.button6.Location = new System.Drawing.Point(462, 346);
            this.button6.Name = "button6";
            this.button6.Size = new System.Drawing.Size(281, 48);
            this.button6.TabIndex = 23;
            this.button6.Text = "Yanda fiyatı girilen ürüne %20 indirim yapıldığında yeni fiyatını bulunuz";
            this.button6.UseVisualStyleBackColor = true;
            this.button6.Click += new System.EventHandler(this.button6_Click);
            // 
            // button7
            // 
            this.button7.Location = new System.Drawing.Point(462, 400);
            this.button7.Name = "button7";
            this.button7.Size = new System.Drawing.Size(358, 48);
            this.button7.TabIndex = 26;
            this.button7.Text = "Benden aldığın sayı 3 ve 5 in katı mı ?";
            this.button7.UseVisualStyleBackColor = true;
            this.button7.Click += new System.EventHandler(this.button7_Click);
            // 
            // button8
            // 
            this.button8.Location = new System.Drawing.Point(202, 580);
            this.button8.Name = "button8";
            this.button8.Size = new System.Drawing.Size(358, 48);
            this.button8.TabIndex = 27;
            this.button8.Text = "Benden aldığın sayı 3 ve 5 in katı mı ?";
            this.button8.UseVisualStyleBackColor = true;
            this.button8.Click += new System.EventHandler(this.button8_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ControlDark;
            this.ClientSize = new System.Drawing.Size(1091, 741);
            this.Controls.Add(this.button8);
            this.Controls.Add(this.button7);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.textBox5);
            this.Controls.Add(this.button6);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.textBox4);
            this.Controls.Add(this.button5);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.textBox3);
            this.Controls.Add(this.button4);
            this.Controls.Add(this.textBox2);
            this.Controls.Add(this.button3);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.BtnKucukSayiBul);
            this.Controls.Add(this.BtnKatınıBulma);
            this.Controls.Add(this.BtnOperator);
            this.Controls.Add(this.BtnInputBox);
            this.Controls.Add(this.BtnKarısk);
            this.Controls.Add(this.BtnSayiKaresi);
            this.Controls.Add(this.lblVizefinal);
            this.Controls.Add(this.BtnOrt);
            this.Controls.Add(this.TbFinal);
            this.Controls.Add(this.TbVize);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox TbVize;
        private System.Windows.Forms.TextBox TbFinal;
        private System.Windows.Forms.Button BtnOrt;
        private System.Windows.Forms.Label lblVizefinal;
        private System.Windows.Forms.Button BtnSayiKaresi;
        private System.Windows.Forms.Button BtnKarısk;
        private System.Windows.Forms.Button BtnInputBox;
        private System.Windows.Forms.Button BtnOperator;
        private System.Windows.Forms.Button BtnKatınıBulma;
        private System.Windows.Forms.Button BtnKucukSayiBul;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.TextBox textBox2;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.TextBox textBox3;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox textBox4;
        private System.Windows.Forms.Button button5;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox textBox5;
        private System.Windows.Forms.Button button6;
        private System.Windows.Forms.Button button7;
        private System.Windows.Forms.Button button8;
    }
}

