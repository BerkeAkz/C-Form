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

            cmd.CommandText = "INSERT INTO Table1 (adi, soyadi, maas) VALUES (@p1, @p2, @p3)";
            cmd.Parameters.AddWithValue("@p1", ad_textBox1.Text);
            cmd.Parameters.AddWithValue("@p2", soyad_textBox2.Text);
            cmd.Parameters.AddWithValue("@p3", Convert.ToInt32(maas_textBox3.Text));
            cmd.ExecuteNonQuery();
            MessageBox.Show("EKleme Başarılı");
            baglan.Close();

            listele();



        }
    }
}
