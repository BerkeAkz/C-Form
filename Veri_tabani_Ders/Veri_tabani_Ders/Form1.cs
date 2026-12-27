using System;
using System.Data;
using System.Data.OleDb;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Veri_tabani_Ders
{
    public partial class Form1 : Form
    {
        OleDbConnection baglan = new OleDbConnection(@"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\Users\BERKE\Desktop\Tablo1.accdb");
        OleDbCommand komut = new OleDbCommand();
        DataTable dt = new DataTable();

        void listele()
        {
            if (baglan.State == ConnectionState.Closed)
                baglan.Open();
            dt.Clear();
            OleDbDataAdapter da = new OleDbDataAdapter("SELECT * FROM Table1", baglan);
            da.Fill(dt);
            dataGridView1.DataSource = dt;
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
            dt.Clear();
            if (baglan.State == ConnectionState.Closed)
                baglan.Open();
            komut.Connection = baglan;
            komut.CommandText = "INSERT INTO Table1(adi,soyadi,maas) VALUES('" + ad_textBox1.Text + "', '" + soyad_textBox2.Text + "'," + Convert.ToInt32(maas_textBox3.Text) + ")";
            komut.ExecuteNonQuery();
            MessageBox.Show("EKLEME BAŞARILI");
            listele();
            text_clear();
        }

        private void sil_button3_Click(object sender, EventArgs e)
        {
            DialogResult cevap;
            cevap = MessageBox.Show("silmek istediğinizden emin misiniz?", "Uyarı", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (cevap == DialogResult.Yes)
            {
                if (baglan.State == ConnectionState.Closed)
                    baglan.Open();
                OleDbCommand komut = new OleDbCommand("DELETE FROM Table1 WHERE adi='" + ad_textBox1.Text + "' AND soyadi='" + soyad_textBox2.Text + "'", baglan);
                komut.ExecuteNonQuery();
                komut.Dispose();
                MessageBox.Show("Silinme işlemi tamamlandı.");
            }
        }

        private void guncelle_button4_Click(object sender, EventArgs e)
        {
            if (baglan.State == ConnectionState.Closed)
                baglan.Open();
            OleDbCommand komut = new OleDbCommand("UPDATE Table1 SET maas=" + Convert.ToDouble(maas_textBox3.Text) + " WHERE adi='" + ad_textBox1.Text + "' AND soyadi='" + soyad_textBox2.Text + "'", baglan);
            komut.ExecuteNonQuery();
            komut.Dispose();
            MessageBox.Show("Maaş güncellendi.");
            dt.Clear();
            listele();
            text_clear();
        }

        private void ara_button5_Click(object sender, EventArgs e)
        {
            if (baglan.State == ConnectionState.Closed)
                baglan.Open();
            DataTable dt = new DataTable();
            OleDbDataAdapter da = new OleDbDataAdapter("SELECT * FROM Table1 WHERE adi='" + ad_textBox1.Text + "'", baglan);
            da.Fill(dt);
            dataGridView1.DataSource = dt;
        }
    }
}