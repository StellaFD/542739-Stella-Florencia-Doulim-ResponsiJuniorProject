using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Npgsql;


namespace ResponsiJunpro
{
    public partial class Form1 : Form
    {
        private readonly string connectionString = "Host=localhost;Port=5432;Username=postgres;Password=Stella;Database=Responsi";
        private NpgsqlConnection conn;
        private int idDipilih;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e) => Jalankan(() =>
        {
            conn = new NpgsqlConnection(connstring);
            cmbKontrak.Items.AddRange(new object[] { "Fulltime", "Freelance" });
            MuatTampilan();
        });

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            conn?.Dispose();
            base.OnFormClosing(e);
        }

        private DataTable Baca(string sql)
        {
            conn.Open();
            try
            {
                using (var cmd = new NpgsqlCommand(sql, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    var dt = new DataTable();
                    dt.Load(reader);
                    return dt;
                }
            }
            finally
            {
                conn.Close();
            }
        }

        private void EksekusiTulis
        private void btnTambah_Click(object sender, EventArgs e)
        {

        }

        private void btnEdit_Click(object sender, EventArgs e)
        {

        }

        private void btnHapus_Click(object sender, EventArgs e)
        {

        }

        private void btnMuat_Click(object sender, EventArgs e)
        {

        }
    }
}
