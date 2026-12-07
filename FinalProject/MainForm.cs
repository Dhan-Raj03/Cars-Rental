using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace FinalProject
{
    public partial class MainForm : Form
    {
        string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;
                                  AttachDbFilename=C:\2nd Sem\Software Engeneering\FinalProject\FinalProject\Cars.mdf;
                                  Integrated Security=True;";
        public MainForm()
        {
            InitializeComponent();
        }

        private void LoadCarList()
        {
            string query = "SELECT * FROM Cars Where IsAvailable = 1";
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                DataTable carTable = new DataTable();
                adapter.Fill(carTable);
                gridAvailable.DataSource = carTable;
            }
        }

        private void LoadRentedCars()
        {
            string query = @"
         SELECT 
            Booking.CustomerName, 
            Booking.TotalDays, 
            Booking.TotalAmount,     
            Cars.CarID,                 
            Cars.CarName, 
            Cars.CarType
        FROM Booking
        INNER JOIN Cars ON Booking.CarId = Cars.CarId
        WHERE Cars.IsAvailable = 0";

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlDataAdapter da = new SqlDataAdapter(query, conn))
            {
                DataTable table = new DataTable();
                da.Fill(table);
                gridRented.DataSource = table;
                gridRented.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
        }

        private void UpdateTotalRevenue()
        {
            string query = "SELECT SUM(TotalAmount) FROM Booking";
            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                conn.Open();
                object result = cmd.ExecuteScalar();
                decimal totalRevenue = result != DBNull.Value ? Convert.ToDecimal(result) : 0;
                lblTotalRevenue.Text = $"Total Revenue: ${totalRevenue:F2}";
            }
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            LoadCarList();
            LoadRentedCars();
            UpdateTotalRevenue();
        }

        private void btnBook_Click(object sender, EventArgs e)
        {
            if (gridAvailable.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a car to book.");
                return;
            }

            if (!chkLicense.Checked)
            {
                MessageBox.Show("Please agree to all terms and conditions.");
                return;
            }

            if (string.IsNullOrEmpty(txtFristName.Text) || string.IsNullOrEmpty(txtSurName.Text))
            {
                MessageBox.Show("Please fill in all customer details.");
                return;
            }

            if (!int.TryParse(txtDays.Text, out int Days) || string.IsNullOrEmpty(txtDays.Text))
            {
                MessageBox.Show("Please enter a valid number of days.");
                return;
            }

            if (Days < 1 || Days > 28)
            {
                MessageBox.Show("Please enter a number of days between 1 and 28.");
                return;
            }


            string FullName = txtFristName.Text + " " + txtSurName.Text;
            decimal PricePerDay = Convert.ToDecimal(gridAvailable.SelectedRows[0].Cells["PricePerDay"].Value);
            decimal TotalAmount = PricePerDay * Days;
            if (chkBreakDown.Checked)
            {
                TotalAmount += 2 * Days;
            }
            if (chkMileage.Checked)
            {
                TotalAmount += 10 * Days;
            }
            lblTotalRevenue.Text = $"Total Amount: {TotalAmount:C}";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                using (SqlTransaction trans = conn.BeginTransaction())
                {
                    try
                    {

                        int carId = Convert.ToInt32(gridAvailable.SelectedRows[0].Cells["CarID"].Value);

                        string sqlBook = "INSERT INTO Booking (CustomerName, CarId, TotalDays, TotalAmount) VALUES (@CustomerName, @CarId, @TotalDays, @TotalAmount)";

                        using (SqlCommand cmdBook = new SqlCommand(sqlBook, conn, trans))
                        {
                            cmdBook.Parameters.AddWithValue("@CustomerName", FullName);
                            cmdBook.Parameters.AddWithValue("@CarId", carId);
                            cmdBook.Parameters.AddWithValue("@TotalDays", Days);
                            cmdBook.Parameters.AddWithValue("@TotalAmount", TotalAmount);
                            cmdBook.ExecuteNonQuery();
                        }

                        string sqlUpdateCar = "UPDATE Cars SET IsAvailable = 0 WHERE CarId = @CarId";

                        using (SqlCommand cmdUpdateCar = new SqlCommand(sqlUpdateCar, conn, trans))
                        {
                            cmdUpdateCar.Parameters.AddWithValue("@CarId", carId);
                            cmdUpdateCar.ExecuteNonQuery();
                        }

                        trans.Commit();
                        string receiptMessage = "Booking Successful!\n\n" +
                                                $"Customer Name: {FullName}\n" +
                                                $"Car: {gridAvailable.SelectedRows[0].Cells["CarName"].Value}\n" +
                                                $"Days: {Days}\n";
                        if (chkBreakDown.Checked) 
                        {
                            receiptMessage += $"Breakdown Cover: {(2*Days).ToString("C")}\n";
                        }
                        if (chkMileage.Checked) 
                        {
                            receiptMessage += $"Unlimited Mileage: {(10*Days).ToString("C")}\n";
                        }
                        receiptMessage += $"Total Amount: {TotalAmount.ToString("C")}\n\n" +
                                          "Thank you for your booking!";
                        MessageBox.Show(receiptMessage, "Receipt");
                        LoadCarList();
                        LoadRentedCars();
                        UpdateTotalRevenue();
                    }
                    catch (Exception ex)
                    {
                        trans.Rollback();
                        MessageBox.Show("Error: " + ex.Message);
                    }
                }
            }
        }
        private void btnReturn_Click_1(object sender, EventArgs e)
        {
            if (gridRented.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a rented car to return.");
                return;
            }

            int carId = Convert.ToInt32(gridRented.SelectedRows[0].Cells[3].Value);
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string sqlReturn = "UPDATE Cars SET IsAvailable = 1 WHERE CarId = @CarId";
                using (SqlCommand cmdReturn = new SqlCommand(sqlReturn, conn))
                {
                    cmdReturn.Parameters.AddWithValue("@CarId", carId);
                    int rowsAffected = cmdReturn.ExecuteNonQuery();
                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Car returned successfully!");
                        LoadCarList();
                        LoadRentedCars();

                    }
                    else
                    {
                        MessageBox.Show("Error returning car. Please try again.");
                    }
                }
            }
        }
        private void btnRented_Click_1(object sender, EventArgs e)
        {
            tabMain.SelectedIndex = 1;
        }
        private void btnDashBoard_Click_1(object sender, EventArgs e)
        {
            tabMain.SelectedIndex = 2;
        }
        private void btnReturnDashboard_Click(object sender, EventArgs e)
        {
            tabMain.SelectedIndex = 0;
        }
        private void btnLogout_Click_1(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Are you sure you want to logout?", "Logout", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                //Application.Exit();
                LoginForm loginForm = new LoginForm();
                loginForm.Show();
                this.Hide();
            }
            else
            {
                // Do nothing, stay on the form
            }
        }
        private void btnCancel_Click(object sender, EventArgs e)
        {
            txtFristName.Clear();
            txtSurName.Clear();
            txtDays.Clear();
            chkBreakDown.Checked = false;
            chkLicense.Checked = false;
            chkMileage.Checked = false;
            gridAvailable.ClearSelection();

        }
        private void panel2_Paint(object sender, PaintEventArgs e) { }
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
        private void pnlBooking_Paint(object sender, PaintEventArgs e) { }
        private void txtFristName_TextChanged(object sender, EventArgs e) { }
        private void txtSurName_TextChanged(object sender, EventArgs e) { }
        private void txtDays_TextChanged(object sender, EventArgs e) { }
        private void chkLicense_CheckedChanged(object sender, EventArgs e) { }
        private void chkMileage_CheckedChanged(object sender, EventArgs e) { }
        private void chkBreakDown_CheckedChanged(object sender, EventArgs e) { }
        private void pnlCarlist_Paint(object sender, PaintEventArgs e) { }
        private void tabRented_Click(object sender, EventArgs e) { }
        private void label1_Click(object sender, EventArgs e) { }
        private void tabBooking_Click(object sender, EventArgs e) { }
        private void gridRented_CellContentClick(object sender, DataGridViewCellEventArgs e) { }

        private void button3_Click(object sender, EventArgs e)
        {
            tabMain.SelectedIndex = 0;
        }
        private void panel1_Paint(object sender, PaintEventArgs e){}
    }
}