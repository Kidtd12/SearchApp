using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SearchApp
{
    public partial class SearchApp : Form
    {
        public SearchApp()
        {
            InitializeComponent();
            connection = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;Initial Catalog=MyDatabase;Integrated Security=True;Connect Timeout=30");
            ShowCities();
        }

        private SqlConnection connection;

        private void label1_Click(object sender, EventArgs e)
        {
        }

        // Designer wires the form Load to SearchTb_TextChanged and the TextBox.TextChanged to textBox1_TextChanged.
        // Keep both handlers to match the Designer wiring and avoid changing Designer.
        private void SearchTb_TextChanged(object sender, EventArgs e)
        {
            // If invoked as the Form Load (sender == this) just load all cities,
            // otherwise forward to the text-changed handler.
            if (sender == this)
                ShowCities();
            else
                textBox1_TextChanged(sender, e);
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            string SearchTerm = SearchTb.Text;
            string query = "select * from EthiopiaCities where State LIKE @SearchTerm";

            using (SqlCommand cmd = new SqlCommand(query, connection))
            {
                cmd.Parameters.AddWithValue("@SearchTerm", "%" + SearchTerm + "%");
                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                dataGridView2.DataSource = dt;
            }
        }

        // Fixed: parameterless ShowCities (previously had signature ShowCities(DataTable dt) and shadowed dt)
        private void ShowCities()
        {
            string query = "select * from EthiopiaCities";

            using (SqlCommand cmd = new SqlCommand(query, connection))
            {
                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                dataGridView2.DataSource = dt;
            }
        }
    }
}

