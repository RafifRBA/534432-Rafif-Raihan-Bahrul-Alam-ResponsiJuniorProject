namespace _534432_ResponsiJunpro
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            lblJudul = new Label();
            lblSubJudul = new Label();
            gbDeveloper = new GroupBox();
            cbStatus = new ComboBox();
            cbProyek = new ComboBox();
            tbNama = new TextBox();
            lblStatus = new Label();
            lblProyek = new Label();
            lblNama = new Label();
            pictureBox1 = new PictureBox();
            gbKinerja = new GroupBox();
            lblTambahan2 = new Label();
            lblTambahan = new Label();
            tbJumlahBug = new TextBox();
            tbFiturSelesai = new TextBox();
            lblJumlahBug = new Label();
            lblFiturSelesai = new Label();
            btnInsert = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            dgvPerforma = new DataGridView();
            gbDeveloper.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            gbKinerja.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPerforma).BeginInit();
            SuspendLayout();
            // 
            // lblJudul
            // 
            lblJudul.AutoSize = true;
            lblJudul.Location = new Point(266, 9);
            lblJudul.Name = "lblJudul";
            lblJudul.Size = new Size(75, 15);
            lblJudul.TabIndex = 0;
            lblJudul.Text = "Tracker Apps";
            // 
            // lblSubJudul
            // 
            lblSubJudul.AutoSize = true;
            lblSubJudul.Location = new Point(201, 34);
            lblSubJudul.Name = "lblSubJudul";
            lblSubJudul.Size = new Size(204, 15);
            lblSubJudul.TabIndex = 1;
            lblSubJudul.Text = "Developer Team Performance Tracker";
            // 
            // gbDeveloper
            // 
            gbDeveloper.Controls.Add(cbStatus);
            gbDeveloper.Controls.Add(cbProyek);
            gbDeveloper.Controls.Add(tbNama);
            gbDeveloper.Controls.Add(lblStatus);
            gbDeveloper.Controls.Add(lblProyek);
            gbDeveloper.Controls.Add(lblNama);
            gbDeveloper.Location = new Point(21, 67);
            gbDeveloper.Name = "gbDeveloper";
            gbDeveloper.Size = new Size(611, 119);
            gbDeveloper.TabIndex = 2;
            gbDeveloper.TabStop = false;
            gbDeveloper.Text = "Data Developer";
            // 
            // cbStatus
            // 
            cbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cbStatus.FormattingEnabled = true;
            cbStatus.Location = new Point(131, 85);
            cbStatus.Name = "cbStatus";
            cbStatus.Size = new Size(461, 23);
            cbStatus.TabIndex = 8;
            // 
            // cbProyek
            // 
            cbProyek.DropDownStyle = ComboBoxStyle.DropDownList;
            cbProyek.FormattingEnabled = true;
            cbProyek.Location = new Point(131, 54);
            cbProyek.Name = "cbProyek";
            cbProyek.Size = new Size(461, 23);
            cbProyek.TabIndex = 7;
            // 
            // tbNama
            // 
            tbNama.Location = new Point(131, 26);
            tbNama.Name = "tbNama";
            tbNama.Size = new Size(461, 23);
            tbNama.TabIndex = 6;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(15, 85);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(86, 15);
            lblStatus.TabIndex = 5;
            lblStatus.Text = "Status Kontrak:";
            // 
            // lblProyek
            // 
            lblProyek.AutoSize = true;
            lblProyek.Location = new Point(15, 57);
            lblProyek.Name = "lblProyek";
            lblProyek.Size = new Size(72, 15);
            lblProyek.TabIndex = 4;
            lblProyek.Text = "Pilih Proyek:";
            // 
            // lblNama
            // 
            lblNama.AutoSize = true;
            lblNama.Location = new Point(15, 29);
            lblNama.Name = "lblNama";
            lblNama.Size = new Size(98, 15);
            lblNama.TabIndex = 3;
            lblNama.Text = "Nama Developer:";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(72, 9);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(113, 52);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 3;
            pictureBox1.TabStop = false;
            // 
            // gbKinerja
            // 
            gbKinerja.Controls.Add(lblTambahan2);
            gbKinerja.Controls.Add(lblTambahan);
            gbKinerja.Controls.Add(tbJumlahBug);
            gbKinerja.Controls.Add(tbFiturSelesai);
            gbKinerja.Controls.Add(lblJumlahBug);
            gbKinerja.Controls.Add(lblFiturSelesai);
            gbKinerja.Location = new Point(21, 201);
            gbKinerja.Name = "gbKinerja";
            gbKinerja.Size = new Size(611, 119);
            gbKinerja.TabIndex = 9;
            gbKinerja.TabStop = false;
            gbKinerja.Text = "Data Kinerja";
            // 
            // lblTambahan2
            // 
            lblTambahan2.AutoSize = true;
            lblTambahan2.Location = new Point(274, 65);
            lblTambahan2.Name = "lblTambahan2";
            lblTambahan2.Size = new Size(153, 15);
            lblTambahan2.TabIndex = 9;
            lblTambahan2.Text = "(Jumlah bug yg ditemukan)";
            // 
            // lblTambahan
            // 
            lblTambahan.AutoSize = true;
            lblTambahan.Location = new Point(274, 26);
            lblTambahan.Name = "lblTambahan";
            lblTambahan.Size = new Size(151, 15);
            lblTambahan.TabIndex = 8;
            lblTambahan.Text = "(Jumlah fitur yg dikerjakan)";
            // 
            // tbJumlahBug
            // 
            tbJumlahBug.Location = new Point(131, 57);
            tbJumlahBug.Name = "tbJumlahBug";
            tbJumlahBug.Size = new Size(121, 23);
            tbJumlahBug.TabIndex = 7;
            // 
            // tbFiturSelesai
            // 
            tbFiturSelesai.Location = new Point(131, 26);
            tbFiturSelesai.Name = "tbFiturSelesai";
            tbFiturSelesai.Size = new Size(121, 23);
            tbFiturSelesai.TabIndex = 6;
            // 
            // lblJumlahBug
            // 
            lblJumlahBug.AutoSize = true;
            lblJumlahBug.Location = new Point(15, 57);
            lblJumlahBug.Name = "lblJumlahBug";
            lblJumlahBug.Size = new Size(72, 15);
            lblJumlahBug.TabIndex = 4;
            lblJumlahBug.Text = "Jumlah Bug:";
            // 
            // lblFiturSelesai
            // 
            lblFiturSelesai.AutoSize = true;
            lblFiturSelesai.Location = new Point(15, 29);
            lblFiturSelesai.Name = "lblFiturSelesai";
            lblFiturSelesai.Size = new Size(72, 15);
            lblFiturSelesai.TabIndex = 3;
            lblFiturSelesai.Text = "Fitur Selesai:";
            // 
            // btnInsert
            // 
            btnInsert.Location = new Point(30, 331);
            btnInsert.Name = "btnInsert";
            btnInsert.Size = new Size(104, 49);
            btnInsert.TabIndex = 10;
            btnInsert.Text = "Insert";
            btnInsert.UseVisualStyleBackColor = true;
            btnInsert.Click += btnInsert_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(266, 331);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(124, 49);
            btnUpdate.TabIndex = 11;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(519, 331);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(113, 49);
            btnDelete.TabIndex = 12;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // dgvPerforma
            // 
            dgvPerforma.AllowUserToAddRows = false;
            dgvPerforma.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPerforma.Location = new Point(12, 395);
            dgvPerforma.Name = "dgvPerforma";
            dgvPerforma.Size = new Size(620, 151);
            dgvPerforma.TabIndex = 13;
            dgvPerforma.CellContentClick += dgvPerforma_CellContentClick;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(673, 575);
            Controls.Add(dgvPerforma);
            Controls.Add(btnDelete);
            Controls.Add(btnUpdate);
            Controls.Add(btnInsert);
            Controls.Add(gbKinerja);
            Controls.Add(pictureBox1);
            Controls.Add(gbDeveloper);
            Controls.Add(lblSubJudul);
            Controls.Add(lblJudul);
            Name = "Form1";
            Text = "Tracker Apps";
            Load += Form1_Load;
            gbDeveloper.ResumeLayout(false);
            gbDeveloper.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            gbKinerja.ResumeLayout(false);
            gbKinerja.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPerforma).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblJudul;
        private Label lblSubJudul;
        private GroupBox gbDeveloper;
        private Label lblStatus;
        private Label lblProyek;
        private Label lblNama;
        private TextBox tbNama;
        private ComboBox cbStatus;
        private ComboBox cbProyek;
        private PictureBox pictureBox1;
        private GroupBox gbKinerja;
        private TextBox tbFiturSelesai;
        private Label lblJumlahBug;
        private Label lblFiturSelesai;
        private TextBox tbJumlahBug;
        private Button btnInsert;
        private Button btnUpdate;
        private Button btnDelete;
        private DataGridView dgvPerforma;
        private Label lblTambahan2;
        private Label lblTambahan;
    }
}
