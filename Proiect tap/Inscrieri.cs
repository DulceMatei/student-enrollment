using System;
using System.Data;
using System.Data.OleDb;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Proiect_tap
{
    public partial class Inscrieri : Form
    {
        public Inscrieri()
        {
            InitializeComponent();
        }

        private void Inscrieri_Load(object sender, EventArgs e)
        {
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }

        private void Inscrieri_Load_1(object sender, EventArgs e)
        {
            LoadSpecializari();
            // String de conexiune
            string dbPath = Path.Combine(Application.StartupPath, "InscriereStudenti.accdb");
            string connString = $@"Provider=Microsoft.ACE.OLEDB.12.0;Data Source={dbPath}";

            // Conexiunea la baza de date
            using (OleDbConnection conn = new OleDbConnection(connString))
            {
                try
                {
                    conn.Open();

                    string query = @"
                        SELECT 
                            Inscrieri.IdInscriere, 
                            Inscrieri.DataInscrierii, 
                            Inscrieri.TaxaAnuala, 
                            Specializari.DenumireSpecializare, 
                            Specializari.NrAniStudiu
                        FROM 
                            Inscrieri 
                        INNER JOIN 
                            Specializari 
                        ON 
                            Inscrieri.IdSpecializare = Specializari.IdSpecializare";

                    // Adapter pentru a umple DataTable
                    OleDbDataAdapter da = new OleDbDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    // Atribuie DataTable ca sursa de date pentru DataGridView
                    dataGridView1.DataSource = dt;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Eroare la conectarea bazei de date: " + ex.Message);
                }
            }
        }
        private void LoadSpecializari()
        {
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                // Obtine ID-ul inscrierii din randul selectat
                int idInscriere = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["IdInscriere"].Value);

                // String de conexiune
                string dbPath = Path.Combine(Application.StartupPath, "InscriereStudenti.accdb");
                string connString = $@"Provider=Microsoft.ACE.OLEDB.12.0;Data Source={dbPath}";

                using (OleDbConnection conn = new OleDbConnection(connString))
                {
                    try
                    {
                        conn.Open();

                        // sterge mai întai înregistrarile din tabelele dependente
                        string deleteContinutQuery = "DELETE FROM InscrieriContinut WHERE IdInscriere = @idInscriere";
                        using (OleDbCommand cmdContinut = new OleDbCommand(deleteContinutQuery, conn))
                        {
                            cmdContinut.Parameters.AddWithValue("@idInscriere", idInscriere);
                            cmdContinut.ExecuteNonQuery();
                        }

                        // Apoi sterge inregistrarea din tabelul Inscrieri
                        string deleteInscriereQuery = "DELETE FROM Inscrieri WHERE IdInscriere = @idInscriere";
                        using (OleDbCommand cmdInscriere = new OleDbCommand(deleteInscriereQuery, conn))
                        {
                            cmdInscriere.Parameters.AddWithValue("@idInscriere", idInscriere);
                            cmdInscriere.ExecuteNonQuery();
                        }

                        MessageBox.Show("inscrierea a fost stearsa!");


                        Inscrieri_Load(sender, e);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Eroare la stergerea inscrierii: " + ex.Message);
                    }
                }
            }
            else
            {
                MessageBox.Show("Selecteaza un rand pentru a sterge.");
            }
        }



        private void comboBoxSpecializare_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click_1(object sender, EventArgs e)
        {
        }

        private void button2_Click_2(object sender, EventArgs e)
        {
            this.Close();

            // Redeschide formul
            Inscrieri newForm = new Inscrieri();
            newForm.Show();
        }
    }
}

            
  