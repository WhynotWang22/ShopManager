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

namespace shopManager
{
    public partial class Customers : Form
    {
        public Customers()
        {
            InitializeComponent();
            DisplayCustomers();
        }
        SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\quang\Documents\HardWare_Data_Shop.mdf;Integrated Security=True;Connect Timeout=30;Encrypt=False");

        private void DisplayCustomers()
        {
            try
            {
                con.Open();
                SqlDataAdapter dataBase = new SqlDataAdapter("SELECT * FROM Customers", con);
                DataTable dt = new DataTable();
                dataBase.Fill(dt);
                dataGridView1.DataSource = dt;
                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                con.Close();
            }
        }

        private void label10_Click(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void label2_Click(object sender, EventArgs e)
        {
            Products products = new Products();
            products.Show();
            this.Hide();
        }

        private void label4_Click(object sender, EventArgs e)
        {
            Sale sale = new Sale();
            sale.Show();
            this.Hide();
        }

        private void label5_Click(object sender, EventArgs e)
        {
            Login login = new Login();
            login.Show();
            this.Hide();
        }

        private void ResetFields()
        {
            customers_box.Text = "";
            phone_box.Text = "";
            Email_box.Text = "";

        }

        private void clear_btn_Click(object sender, EventArgs e)
        {
            ResetFields();
        }

        private void add_btn_Click(object sender, EventArgs e)
        {
            try
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("INSERT INTO Customers (CName, Phone, Email)" +
                    " VALUES (@CName, @Phone, @Email)", con);
                cmd.Parameters.AddWithValue("@CName", customers_box.Text);
                cmd.Parameters.AddWithValue("@Phone", phone_box.Text);
                cmd.Parameters.AddWithValue("@Email", Email_box.Text);
                cmd.ExecuteNonQuery();
                MessageBox.Show("Customer added successfully!");
                con.Close();
                DisplayCustomers();
                ResetFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {

            }
         }

        private void Update_btn_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                int id = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["CustomerID"].Value);
                try
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand("UPDATE Customers SET CName=@CName, Phone=@Phone, Email=@Email WHERE CustomerID=@CustomerID", con);
                    cmd.Parameters.AddWithValue("@CustomerID", id);
                    cmd.Parameters.AddWithValue("@CName", customers_box.Text);
                    cmd.Parameters.AddWithValue("@Phone", phone_box.Text);
                    cmd.Parameters.AddWithValue("@Email", Email_box.Text);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Customer updated successfully!");
                    con.Close();
                    DisplayCustomers();
                    ResetFields();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
                finally
                {

                }
            }
        }

        private void detele_btn_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                int id = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["CustomerID"].Value);
                try
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand("DELETE FROM Customers WHERE CustomerID=@CustomerID", con);
                    cmd.Parameters.AddWithValue("@CustomerID", id);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Customer deleted successfully!");
                    con.Close();
                    DisplayCustomers();
                    ResetFields();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
                finally
                {
                    con.Close();
                }
            }
        }

        private void dataGridView1_DoubleClick(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null && dataGridView1.CurrentRow.Index >= 0)
            {
                customers_box.Text = dataGridView1.CurrentRow.Cells["CName"].Value.ToString();
                phone_box.Text = dataGridView1.CurrentRow.Cells["Phone"].Value.ToString();
                Email_box.Text = dataGridView1.CurrentRow.Cells["Email"].Value.ToString();
            }
        }
    }
}
