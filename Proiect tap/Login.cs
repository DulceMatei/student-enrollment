using System;
using System.Data;
using System.Data.OleDb;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Proiect_tap
{
    public partial class Login : Form
    {
        private OleDbConnection conn = new OleDbConnection();

        public Login()
        {
            InitializeComponent();

            string dbPath = Path.Combine(Application.StartupPath, "InscriereStudenti.accdb");
            string connString = $@"Provider=Microsoft.ACE.OLEDB.12.0;Data Source={dbPath};Persist Security Info=True";
            conn.ConnectionString = connString;

            textBox2.PasswordChar = '*';
        }

        private void Login_Load(object sender, EventArgs e)
        {
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                conn.Open();

                string query = "SELECT COUNT(*) FROM Utilizatori WHERE Nume = ? AND Parola = ?";
                using (OleDbCommand cmd = new OleDbCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("?", textBox1.Text);
                    cmd.Parameters.AddWithValue("?", textBox2.Text);

                    int count = (int)cmd.ExecuteScalar();

                    if (count == 1)
                    {
                        MessageBox.Show("Te-ai autentificat cu succes", "Succes", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        this.Hide(); 

                        
                        menu da = new menu();
                        da.ShowDialog();
                        this.Close(); 
                    }
                    else
                    {
                        MessageBox.Show("Nume sau parola incorecta", "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("A aparut o eroare: " + ex.Message, "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (conn.State == ConnectionState.Open)
                {
                    conn.Close();
                }
            }
        }
    }
}
