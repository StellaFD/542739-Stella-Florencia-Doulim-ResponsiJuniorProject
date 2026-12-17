namespace ResponsiJunpro
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.numBug = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.txtNama = new System.Windows.Forms.TextBox();
            this.cmbProyek = new System.Windows.Forms.ComboBox();
            this.cmbKontrak = new System.Windows.Forms.ComboBox();
            this.numFitur = new System.Windows.Forms.NumericUpDown();
            this.numericUpDown2 = new System.Windows.Forms.NumericUpDown();
            this.btnTambah = new System.Windows.Forms.Button();
            this.btnEdit = new System.Windows.Forms.Button();
            this.btnHapus = new System.Windows.Forms.Button();
            this.btnMuat = new System.Windows.Forms.Button();
            this.dgvDeveloper = new System.Windows.Forms.DataGridView();
            this.dgvProyek = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.numFitur)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDeveloper)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProyek)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(56, 30);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(87, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Nama Developer";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(56, 86);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(62, 13);
            this.label2.TabIndex = 1;
            this.label2.Text = "Pilih Proyek";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(56, 131);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(77, 13);
            this.label3.TabIndex = 2;
            this.label3.Text = "Status Kontrak";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(56, 179);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(64, 13);
            this.label4.TabIndex = 3;
            this.label4.Text = "Fitur Selesai";
            // 
            // numBug
            // 
            this.numBug.AutoSize = true;
            this.numBug.Location = new System.Drawing.Point(56, 233);
            this.numBug.Name = "numBug";
            this.numBug.Size = new System.Drawing.Size(62, 13);
            this.numBug.TabIndex = 4;
            this.numBug.Text = "Jumlah Bug";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(358, 30);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(88, 13);
            this.label6.TabIndex = 5;
            this.label6.Text = "Daftar Developer";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(358, 233);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(72, 13);
            this.label7.TabIndex = 6;
            this.label7.Text = "Daftar Proyek";
            // 
            // txtNama
            // 
            this.txtNama.Location = new System.Drawing.Point(59, 46);
            this.txtNama.MaxLength = 100;
            this.txtNama.Name = "txtNama";
            this.txtNama.Size = new System.Drawing.Size(260, 20);
            this.txtNama.TabIndex = 7;
            // 
            // cmbProyek
            // 
            this.cmbProyek.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbProyek.FormattingEnabled = true;
            this.cmbProyek.Location = new System.Drawing.Point(59, 103);
            this.cmbProyek.Name = "cmbProyek";
            this.cmbProyek.Size = new System.Drawing.Size(261, 21);
            this.cmbProyek.TabIndex = 8;
            // 
            // cmbKontrak
            // 
            this.cmbKontrak.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbKontrak.FormattingEnabled = true;
            this.cmbKontrak.Location = new System.Drawing.Point(59, 148);
            this.cmbKontrak.Name = "cmbKontrak";
            this.cmbKontrak.Size = new System.Drawing.Size(261, 21);
            this.cmbKontrak.TabIndex = 9;
            // 
            // numFitur
            // 
            this.numFitur.Location = new System.Drawing.Point(59, 196);
            this.numFitur.Maximum = new decimal(new int[] {
            100000,
            0,
            0,
            0});
            this.numFitur.Name = "numFitur";
            this.numFitur.Size = new System.Drawing.Size(260, 20);
            this.numFitur.TabIndex = 10;
            // 
            // numericUpDown2
            // 
            this.numericUpDown2.Location = new System.Drawing.Point(59, 250);
            this.numericUpDown2.Maximum = new decimal(new int[] {
            100000,
            0,
            0,
            0});
            this.numericUpDown2.Name = "numericUpDown2";
            this.numericUpDown2.Size = new System.Drawing.Size(260, 20);
            this.numericUpDown2.TabIndex = 11;
            // 
            // btnTambah
            // 
            this.btnTambah.Location = new System.Drawing.Point(59, 293);
            this.btnTambah.Name = "btnTambah";
            this.btnTambah.Size = new System.Drawing.Size(110, 23);
            this.btnTambah.TabIndex = 12;
            this.btnTambah.Text = "Tambah";
            this.btnTambah.UseVisualStyleBackColor = true;
            this.btnTambah.Click += new System.EventHandler(this.btnTambah_Click);
            // 
            // btnEdit
            // 
            this.btnEdit.Location = new System.Drawing.Point(209, 293);
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Size = new System.Drawing.Size(110, 23);
            this.btnEdit.TabIndex = 13;
            this.btnEdit.Text = "Edit";
            this.btnEdit.UseVisualStyleBackColor = true;
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);
            // 
            // btnHapus
            // 
            this.btnHapus.Location = new System.Drawing.Point(59, 336);
            this.btnHapus.Name = "btnHapus";
            this.btnHapus.Size = new System.Drawing.Size(110, 23);
            this.btnHapus.TabIndex = 14;
            this.btnHapus.Text = "Hapus";
            this.btnHapus.UseVisualStyleBackColor = true;
            this.btnHapus.Click += new System.EventHandler(this.btnHapus_Click);
            // 
            // btnMuat
            // 
            this.btnMuat.Location = new System.Drawing.Point(209, 336);
            this.btnMuat.Name = "btnMuat";
            this.btnMuat.Size = new System.Drawing.Size(110, 23);
            this.btnMuat.TabIndex = 15;
            this.btnMuat.Text = "Muat Ulang";
            this.btnMuat.UseVisualStyleBackColor = true;
            this.btnMuat.Click += new System.EventHandler(this.btnMuat_Click);
            // 
            // dgvDeveloper
            // 
            this.dgvDeveloper.AllowUserToAddRows = false;
            this.dgvDeveloper.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDeveloper.Location = new System.Drawing.Point(361, 46);
            this.dgvDeveloper.MultiSelect = false;
            this.dgvDeveloper.Name = "dgvDeveloper";
            this.dgvDeveloper.ReadOnly = true;
            this.dgvDeveloper.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvDeveloper.Size = new System.Drawing.Size(240, 150);
            this.dgvDeveloper.TabIndex = 16;
            // 
            // dgvProyek
            // 
            this.dgvProyek.AllowUserToAddRows = false;
            this.dgvProyek.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvProyek.Location = new System.Drawing.Point(361, 250);
            this.dgvProyek.MultiSelect = false;
            this.dgvProyek.Name = "dgvProyek";
            this.dgvProyek.ReadOnly = true;
            this.dgvProyek.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvProyek.Size = new System.Drawing.Size(240, 119);
            this.dgvProyek.TabIndex = 17;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.dgvProyek);
            this.Controls.Add(this.dgvDeveloper);
            this.Controls.Add(this.btnMuat);
            this.Controls.Add(this.btnHapus);
            this.Controls.Add(this.btnEdit);
            this.Controls.Add(this.btnTambah);
            this.Controls.Add(this.numericUpDown2);
            this.Controls.Add(this.numFitur);
            this.Controls.Add(this.cmbKontrak);
            this.Controls.Add(this.cmbProyek);
            this.Controls.Add(this.txtNama);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.numBug);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "Developer Team Performance Tracker";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.numFitur)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDeveloper)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProyek)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label numBug;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox txtNama;
        private System.Windows.Forms.ComboBox cmbProyek;
        private System.Windows.Forms.ComboBox cmbKontrak;
        private System.Windows.Forms.NumericUpDown numFitur;
        private System.Windows.Forms.NumericUpDown numericUpDown2;
        private System.Windows.Forms.Button btnTambah;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Button btnHapus;
        private System.Windows.Forms.Button btnMuat;
        private System.Windows.Forms.DataGridView dgvDeveloper;
        private System.Windows.Forms.DataGridView dgvProyek;
    }
}

