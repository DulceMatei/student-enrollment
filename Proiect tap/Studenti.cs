using System;
using System.Data;
using System.Data.OleDb;
using System.Windows.Forms;

namespace Proiect_tap
{
    public partial class Studenti : Form
    {
        public Studenti()
        {
            InitializeComponent();
        }

        private void Studenti_Load_1(object sender, EventArgs e)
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

                    // Query pentru a prelua datele din tabelul Studenti
                    string query = "SELECT * FROM Studenti";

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

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                // Obtine randul selectat
                DataGridViewRow selectedRow = dataGridView1.Rows[e.RowIndex];

                string imagePath = selectedRow.Cells["SpImagine"].Value?.ToString();

                try
                {
                    if (!string.IsNullOrEmpty(imagePath) && System.IO.File.Exists(imagePath))
                    {
                        pictureBox1.Image = Image.FromFile(imagePath);
                        pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
                    }
                    else
                    {
                        pictureBox1.Image = null;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Eroare la incarcarea imaginii: " + ex.Message);
                }
            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string dbPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "InscriereStudenti.accdb");
            string connString = $@"Provider=Microsoft.ACE.OLEDB.12.0;Data Source={dbPath}";


            // Preluarea valorilor din TextBox-uri
            string numeStudent = textBox1.Text; // TextBox pentru NumeStudent
            string cnp = textBox4.Text; // TextBox pentru CNP
            string nrTelefon = textBox3.Text; // TextBox pentru NrTelefon
            string spImagine = textBox2.Text; // TextBox pentru SpImagine

            using (OleDbConnection conn = new OleDbConnection(connString))
            {
                try
                {
                    conn.Open();

                    // Query pentru a adăuga un nou rând
                    string query = "INSERT INTO Studenti (NumeStudent, CNP, NrTelefon, SpImagine) VALUES (@nume, @cnp, @telefon, @imagine)";

                    using (OleDbCommand cmd = new OleDbCommand(query, conn))
                    {
                        // Adăugarea parametrilor la comanda SQL
                        cmd.Parameters.AddWithValue("@nume", numeStudent);
                        cmd.Parameters.AddWithValue("@cnp", cnp);
                        cmd.Parameters.AddWithValue("@telefon", nrTelefon);
                        cmd.Parameters.AddWithValue("@imagine", spImagine);

                        cmd.ExecuteNonQuery();

                        MessageBox.Show("Studentul a fost adaugat!");

                        Studenti_Load_1(sender, e);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Eroare la adaugarea studentului: " + ex.Message);
                }
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
        }

        private void openFileDialog1_FileOk(object sender, System.ComponentModel.CancelEventArgs e)
        {
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();

            openFileDialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.gif;*.bmp";

            openFileDialog.Title = "Selectează o imagine";  // Titlul ferestrei

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                // Atribuie calea fisierului ales în TextBox-ul pentru imagine
                textBox2.Text = openFileDialog.FileName;
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                // Obține ID-ul studentului din randul selectat 
                int idStudent = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["IdStudent"].Value);

                // String de conexiune
                string dbPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "InscriereStudenti.accdb");
                string connString = $@"Provider=Microsoft.ACE.OLEDB.12.0;Data Source={dbPath}";

                using (OleDbConnection conn = new OleDbConnection(connString))
                {
                    try
                    {
                        conn.Open();

                        // Query pentru a sterge studentul din baza de date
                        string query = "DELETE FROM Studenti WHERE IdStudent = @idStudent";

                        using (OleDbCommand cmd = new OleDbCommand(query, conn))
                        {
                            // Adaugam parametrul pentru ID-ul studentului
                            cmd.Parameters.AddWithValue("@idStudent", idStudent);

                            cmd.ExecuteNonQuery();

                            MessageBox.Show("Studentul a fost sters!");

                            Studenti_Load_1(sender, e);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Eroare la stergerea studentului: " + ex.Message);
                    }
                }
            }
            else
            {
                MessageBox.Show("Selecteaza un rand pentru a sterge.");
            }
        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
