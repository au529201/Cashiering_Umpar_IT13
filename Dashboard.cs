using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Cashiering_Umpar_IT13
{
    public partial class Dashboard : Form
    {
        // 🔹 SQL Server connection string
        private readonly string connectionString = @"Data Source=DESKTOP-ACGP94N\SQLEXPRESS;Initial Catalog=MedicineDB;Integrated Security=True";

        public Dashboard()
        {
            InitializeComponent();
            LoadData();
            ConfigureDataGridView();
        }

        // 🔹 Configure DataGridView display
        private void ConfigureDataGridView()
        {
            dgvMedicines.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvMedicines.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dgvMedicines.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMedicines.MultiSelect = false;
        }

        // 🔹 Load all records into DataGridView
        private void LoadData()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "SELECT * FROM Medicines";
                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvMedicines.DataSource = dt;
            }
        }

        // 🔹 Add or update medicine
        private void SaveMedicine(bool isUpdate = false)
        {
            if (!ValidateFields(out int qty)) return;

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                string query = isUpdate
                    ? "UPDATE Medicines SET MedicineName=@Name, Quantity=@Qty, Description=@Desc WHERE MedicineID=@ID"
                    : "INSERT INTO Medicines (MedicineName, Quantity, Description) VALUES (@Name, @Qty, @Desc)";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    if (isUpdate) cmd.Parameters.AddWithValue("@ID", txtMedicineID.Text.Trim());
                    cmd.Parameters.AddWithValue("@Name", txtMedicineName.Text.Trim());
                    cmd.Parameters.AddWithValue("@Qty", qty);
                    cmd.Parameters.AddWithValue("@Desc", txtDescription.Text.Trim());
                    cmd.ExecuteNonQuery();
                }
            }

            MessageBox.Show($"Medicine {(isUpdate ? "updated" : "added")} successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadData();
            ClearFields();
        }

        // 🔹 Validate input fields
        private bool ValidateFields(out int quantity)
        {
            quantity = 0;

            if (string.IsNullOrWhiteSpace(txtMedicineName.Text) ||
                string.IsNullOrWhiteSpace(txtQuantity.Text) ||
                string.IsNullOrWhiteSpace(txtDescription.Text))
            {
                MessageBox.Show("Please fill in all fields!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!int.TryParse(txtQuantity.Text.Trim(), out quantity))
            {
                MessageBox.Show("Quantity must be a valid number!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtQuantity.Focus();
                return false;
            }

            return true;
        }

        // 🔹 Clear all input fields
        private void ClearFields()
        {
            txtMedicineID.Clear();
            txtMedicineName.Clear();
            txtQuantity.Clear();
            txtDescription.Clear();
            txtMedicineName.Focus();
        }

        // 🔹 Event handlers

        private void btnAdd_Click(object sender, EventArgs e) => SaveMedicine();

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMedicineID.Text))
            {
                MessageBox.Show("Please select a record to update!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SaveMedicine(isUpdate: true);
        }

        private void btnClear_Click(object sender, EventArgs e) => ClearFields();

        private void btnSearch_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                string query = "SELECT * FROM Medicines WHERE 1=1";

                if (!string.IsNullOrWhiteSpace(txtMedicineID.Text)) query += " AND MedicineID = @ID";
                if (!string.IsNullOrWhiteSpace(txtMedicineName.Text)) query += " AND MedicineName LIKE @Name";
                if (!string.IsNullOrWhiteSpace(txtDescription.Text)) query += " AND Description LIKE @Desc";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    if (!string.IsNullOrWhiteSpace(txtMedicineID.Text)) cmd.Parameters.AddWithValue("@ID", txtMedicineID.Text.Trim());
                    if (!string.IsNullOrWhiteSpace(txtMedicineName.Text)) cmd.Parameters.AddWithValue("@Name", "%" + txtMedicineName.Text.Trim() + "%");
                    if (!string.IsNullOrWhiteSpace(txtDescription.Text)) cmd.Parameters.AddWithValue("@Desc", "%" + txtDescription.Text.Trim() + "%");

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvMedicines.DataSource = dt;
                }
            }
        }

        private void dgvMedicines_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvMedicines.Rows[e.RowIndex];
            txtMedicineID.Text = row.Cells["MedicineID"].Value.ToString();
            txtMedicineName.Text = row.Cells["MedicineName"].Value.ToString();
            txtQuantity.Text = row.Cells["Quantity"].Value.ToString();
            txtDescription.Text = row.Cells["Description"].Value.ToString();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            this.Hide();
            new Form1().Show();
        }

        private void Dashboard_FormClosing(object sender, FormClosingEventArgs e) => Application.Exit();
    }
}
