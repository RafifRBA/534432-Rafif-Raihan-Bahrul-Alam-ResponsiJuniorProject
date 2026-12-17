using Npgsql;
using System.Data;


namespace _534432_ResponsiJunpro
{
    public partial class Form1 : Form
    {
        private readonly string connectionString = "Host=localhost;Port=5436;Username=postgres;Password=informatika;Database=responsi-junpro-534432";

        private int? selectedId = null;
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadComboProyek();
            LoadComboStatus();
            LoadData();
        }

        private void LoadData()
        {
            try
            {
                using var conn = new NpgsqlConnection(connectionString);
                conn.Open();
                using var cmd = new NpgsqlCommand("SELECT * FROM dev_select()", conn);

                DataTable dt = new DataTable();
                dt.Load(cmd.ExecuteReader());
                dgvPerforma.DataSource = dt;

                dgvPerforma.Columns["_id_dev"]!.Visible = false;

                dgvPerforma.Columns["_nama_dev"]!.HeaderText = "Nama Developer";
                dgvPerforma.Columns["_status_kontrak"]!.HeaderText = "Status Kontrak";
                dgvPerforma.Columns["_nama_proyek"]!.HeaderText = "Nama Proyek";
                dgvPerforma.Columns["_fitur_selesai"]!.HeaderText = "Fitur Selesai";
                dgvPerforma.Columns["_jumlah_bug"]!.HeaderText = "Jumlah Bug";

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading data: {ex.Message}");
            }
        }

        private void LoadComboProyek()
        {
            try
            {
                using var conn = new NpgsqlConnection(connectionString);
                conn.Open();
                using var cmd = new NpgsqlCommand("SELECT id_proyek, nama_proyek FROM proyek", conn);

                DataTable dt = new DataTable();
                dt.Load(cmd.ExecuteReader());

                cbProyek.DisplayMember = "nama_proyek";
                cbProyek.ValueMember = "id_proyek";

                cbProyek.DataSource = dt;

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading data: {ex.Message}");
            }
        }

        private void LoadComboStatus()
        {
            try
            {
                using var conn = new NpgsqlConnection(connectionString);
                conn.Open();
                using var cmd = new NpgsqlCommand("SELECT id_dev, status_kontrak FROM developer", conn);

                DataTable dt = new DataTable();
                dt.Load(cmd.ExecuteReader());

                cbStatus.DisplayMember = "status_kontrak";
                cbStatus.ValueMember = "id_dev";

                cbStatus.DataSource = dt;

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading data: {ex.Message}");
            }
        }

        private void dgvPerforma_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvPerforma.Rows[e.RowIndex];
                selectedId = Convert.ToInt32(row.Cells["_id_dev"].Value);
                tbNama.Text = row.Cells["_nama_dev"].Value!.ToString();
                cbStatus.SelectedValue = row.Cells["_status_kontrak"].Value!;
                cbProyek.SelectedValue = row.Cells["_nama_proyek"].Value!;
                tbFiturSelesai.Text = row.Cells["_fitur_selesai"].Value!.ToString();
                tbJumlahBug.Text = row.Cells["_jumlah_bug"].Value!.ToString();
            }
        }

        private void btnInsert_Click(object sender, EventArgs e)
        {
            if (cbProyek.SelectedValue == null || cbStatus.SelectedIndex == -1)
            {
                MessageBox.Show("Lengkapi pilihan"); return;
            }
            try
            {
                using var conn = new NpgsqlConnection(connectionString);
                conn.Open();
                using var cmd = new NpgsqlCommand("SELECT dev_insert(@nama_dev, @status_kontrak, @nama_proyek, @fitur_selesai, @jumlah_bug)", conn);
                cmd.Parameters.AddWithValue("nama_dev", tbNama.Text);
                cmd.Parameters.AddWithValue("status_kontrak", cbStatus.SelectedValue!);
                cmd.Parameters.AddWithValue("nama_proyek", cbProyek.SelectedValue!);
                cmd.Parameters.AddWithValue("fitur_selesai", Convert.ToInt32(tbFiturSelesai.Text));
                cmd.Parameters.AddWithValue("jumlah_bug", Convert.ToInt32(tbJumlahBug.Text));
                cmd.ExecuteNonQuery();
                MessageBox.Show("Data berhasil ditambahkan");
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error inserting data: {ex.Message}");
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedId == null)
            {
                MessageBox.Show("Pilih data yang ingin diubah");
                return;
            }
            if (cbProyek.SelectedValue == null || cbStatus.SelectedIndex == -1)
            {
                MessageBox.Show("Lengkapi pilihan"); return;
            }
            try
            {
                using var conn = new NpgsqlConnection(connectionString);
                conn.Open();
                using var cmd = new NpgsqlCommand("SELECT dev_update(@id_dev, @nama_dev, @status_kontrak, @nama_proyek, @fitur_selesai, @jumlah_bug)", conn);
                cmd.Parameters.AddWithValue("id_dev", selectedId.Value);
                cmd.Parameters.AddWithValue("nama_dev", tbNama.Text);
                cmd.Parameters.AddWithValue("status_kontrak", cbStatus.SelectedValue!);
                cmd.Parameters.AddWithValue("nama_proyek", cbProyek.SelectedValue!);
                cmd.Parameters.AddWithValue("fitur_selesai", Convert.ToInt32(tbFiturSelesai.Text));
                cmd.Parameters.AddWithValue("jumlah_bug", Convert.ToInt32(tbJumlahBug.Text));
                cmd.ExecuteNonQuery();
                MessageBox.Show("Data berhasil diubah");
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating data: {ex.Message}");
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedId == null)
            {
                MessageBox.Show("Pilih data yang ingin dihapus");
                return;
            }

            if(MessageBox.Show("Hapus " + tbNama.Text + " ?", "Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    using var conn = new NpgsqlConnection(connectionString);
                    conn.Open();
                    using var cmd = new NpgsqlCommand("SELECT dev_delete(@id_dev)", conn);
                    cmd.Parameters.AddWithValue("id_dev", selectedId.Value);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Data berhasil dihapus");
                    LoadData();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error deleting data: {ex.Message}");
                }
            }
        }
    }
}
