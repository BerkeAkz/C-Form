namespace Veri_tabani_Ders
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
            this.label3 = new System.Windows.Forms.Label();
            this.ad_textBox1 = new System.Windows.Forms.TextBox();
            this.soyad_textBox2 = new System.Windows.Forms.TextBox();
            this.maas_textBox3 = new System.Windows.Forms.TextBox();
            this.listele_button1 = new System.Windows.Forms.Button();
            this.ekle_button2 = new System.Windows.Forms.Button();
            this.sil_button3 = new System.Windows.Forms.Button();
            this.guncelle_button4 = new System.Windows.Forms.Button();
            this.ara_button5 = new System.Windows.Forms.Button();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(83, 53);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(23, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Ad:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(83, 93);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(40, 13);
            this.label2.TabIndex = 1;
            this.label2.Text = "Soyad:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(83, 133);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(36, 13);
            this.label3.TabIndex = 2;
            this.label3.Text = "Maaş:";
            // 
            // ad_textBox1
            // 
            this.ad_textBox1.Location = new System.Drawing.Point(146, 53);
            this.ad_textBox1.Name = "ad_textBox1";
            this.ad_textBox1.Size = new System.Drawing.Size(100, 20);
            this.ad_textBox1.TabIndex = 3;
            // 
            // soyad_textBox2
            // 
            this.soyad_textBox2.Location = new System.Drawing.Point(146, 93);
            this.soyad_textBox2.Name = "soyad_textBox2";
            this.soyad_textBox2.Size = new System.Drawing.Size(100, 20);
            this.soyad_textBox2.TabIndex = 4;
            // 
            // maas_textBox3
            // 
            this.maas_textBox3.Location = new System.Drawing.Point(146, 133);
            this.maas_textBox3.Name = "maas_textBox3";
            this.maas_textBox3.Size = new System.Drawing.Size(100, 20);
            this.maas_textBox3.TabIndex = 5;
            // 
            // listele_button1
            // 
            this.listele_button1.Location = new System.Drawing.Point(76, 212);
            this.listele_button1.Name = "listele_button1";
            this.listele_button1.Size = new System.Drawing.Size(75, 23);
            this.listele_button1.TabIndex = 6;
            this.listele_button1.Text = "Listele";
            this.listele_button1.UseVisualStyleBackColor = true;
            this.listele_button1.Click += new System.EventHandler(this.listele_button1_Click);
            // 
            // ekle_button2
            // 
            this.ekle_button2.Location = new System.Drawing.Point(171, 212);
            this.ekle_button2.Name = "ekle_button2";
            this.ekle_button2.Size = new System.Drawing.Size(75, 23);
            this.ekle_button2.TabIndex = 7;
            this.ekle_button2.Text = "Ekle";
            this.ekle_button2.UseVisualStyleBackColor = true;
            this.ekle_button2.Click += new System.EventHandler(this.ekle_button2_Click);
            // 
            // sil_button3
            // 
            this.sil_button3.Location = new System.Drawing.Point(267, 212);
            this.sil_button3.Name = "sil_button3";
            this.sil_button3.Size = new System.Drawing.Size(75, 23);
            this.sil_button3.TabIndex = 8;
            this.sil_button3.Text = "Sil";
            this.sil_button3.UseVisualStyleBackColor = true;
            this.sil_button3.Click += new System.EventHandler(this.sil_button3_Click);
            // 
            // guncelle_button4
            // 
            this.guncelle_button4.Location = new System.Drawing.Point(367, 212);
            this.guncelle_button4.Name = "guncelle_button4";
            this.guncelle_button4.Size = new System.Drawing.Size(75, 23);
            this.guncelle_button4.TabIndex = 9;
            this.guncelle_button4.Text = "güncelle";
            this.guncelle_button4.UseVisualStyleBackColor = true;
            this.guncelle_button4.Click += new System.EventHandler(this.guncelle_button4_Click);
            // 
            // ara_button5
            // 
            this.ara_button5.Location = new System.Drawing.Point(468, 212);
            this.ara_button5.Name = "ara_button5";
            this.ara_button5.Size = new System.Drawing.Size(75, 23);
            this.ara_button5.TabIndex = 10;
            this.ara_button5.Text = "Ara";
            this.ara_button5.UseVisualStyleBackColor = true;
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(67, 263);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(476, 150);
            this.dataGridView1.TabIndex = 11;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(628, 450);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.ara_button5);
            this.Controls.Add(this.guncelle_button4);
            this.Controls.Add(this.sil_button3);
            this.Controls.Add(this.ekle_button2);
            this.Controls.Add(this.listele_button1);
            this.Controls.Add(this.maas_textBox3);
            this.Controls.Add(this.soyad_textBox2);
            this.Controls.Add(this.ad_textBox1);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox ad_textBox1;
        private System.Windows.Forms.TextBox soyad_textBox2;
        private System.Windows.Forms.TextBox maas_textBox3;
        private System.Windows.Forms.Button listele_button1;
        private System.Windows.Forms.Button ekle_button2;
        private System.Windows.Forms.Button sil_button3;
        private System.Windows.Forms.Button guncelle_button4;
        private System.Windows.Forms.Button ara_button5;
        private System.Windows.Forms.DataGridView dataGridView1;
    }
}

