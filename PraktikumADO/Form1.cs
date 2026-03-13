using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PraktikumADO
{
    public partial class Form1 : Form
    {
        MySqlConnection conn;
        MySqlCommand cmd;

        private void Koneksi()
        {
            conn = new MySqlConnection("Server=127.0.0.1; database=DBAkademiADO; UID=root; Password=Satoru12345;");
        }
        public Form1()
        {
            InitializeComponent();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try 
            {
                Koneksi();
                conn.Open();

                string query = "UPDATE Mahasiswa SET Alamat = 'Yogyakarta' WHERE NIM = '123110100001'";
                cmd = new MySqlCommand(query, conn);

                int hasil = cmd.ExecuteNonQuery();
                MessageBox.Show("Sip! Jumlah baris terpengaruh: " + hasil, "Update Berhasil",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);

                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Peringatan",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnConnect_Click(object sender, EventArgs e)
        {
            try
            {
                Koneksi(); 
                conn.Open();

                MessageBox.Show("Koneksi ke Database Berhasil", "Informasi", MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                conn.Close();

            }
            catch (Exception ex)
            {
                MessageBox.Show("Koneksi Gagal: " + ex.Message, "Peringatan",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
    }

        private void btnHitungMhs_Click(object sender, EventArgs e)
        {
            try
            {
                Koneksi();
                conn.Open();

                string query = "select count(*) from Mahasiswa";

                cmd = new MySqlCommand(query, conn);

                int jumlah = (int)cmd.ExecuteScalar();

                txtHasil.Text = jumlah.ToString();

                conn.Close();
            } 
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Peringatan",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
    }

        private void btnHitungMK_Click(object sender, EventArgs e)
        {
            try
            {
                Koneksi();
                conn.Open();

                string query = "SELECT COUNT(*) FROM MataKuliah";

                cmd = new MySqlCommand(query, conn);

                int jumlah = Convert.ToInt32(cmd.ExecuteScalar());

                txtHasil.Text = jumlah.ToString();

                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Peringatan",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnHitungDosen_Click(object sender, EventArgs e)
        {
            try
            {
                Koneksi();
                conn.Open();

                string query = "SELECT COUNT(*) FROM Dosen"; // Sesuai Latihan 1 [cite: 126]
                cmd = new MySqlCommand(query, conn);

                int jumlah = Convert.ToInt32(cmd.ExecuteScalar());
                txtHasil.Text = jumlah.ToString();

                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error Latihan 1: " + ex.Message);
            }
        }

        private void btnUpdateSKS_Click(object sender, EventArgs e)
        {
            try
            {
                Koneksi();
                conn.Open();

                
                string query = "UPDATE MataKuliah SET SKS = 4 WHERE KodeMK = 'IF210101'";
                cmd = new MySqlCommand(query, conn);

                int hasil = cmd.ExecuteNonQuery();
                MessageBox.Show($"Latihan 2 Berhasil! {hasil} data diperbarui.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);

                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error Latihan 2: " + ex.Message);
            }
        }

        private void btnInsertProdi_Click(object sender, EventArgs e)
        {
            try 
            {
                Koneksi();
                conn.Open();

                string query = "INSERT INTO ProgramStudi (KodeProdi, NamaProdi) VALUES ('MI01','Manajemen Informatika')";
                cmd = new MySqlCommand(query, conn);

                int hasil = cmd.ExecuteNonQuery();

                if (hasil > 0)
                {
                    MessageBox.Show("Latihan 3: Data Prodi Baru Berhasil Ditambahkan!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal Insert: " + ex.Message, "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }