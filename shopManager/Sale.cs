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
            //this.WindowState = FormWindowState.Maximized;
            DisplaySale();

        }
        SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\quang\Documents\HardWare_Data_Shop.mdf;Integrated Security=True;Connect Timeout=30;Encrypt=False");

        private void DisplaySale()
        {
            try
            {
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
                con.Open();
                SqlCommand cmd = new SqlCommand("SELECT CustomerID FROM Customers", con);
                SqlDataReader sqldataReader = cmd.ExecuteReader();
                while (sqldataReader.Read())
                {
                    CusID_SL.Items.Add(sqldataReader["CustomerID"].ToString());
                }
                {
                    
                }
            }
            catch( Exception ex ) {

                MessageBox.Show(ex.Message);
            }
            finally { 
                con.Close();
            }
        }
        private void LoadProductID()
        {
            try
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("SELECT ProductID FROM Product", con);
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    Proald_SL.Items.Add(reader["ProductID"].ToString());
                }
                {

                }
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
            if (CusID_SL.SelectedItem == null) return;

            try
            {
                if (con.State == ConnectionState.Closed)
                    con.Open();

                SqlCommand cmd = new SqlCommand(
                    "SELECT CName FROM Customers WHERE CustomerID = @CustomerID", con);

                cmd.Parameters.AddWithValue("@CustomerID",
                    Convert.ToInt32(CusID_SL.SelectedItem));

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
                if (con.State == ConnectionState.Open)
                    con.Close();
            }
        }

        private void Proald_SL_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (Proald_SL.SelectedItem == null) return;

            try
            {
                if (con.State == ConnectionState.Closed)
                    con.Open();

                SqlCommand cmd = new SqlCommand(
                    "SELECT Productname, Price FROM Product WHERE ProductID = @ProductID", con);

                cmd.Parameters.AddWithValue("@ProductID",
                    Convert.ToInt32(Proald_SL.SelectedItem));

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
        }
    }
}
