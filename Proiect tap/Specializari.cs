using System;
using System.Data;
using System.Data.OleDb;
using System.Windows.Forms;

namespace Proiect_tap
{
    public partial class Specializari : Form
    {
        public Specializari()
        {
            InitializeComponent();
        }

        private void Specializari_Load(object sender, EventArgs e)
        {
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }

        private void Specializari_Load_1(object sender, EventArgs e)
        {
            // String de conexiune
            string dbPath = Path.Combine(Application.StartupPath, "InscriereStudenti.accdb");
            string connString = $@"Provider=Microsoft.ACE.OLEDB.12.0;Data Source={dbPath}";

            // Conexiunea la baza de date
            using (OleDbConnection conn = new OleDbConnection(connString))
            {
                try
                {
                    conn.Open();

                    // Query pentru a prelua datele din tabelul Specializari
                    string query = "SELECT * FROM Specializari";

                    // Adapter pentru a umple DataTable
                    OleDbDataAdapter da = new OleDbDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    // Atribuie DataTable ca sursă de date pentru DataGridView
                    dataGridView1.DataSource = dt;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Eroare la conectarea bazei de date: " + ex.Message);
                }
            }
        }
    }
}
