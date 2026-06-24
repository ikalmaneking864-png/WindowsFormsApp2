using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace WindowsFormsApp2
{
    public partial class Fikar : Form
    {
        string koneksi =
            "server=localhost;database=data_mahasiswa;uid=root;pwd=;";

        public Fikar()
        {
            InitializeComponent();
        }

        private void Fikar_Load(object sender, EventArgs e)
        {
            // ComboBox Jenis Kelamin
            comboBox1.Items.Add("Laki-Laki");
            comboBox1.Items.Add("Perempuan");

            // ComboBox Jurusan
            comboBox2.Items.Add("Informatika");
            comboBox2.Items.Add("Keperawatan");
            comboBox2.Items.Add("Perikanan");

            // Design DataGridView
            dataGridView1.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dataGridView1.BackgroundColor = Color.White;
            dataGridView1.BorderStyle = BorderStyle.None;

            dataGridView1.ColumnHeadersDefaultCellStyle.BackColor =
                Color.SlateGray;

            dataGridView1.ColumnHeadersDefaultCellStyle.ForeColor =
                Color.White;

            dataGridView1.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 10, FontStyle.Bold);

            dataGridView1.EnableHeadersVisualStyles = false;

            dataGridView1.DefaultCellStyle.Font =
                new Font("Segoe UI", 9);

            dataGridView1.RowTemplate.Height = 30;

            dataGridView1.RowsDefaultCellStyle.BackColor =
                Color.White;

            dataGridView1.AlternatingRowsDefaultCellStyle.BackColor =
                Color.WhiteSmoke;

            dataGridView1.DefaultCellStyle.SelectionBackColor =
                Color.LightSteelBlue;

            dataGridView1.DefaultCellStyle.SelectionForeColor =
                Color.Black;

            dataGridView1.CellBorderStyle =
                DataGridViewCellBorderStyle.SingleHorizontal;

            dataGridView1.RowHeadersVisible = false;

            dataGridView1.GridColor =
                Color.Gainsboro;

            dataGridView1.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dataGridView1.MultiSelect = false;

            TampilData();
        }

        private void TampilData()
        {
            try
            {
                MySqlConnection conn =
                    new MySqlConnection(koneksi);

                conn.Open();

                string query =
                    "SELECT * FROM mahasiswa";

                MySqlDataAdapter da =
                    new MySqlDataAdapter(query, conn);

                DataTable dt =
                    new DataTable();

                da.Fill(dt);

                dataGridView1.DataSource = dt;

                dataGridView1.ClearSelection();

                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // SIMPAN
        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                MySqlConnection conn =
                    new MySqlConnection(koneksi);

                conn.Open();

                string query =
                    "INSERT INTO mahasiswa " +
                    "(nim,nama,alamat,no_hp,jenis_kelamin,jurusan) " +
                    "VALUES " +
                    "(@nim,@nama,@alamat,@hp,@jk,@jurusan)";

                MySqlCommand cmd =
                    new MySqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@nim", textBox1.Text);
                cmd.Parameters.AddWithValue("@nama", textBox2.Text);
                cmd.Parameters.AddWithValue("@alamat", textBox3.Text);
                cmd.Parameters.AddWithValue("@hp", textBox4.Text);
                cmd.Parameters.AddWithValue("@jk", comboBox1.Text);
                cmd.Parameters.AddWithValue("@jurusan", comboBox2.Text);

                cmd.ExecuteNonQuery();

                conn.Close();

                MessageBox.Show("Data berhasil disimpan");

                TampilData();
                ClearForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // EDIT
        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                MySqlConnection conn =
                    new MySqlConnection(koneksi);

                conn.Open();

                string query =
                    "UPDATE mahasiswa SET " +
                    "nama=@nama," +
                    "alamat=@alamat," +
                    "no_hp=@hp," +
                    "jenis_kelamin=@jk," +
                    "jurusan=@jurusan " +
                    "WHERE nim=@nim";

                MySqlCommand cmd =
                    new MySqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@nim", textBox1.Text);
                cmd.Parameters.AddWithValue("@nama", textBox2.Text);
                cmd.Parameters.AddWithValue("@alamat", textBox3.Text);
                cmd.Parameters.AddWithValue("@hp", textBox4.Text);
                cmd.Parameters.AddWithValue("@jk", comboBox1.Text);
                cmd.Parameters.AddWithValue("@jurusan", comboBox2.Text);

                cmd.ExecuteNonQuery();

                conn.Close();

                MessageBox.Show("Data berhasil diubah");

                TampilData();
                ClearForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // HAPUS
        private void button3_Click(object sender, EventArgs e)
        {
            // Jika belum memilih data
            if (textBox1.Text.Trim() == "")
            {
                MessageBox.Show(
                    "Tolong pilih data mahasiswa yang ingin dihapus terlebih dahulu!",
                    "Peringatan",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            // Konfirmasi hapus
            DialogResult hasil = MessageBox.Show(
                "Apakah Anda yakin ingin menghapus data mahasiswa ini?",
                "Konfirmasi Hapus",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (hasil == DialogResult.Yes)
            {
                try
                {
                    MySqlConnection conn =
                        new MySqlConnection(koneksi);

                    conn.Open();

                    string query =
                        "DELETE FROM mahasiswa WHERE nim=@nim";

                    MySqlCommand cmd =
                        new MySqlCommand(query, conn);

                    cmd.Parameters.AddWithValue("@nim", textBox1.Text);

                    int rows = cmd.ExecuteNonQuery();

                    conn.Close();

                    if (rows > 0)
                    {
                        MessageBox.Show(
                            "Data mahasiswa berhasil dihapus.",
                            "Informasi",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show(
                            "Data mahasiswa tidak ditemukan.",
                            "Informasi",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
                    }

                    TampilData();
                    ClearForm();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        ex.Message,
                        "Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
        }

        // CARI
        private void button4_Click(object sender, EventArgs e)
        {
            try
            {
                MySqlConnection conn =
                    new MySqlConnection(koneksi);

                conn.Open();

                string query =
                    "SELECT * FROM mahasiswa WHERE nim LIKE '%" +
                    textBox1.Text + "%'";

                MySqlDataAdapter da =
                    new MySqlDataAdapter(query, conn);

                DataTable dt =
                    new DataTable();

                da.Fill(dt);

                dataGridView1.DataSource = dt;

                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // KELUAR
        private void button5_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        // KLIK DATAGRIDVIEW
        private void dataGridView1_CellClick(
            object sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row =
                    dataGridView1.Rows[e.RowIndex];

                textBox1.Text = row.Cells["nim"].Value.ToString();
                textBox2.Text = row.Cells["nama"].Value.ToString();
                textBox3.Text = row.Cells["alamat"].Value.ToString();
                textBox4.Text = row.Cells["no_hp"].Value.ToString();

                comboBox1.Text =
                    row.Cells["jenis_kelamin"].Value.ToString();

                comboBox2.Text =
                    row.Cells["jurusan"].Value.ToString();
            }
        }

        private void ClearForm()
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();

            comboBox1.SelectedIndex = -1;
            comboBox2.SelectedIndex = -1;

            textBox1.Focus();

            dataGridView1.ClearSelection();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e) { }
        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e) { }
        private void label1_Click(object sender, EventArgs e) { }
        private void label2_Click(object sender, EventArgs e) { }
        private void label3_Click(object sender, EventArgs e) { }
        private void label4_Click(object sender, EventArgs e) { }
        private void label5_Click(object sender, EventArgs e) { }
        private void label6_Click(object sender, EventArgs e) { }
        private void label7_Click(object sender, EventArgs e) { }
        private void textBox1_TextChanged(object sender, EventArgs e) { }
        private void textBox3_TextChanged(object sender, EventArgs e) { }
        private void panel2_Paint(object sender, PaintEventArgs e) { }
    }
}