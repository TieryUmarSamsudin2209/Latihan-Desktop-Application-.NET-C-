using System.Text;
using Microsoft.Data.SqlClient;
using System.Security.Cryptography;

namespace latihan_desktop_application
{
    public partial class Form1 : Form
    {
        string connectionQuery = @"Data Source=(localdb)\MSSQLLocalDB;Integrated Security=True";
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            seederData();
        }

        private string HashPassword(string password)
        {
            using (SHA256 sha256Hash = SHA256.Create())
            {
                byte[] bytes = sha256Hash.ComputeHash(Encoding.UTF8.GetBytes(password));
                StringBuilder builder = new StringBuilder();
                for (int i=0; i < bytes.Length; i++)
                {
                    builder.Append(bytes[i].ToString("x2"));
                }
                return builder.ToString();
            }
        }

        private void seederData()
        {
            using (SqlConnection conn = new SqlConnection(connectionQuery))
            {
                conn.Open();
                SqlCommand cmdCheck = new SqlCommand("SELECT COUNT(*) FROM MsEmployee", conn);
                int count = (int)cmdCheck.ExecuteScalar();

                if(count == 0)
                {
                    string passAdmin = HashPassword("Admin12345");
                    string passCashier = HashPassword("Cashier12345");

                    string query = @"INSERT INTO MsEmployee (Id, Name, Email, Password, Handphone, Position) VALUES
                                    ('EMP001', 'Admin Restaurant Sunda', 'admin@resto.com', @p1, '085742359877', 'Admin'),
                                    ('EMP002', 'Cristian Mark Jork', 'cristian@resto.com', @p2, '087724532237', 'Cashier')";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@p1", passAdmin);
                        cmd.Parameters.AddWithValue("@p2", passCashier);
                        cmd.ExecuteNonQuery();
                    }
                    MessageBox.Show("Database Berhasil Diisi Data Awal");
                }
            }
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void password_alert_Click(object sender, EventArgs e)
        {

        }

        private void username_input_TextChanged(object sender, EventArgs e)
        {

        }

        private void password_input_TextChanged(object sender, EventArgs e)
        {

        }

        private void submit_button_Click(object sender, EventArgs e)
        {
            if(string.IsNullOrWhiteSpace(username_input.Text) || string.IsNullOrWhiteSpace(password_input.Text))
            {
                username_alert.Text = "Harap isi Email!";
                password_alert.Text = "Harap isi Password";
                return;
            }
            else
            {
                username_alert.Text = "";
                password_alert.Text = "";
            }

            

            using (SqlConnection conn = new SqlConnection(connectionQuery))
            {
                conn.Open();
                string query = "SELECT * FROM MsEmployee WHERE Email = @email";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@email", username_input.Text);
                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        string hashDariDb = reader["Password"].ToString().Trim();
                        string hashInputUser = HashPassword(password_input.Text);

                        if(hashInputUser == hashDariDb)
                        {
                            string role = reader["Position"].ToString();
                            MessageBox.Show("Login berhasil sebagai " + role);

                            if(role == "Admin")
                            {
                                FormAdmin admin = new FormAdmin();
                                admin.Show();
                            }
                            else
                            {

                            }
                        }
                        else
                        {
                            password_alert.Text = "Password salah!";
                        }
                    }
                    else
                    {
                        username_alert.Text = "Email tidak terdaftar!";
                    }
                }
            }
        }

        private void label3_Click_1(object sender, EventArgs e)
        {

        }

        private void username_alert_Click(object sender, EventArgs e)
        {

        }
    }
}
