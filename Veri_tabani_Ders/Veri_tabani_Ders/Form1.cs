using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Veri_tabani_Ders
{
    public partial class Form1 : Form
    {
        OleDbConnection baglan = new OleDbConnection(@"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\Users\BERKE\Desktop\Tablo1.accdb");
                                                     
        OleDbCommand cmd = new OleDbCommand();

        void listele()
        {
            try
            {
                baglan.Open();
                OleDbDataAdapter da = new OleDbDataAdapter("SELECT * FROM Table1", baglan);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridView1.DataSource = dt;
                baglan.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata oluştu: " + ex.Message);
            }
        }
         void text_clear()
        {
            ad_textBox1.Clear();
            soyad_textBox2.Clear();
            maas_textBox3.Clear();
        }
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            
        }

        private void listele_button1_Click(object sender, EventArgs e)
        {
            listele();

        }

        

        private void ekle_button2_Click(object sender, EventArgs e)
        {
            dataGridView1.ClearSelection();

            if (baglan.State == ConnectionState.Closed)
                baglan.Open();
            cmd.Connection = baglan;
            cmd.Parameters.Clear();

            cmd.CommandText = "INSERT INTO Table1 (adi, soyadi, maas) VALUES (@p1, @p2, @p3)";
            cmd.Parameters.AddWithValue("@p1", ad_textBox1.Text);
            cmd.Parameters.AddWithValue("@p2", soyad_textBox2.Text);
            cmd.Parameters.AddWithValue("@p3", Convert.ToInt32(maas_textBox3.Text));
            cmd.ExecuteNonQuery();
            MessageBox.Show("Ekleme Başarılı");
            baglan.Close();

            listele();

            text_clear();

        }

        private void sil_button3_Click(object sender, EventArgs e)
        {
            DialogResult soru = MessageBox.Show("Silmek İstediğinizden Emin Misiniz?", "Uyarı", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (soru == DialogResult.Yes)
            {
                if (baglan.State == ConnectionState.Closed)
                    baglan.Open();

                cmd.Connection = baglan;
                cmd.Parameters.Clear();

                cmd.CommandText = "DELETE FROM Table1 WHERE adi = @p1 AND soyadi = @p2";
                cmd.Parameters.AddWithValue("@p1", ad_textBox1.Text);
                cmd.Parameters.AddWithValue("@p2", soyad_textBox2.Text);

                cmd.ExecuteNonQuery();
                baglan.Close();


                listele();
                text_clear();
            }
            else
            {
                MessageBox.Show("İşlemden Vazgeçtiniz", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

        }

        private void guncelle_button4_Click(object sender, EventArgs e)
        {
                if (baglan.State == ConnectionState.Closed)
                    baglan.Open();

                cmd.Connection = baglan;
                cmd.Parameters.Clear();

                cmd.CommandText = "UPDATE Table1 SET adi = @p1, soyadi = @p2, maas = @p3 WHERE adi = @p4 AND soyadi = @p5";
                cmd.Parameters.AddWithValue("@p1", ad_textBox1.Text);
                cmd.Parameters.AddWithValue("@p2", soyad_textBox2.Text);
                cmd.Parameters.AddWithValue("@p3", Convert.ToInt32(maas_textBox3.Text));
                cmd.Parameters.AddWithValue("@p4", dataGridView1.CurrentRow.Cells["adi"].Value.ToString());
                cmd.Parameters.AddWithValue("@p5", dataGridView1.CurrentRow.Cells["soyadi"].Value.ToString());

                cmd.ExecuteNonQuery();
                baglan.Close();
                
                

                listele();
                text_clear();
           
    

        }

        private void ara_button5_Click(object sender, EventArgs e)
        {

        }
    }
}
