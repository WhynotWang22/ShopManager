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
    public partial class Products : Form
    {
        public Products()
        {
            InitializeComponent();
            DisplayProducts();
        }
        SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\quang\Documents\HardWare_Data_Shop.mdf;Integrated Security=True;Connect Timeout=30;Encrypt=False");

        private void DisplayProducts()
        {
            try
            {
                con.Open();
                SqlDataAdapter dataBase = new SqlDataAdapter("SELECT * FROM Product", con);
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
        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void customers_navigate_Click(object sender, EventArgs e)
        {
            Customers customers = new Customers();
            customers.Show();
            this.Hide();
        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnClose_Product_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {

        }

        private void sales_navigate_Click(object sender, EventArgs e)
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
            Product_box.Text = "";
            Cate_box.Text = "";
            quatity_box.Text = "";
            price_box_products.Text ="";

        }

        private void clear_btn_products_Click(object sender, EventArgs e)
        {
            ResetFields();

        }

        private void add_btn_product_Click(object sender, EventArgs e)
        {
            try
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("INSERT INTO Product (ProductName, Category, Quantity, Price)" +
                    " VALUES (@ProductName, @Category, @Quantity, @Price)", con);
                cmd.Parameters.AddWithValue("@ProductName", Product_box.Text);
                cmd.Parameters.AddWithValue("@Category", Cate_box.Text);
                cmd.Parameters.AddWithValue("@Quantity", decimal.Parse(quatity_box.Text));
                cmd.Parameters.AddWithValue("@Price", decimal.Parse(price_box_products.Text));
                cmd.ExecuteNonQuery();
                MessageBox.Show("Product added successfully!");
                con.Close();
                DisplayProducts();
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
                int id = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["ProductID"].Value);
                try
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand("UPDATE Product SET ProductName=@ProductName," +
                        " Category=@Category, Quantity=@Quantity, Price=@Price WHERE ProductID=@ProductID", con);
                    cmd.Parameters.AddWithValue("@ProductID", id);
                    cmd.Parameters.AddWithValue("@ProductName", Product_box.Text);
                    cmd.Parameters.AddWithValue("@Category", Cate_box.Text);
                    cmd.Parameters.AddWithValue("@Quantity", decimal.Parse(quatity_box.Text));
                    cmd.Parameters.AddWithValue("@Price", decimal.Parse(price_box_products.Text));
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Product updated successfully!");
                    con.Close();
                    DisplayProducts();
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
                int id = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["ProductID"].Value);
                try
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand("DELETE FROM Product WHERE ProductID=@ProductID", con);
                    cmd.Parameters.AddWithValue("@ProductID", id);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Product deleted successfully!");
                    con.Close();
                    DisplayProducts();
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
            if(dataGridView1.CurrentRow != null && dataGridView1.CurrentRow.Index >= 0)
            {
                Product_box.Text = dataGridView1.CurrentRow.Cells["ProductName"].Value.ToString();
                Cate_box.Text = dataGridView1.CurrentRow.Cells["Category"].Value.ToString();
                quatity_box.Text = dataGridView1.CurrentRow.Cells["Quantity"].Value.ToString();
                price_box_products.Text = dataGridView1.CurrentRow.Cells["Price"].Value.ToString();
            }
        }
    }
}
