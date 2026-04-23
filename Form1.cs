using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Windows.Forms;

namespace MySqlTest
{
    public partial class Form1 : Form
    {
        string connStr = "server=172.16.2.26;user id=Bozkurtilker;database=Bozkurtilker;password=ae21215926;";

        public Form1()
        {
            InitializeComponent();
            RefreshGrid(); // Form açıldığında verileri getir
        }

        // Verileri ekrandaki tabloya (DataGridView) çeken metod
        private void RefreshGrid()
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connStr))
                {
                    string query = "SELECT * FROM price";
                    MySqlDataAdapter adapter = new MySqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    // UI Thread üzerinde güncellendiğinden emin olmak için:
                    dataGridView1.DataSource = null;
                    dataGridView1.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Refresh Error: " + ex.Message);
            }
        }

        private void button1_Click(object sender, EventArgs e) // Insert
        {
            ExecuteQuery("INSERT INTO price (id, name, stock, price) VALUES (@id, @name, @stock, @price)", "Inserted");
        }

        private void button2_Click(object sender, EventArgs e) // Submit (Update)
        {
            ExecuteQuery("UPDATE price SET name=@name, stock=@stock, price=@price WHERE id=@id", "Updated");
        }

        private void button3_Click(object sender, EventArgs e) // Delete
        {
            ExecuteQuery("DELETE FROM price WHERE id=@id", "Deleted");
        }

        private void ExecuteQuery(string sqlQuery, string action)
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connStr))
                {
                    conn.Open();
                    MySqlCommand cmd = new MySqlCommand(sqlQuery, conn);

                    // Boş kutu hatasını önlemek için güvenlik kontrolü
                    cmd.Parameters.AddWithValue("@id", string.IsNullOrWhiteSpace(textBox1.Text) ? "0" : textBox1.Text);
                    cmd.Parameters.AddWithValue("@name", textBox2.Text);
                    cmd.Parameters.AddWithValue("@stock", string.IsNullOrWhiteSpace(textBox3.Text) ? "0" : textBox3.Text);
                    cmd.Parameters.AddWithValue("@price", string.IsNullOrWhiteSpace(textBox4.Text) ? "0" : textBox4.Text);

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Data " + action);

                    // KRİTİK NOKTA: İşlem bittikten sonra tabloyu yenile
                    RefreshGrid();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Action Failed: " + ex.Message);
            }
        }
    }
}