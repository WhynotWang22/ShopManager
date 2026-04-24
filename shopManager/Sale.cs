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
    public partial class Sale : Form
    {
        public Sale()
        {
            InitializeComponent();
            this.WindowState = FormWindowState.Maximized;
            DisplaySale();

        }
        SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\quang\Documents\HardWare_Data_Shop.mdf;Integrated Security=True;Connect Timeout=30;Encrypt=False");

        private void DisplaySale()
        {
            try
            {
                if (con.State == ConnectionState.Closed)
                    con.Open();
                SqlDataAdapter dataBase = new SqlDataAdapter("SELECT * FROM Sales", con);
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
        private void ResetFields()
        {
            CusID_SL.Text = "";
            Cusname_SL.Text = "";
            Proald_SL.Text = "";
            ProName_SL.Text = "";
            QUAN_SL.Text = "";
            Price_SL.Text = "";
            dateTimePicker1.Text = "";

        }
        private void LoadCustomerID()
        {
            
            try
            {
                if (con.State == ConnectionState.Closed)
                    con.Open(); SqlDataAdapter da = new SqlDataAdapter("SELECT CustomerID FROM Customers", con);
                DataTable dt = new DataTable();
                da.Fill(dt);

                CusID_SL.DataSource = dt;
                CusID_SL.DisplayMember = "CustomerID";
                CusID_SL.ValueMember = "CustomerID";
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
        private void LoadProductID()
        {
            try
            {
                if (con.State == ConnectionState.Closed)
                    con.Open(); SqlDataAdapter da = new SqlDataAdapter("SELECT ProductID, Productname FROM Product", con);
                DataTable dt = new DataTable();
                da.Fill(dt);

                Proald_SL.DataSource = dt;
                Proald_SL.DisplayMember = "ProductID";   
                Proald_SL.ValueMember = "ProductID";     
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

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void price_box_Click(object sender, EventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void cusname_cb_Click(object sender, EventArgs e)
        {

        }

        private void Cusname_TB_TextChanged(object sender, EventArgs e)
        {

        }

        private void label10_Click(object sender, EventArgs e)
        {

        }

        private void label11_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void label2_Click(object sender, EventArgs e)
        {
            Products products = new Products();
            products.Show();
            this.Hide();
        }

        private void label3_Click(object sender, EventArgs e)
        {
            Customers customers = new Customers();
            customers.Show();
            this.Close();
        }

        private void label5_Click(object sender, EventArgs e)
        {
            Login login = new Login();
            login.Show();
            this.Close();
        }

        private void clear_btn_SL_Click(object sender, EventArgs e)
        {
            ResetFields();
        }

        private void CusID_SL_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (CusID_SL.SelectedValue == null || CusID_SL.SelectedValue is DataRowView)
                return;

            int customerId = Convert.ToInt32(CusID_SL.SelectedValue);
            try
            {
                if (con.State == ConnectionState.Closed)
                    con.Open();

                SqlCommand cmd = new SqlCommand(
                    "SELECT CName FROM Customers WHERE CustomerID = @CustomerID", con);

                cmd.Parameters.AddWithValue("@CustomerID",
                    Convert.ToInt32(CusID_SL.SelectedValue));

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        Cusname_SL.Text = reader["CName"].ToString();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                if (con.State == ConnectionState.Closed)
                    con.Open();
            }
        }

        private void Proald_SL_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (Proald_SL.SelectedValue == null || Proald_SL.SelectedValue is DataRowView)
                return;

            int productId = Convert.ToInt32(Proald_SL.SelectedValue);

            try
            {
                if (con.State == ConnectionState.Closed)
                    con.Open();

                SqlCommand cmd = new SqlCommand(
                    "SELECT Productname, Price FROM Product WHERE ProductID = @ProductID", con);

                cmd.Parameters.AddWithValue("@ProductID",
                     Convert.ToInt32(Proald_SL.SelectedValue));

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        ProName_SL.Text = reader["Productname"].ToString();
                        Price_SL.Text = reader["Price"].ToString();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                    con.Close();
            }
        }
        private void Sale_Load(object sender, EventArgs e)
        {
            LoadCustomerID();
            LoadProductID();
            CusID_SL.SelectedIndex = -1;
            Proald_SL.SelectedIndex = -1;  
        }

        private void add_btn_SL_Click(object sender, EventArgs e)
        {
            if (CusID_SL.Text == "" || Proald_SL.Text == "" || QUAN_SL.Text == "")
            {
                MessageBox.Show("Missing Information");
            }
            int quantitySold;
            if (!int.TryParse(QUAN_SL.Text, out quantitySold) || quantitySold <= 0)
            {
                MessageBox.Show("Please enter a valid positive integer for quantity.");
                return;
            }
            if (CusID_SL.SelectedValue == null || Proald_SL.SelectedValue == null)
            {
                MessageBox.Show("Please select Customer and Product!");
                return;
            }
            if (quantitySold <= 0)
            {
                MessageBox.Show("Quantity must be > 0");
                return;
            }
            try
            {
                if (con.State == ConnectionState.Closed)
                    con.Open(); SqlCommand cmd = new SqlCommand("SELECT Quantity, Price" +
                    " FROM Product WHERE ProductID = @ProductID", con);
                cmd.Parameters.AddWithValue("@ProductID", Proald_SL.Text);

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (!reader.Read())
                    {
                        MessageBox.Show("Product not found");
                        con.Close();
                    }
                    int availableQuantity = Convert.ToInt32(reader["Quantity"]);
                    decimal price = Convert.ToDecimal(reader["Price"]);
                    reader.Close();
                    if(quantitySold > availableQuantity)
                    {
                        MessageBox.Show("Not enough stock available.");
                        con.Close();
                    }
                    decimal totalPrice = price * quantitySold;
                    SqlCommand insertCmd = new SqlCommand(
      "INSERT INTO Sales (CustomerID, CustomerName, ProductID, ProductName, QuantitySold, TotalAmount, SaleDate) " +
      "VALUES (@CustomerID, @CustomerName, @ProductID, @ProductName, @Quantity, @Price, @Date)", con);
                    cmd.Parameters.AddWithValue("@CustomerID", Convert.ToInt32(CusID_SL.SelectedValue));
                    insertCmd.Parameters.Add("@CustomerID", SqlDbType.Int).Value = Convert.ToInt32(CusID_SL.SelectedValue);
                    insertCmd.Parameters.Add("@CustomerName", SqlDbType.NVarChar).Value = Cusname_SL.Text;
                    insertCmd.Parameters.Add("@ProductID", SqlDbType.Int).Value = Convert.ToInt32(Proald_SL.SelectedValue);
                    insertCmd.Parameters.Add("@ProductName", SqlDbType.NVarChar).Value = ProName_SL.Text;
                    insertCmd.Parameters.Add("@Quantity", SqlDbType.Int).Value = quantitySold;
                    insertCmd.Parameters.Add("@Price", SqlDbType.Decimal).Value = totalPrice;
                    insertCmd.Parameters.Add("@Date", SqlDbType.DateTime).Value = dateTimePicker1.Value;
                    insertCmd.ExecuteNonQuery();

                    SqlCommand updateCmd = new SqlCommand("UPDATE Product SET Quantity" +
                        " = Quantity - @Quantity WHERE ProductID = @ProductID", con);
                    updateCmd.Parameters.AddWithValue("@Quantity", quantitySold);
                    updateCmd.Parameters.AddWithValue("@ProductID", Convert.ToInt32(Proald_SL.SelectedValue));
                    updateCmd.ExecuteNonQuery();
                }
                DisplaySale();
                ResetFields();
                MessageBox.Show("Sale added successfully!");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                con.Close();
                DisplaySale();
                ResetFields();
            }
        }

        private void QUAN_SL_TextChanged(object sender, EventArgs e)
        {
            if ( decimal.TryParse(Price_SL.Text, out decimal price) && int.TryParse(QUAN_SL.Text, out int quantity))
            {
                decimal totalPrice = price * quantity;
                Price_SL.Text = totalPrice.ToString("F2");
            }
            else
            {
                Price_SL.Text = "0.00";
            }
        }
    }
}
