using System;
using System.Data.SqlClient;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AgentCustomerOrderApp
{
    public partial class CustomerForm : Form
    {
        string connectionString =
        @"Data Source=localhost\SQLEXPRESS;
        Initial Catalog=AgentCustomerDB;
        Integrated Security=True;
        TrustServerCertificate=True";

        public CustomerForm()
        {
            InitializeComponent();
            LoadCustomers();
            LoadAgents();
        }

        private void LoadCustomers()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM CUSTOMERS", con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvCustomers.DataSource = dt;
            }
        }
        private void LoadAgents()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlDataAdapter da = new SqlDataAdapter(
                    "SELECT AGENT_CODE FROM AGENTS", con);

                DataTable dt = new DataTable();
                da.Fill(dt);

                cmbAgentCode.DataSource = dt;
                cmbAgentCode.DisplayMember = "AGENT_CODE";
                cmbAgentCode.ValueMember = "AGENT_CODE";
            }
        }
        private void ClearFields()
        {
            txtCustomerCode.Clear();
            txtCustomerName.Clear();
            txtCustomerCity.Clear();
            txtWorkingArea.Clear();
            txtCustomerCountry.Clear();
            txtGrade.Clear();
            txtOpeningAmount.Clear();
            txtReceiveAmount.Clear();
            txtPaymentAmount.Clear();
            txtOutstandingAmount.Clear();
            txtPhoneNo.Clear();
            cmbAgentCode.SelectedIndex = -1;

            txtCustomerCode.Focus();
        }


        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label11_Click(object sender, EventArgs e)
        {

        }

        private void maskedTextBox1_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {

        }

        private void grpCustomerDetails_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            // 1. Empty field validation
            if (txtCustomerCode.Text == "" || txtCustomerName.Text == "" ||
                txtCustomerCity.Text == "" || txtWorkingArea.Text == "" ||
                txtCustomerCountry.Text == "" || txtGrade.Text == "" ||
                txtOpeningAmount.Text == "" || txtReceiveAmount.Text == "" ||
                txtPaymentAmount.Text == "" || txtOutstandingAmount.Text == "" ||
                txtPhoneNo.Text == "" || cmbAgentCode.SelectedIndex == -1)
            {
                MessageBox.Show("Please fill all fields", "Validation",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    // 2. Duplicate check
                    SqlCommand checkCmd = new SqlCommand(
                        "SELECT COUNT(*) FROM CUSTOMERS WHERE CUST_CODE=@code", con);

                    checkCmd.Parameters.AddWithValue("@code", txtCustomerCode.Text);

                    int count = (int)checkCmd.ExecuteScalar();

                    if (count > 0)
                    {
                        MessageBox.Show("Customer Code already exists!",
                                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    // 3. Insert query
                    SqlCommand cmd = new SqlCommand(
                    @"INSERT INTO CUSTOMERS
            (CUST_CODE, CUST_NAME, CUST_CITY, WORKING_AREA, CUST_COUNTRY, GRADE,
             OPENING_AMT, RECEIVE_AMT, PAYMENT_AMT, OUTSTANDING_AMT, PHONE_NO, AGENT_CODE)
            VALUES
            (@code, @name, @city, @area, @country, @grade,
             @open, @receive, @pay, @out, @phone, @agent)", con);

                    // 4. Parameters
                    cmd.Parameters.AddWithValue("@code", txtCustomerCode.Text);
                    cmd.Parameters.AddWithValue("@name", txtCustomerName.Text);
                    cmd.Parameters.AddWithValue("@city", txtCustomerCity.Text);
                    cmd.Parameters.AddWithValue("@area", txtWorkingArea.Text);
                    cmd.Parameters.AddWithValue("@country", txtCustomerCountry.Text);
                    cmd.Parameters.AddWithValue("@grade", txtGrade.Text);
                    cmd.Parameters.AddWithValue("@open", Convert.ToDecimal(txtOpeningAmount.Text));
                    cmd.Parameters.AddWithValue("@receive", Convert.ToDecimal(txtReceiveAmount.Text));
                    cmd.Parameters.AddWithValue("@pay", Convert.ToDecimal(txtPaymentAmount.Text));
                    cmd.Parameters.AddWithValue("@out", Convert.ToDecimal(txtOutstandingAmount.Text));
                    cmd.Parameters.AddWithValue("@phone", txtPhoneNo.Text);
                    cmd.Parameters.AddWithValue("@agent", cmbAgentCode.SelectedValue.ToString());

                    // 5. Execute
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Customer added successfully!",
                                "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // 6. Refresh and clear
                LoadCustomers();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }


        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (txtCustomerCode.Text == "")
            {
                MessageBox.Show("Please select a customer first", "Update",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Empty validation
            if (txtCustomerName.Text == "" || txtCustomerCity.Text == "" ||
                txtWorkingArea.Text == "" || txtCustomerCountry.Text == "" ||
                txtGrade.Text == "" || txtOpeningAmount.Text == "" ||
                txtReceiveAmount.Text == "" || txtPaymentAmount.Text == "" ||
                txtOutstandingAmount.Text == "" || txtPhoneNo.Text == "" ||
                cmbAgentCode.SelectedIndex == -1)
            {
                MessageBox.Show("Please fill all fields", "Validation",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    string query = @"UPDATE CUSTOMERS SET
                             CUST_NAME=@name,
                             CUST_CITY=@city,
                             WORKING_AREA=@area,
                             CUST_COUNTRY=@country,
                             GRADE=@grade,
                             OPENING_AMT=@open,
                             RECEIVE_AMT=@receive,
                             PAYMENT_AMT=@pay,
                             OUTSTANDING_AMT=@out,
                             PHONE_NO=@phone,
                             AGENT_CODE=@agent
                             WHERE CUST_CODE=@code";

                    SqlCommand cmd = new SqlCommand(query, con);

                    cmd.Parameters.AddWithValue("@code", txtCustomerCode.Text);
                    cmd.Parameters.AddWithValue("@name", txtCustomerName.Text);
                    cmd.Parameters.AddWithValue("@city", txtCustomerCity.Text);
                    cmd.Parameters.AddWithValue("@area", txtWorkingArea.Text);
                    cmd.Parameters.AddWithValue("@country", txtCustomerCountry.Text);
                    cmd.Parameters.AddWithValue("@grade", txtGrade.Text);
                    cmd.Parameters.AddWithValue("@open", Convert.ToDecimal(txtOpeningAmount.Text));
                    cmd.Parameters.AddWithValue("@receive", Convert.ToDecimal(txtReceiveAmount.Text));
                    cmd.Parameters.AddWithValue("@pay", Convert.ToDecimal(txtPaymentAmount.Text));
                    cmd.Parameters.AddWithValue("@out", Convert.ToDecimal(txtOutstandingAmount.Text));
                    cmd.Parameters.AddWithValue("@phone", txtPhoneNo.Text);
                    cmd.Parameters.AddWithValue("@agent", cmbAgentCode.SelectedValue.ToString());

                    con.Open();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Customer updated successfully!", "Success",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);

                LoadCustomers();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }

        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (txtCustomerCode.Text == "")
            {
                MessageBox.Show("Please select a customer first", "Delete",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Confirmation
            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this customer?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.No)
                return;

            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    SqlCommand cmd = new SqlCommand(
                        "DELETE FROM CUSTOMERS WHERE CUST_CODE=@code", con);

                    cmd.Parameters.AddWithValue("@code", txtCustomerCode.Text);

                    con.Open();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Customer deleted successfully!", "Success",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);

                LoadCustomers();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }

        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void dgvCustomers_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvCustomers.Rows[e.RowIndex];

                txtCustomerCode.Text = row.Cells["CUST_CODE"].Value.ToString();
                txtCustomerName.Text = row.Cells["CUST_NAME"].Value.ToString();
                txtCustomerCity.Text = row.Cells["CUST_CITY"].Value.ToString();
                txtWorkingArea.Text = row.Cells["WORKING_AREA"].Value.ToString();
                txtCustomerCountry.Text = row.Cells["CUST_COUNTRY"].Value.ToString();
                txtGrade.Text = row.Cells["GRADE"].Value.ToString();
                txtOpeningAmount.Text = row.Cells["OPENING_AMT"].Value.ToString();
                txtReceiveAmount.Text = row.Cells["RECEIVE_AMT"].Value.ToString();
                txtPaymentAmount.Text = row.Cells["PAYMENT_AMT"].Value.ToString();
                txtOutstandingAmount.Text = row.Cells["OUTSTANDING_AMT"].Value.ToString();
                txtPhoneNo.Text = row.Cells["PHONE_NO"].Value.ToString();
                cmbAgentCode.SelectedValue = row.Cells["AGENT_CODE"].Value.ToString();
            }

        }

        private void txtPhoneNo_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
                e.Handled = true;
        }

        private void txtOpeningAmount_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtOpeningAmount_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar) && e.KeyChar != '.')
            {
                e.Handled = true;
            }

            // allow only one dot
            if (e.KeyChar == '.' && ((TextBox)sender).Text.Contains("."))
            {
                e.Handled = true;
            }

        }

        private void txtReceiveAmount_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtReceiveAmount_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar) && e.KeyChar != '.')
                e.Handled = true;

            if (e.KeyChar == '.' && ((TextBox)sender).Text.Contains("."))
                e.Handled = true;
        }

        private void txtPaymentAmount_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar) && e.KeyChar != '.')
                e.Handled = true;

            if (e.KeyChar == '.' && ((TextBox)sender).Text.Contains("."))
                e.Handled = true;
        }

        private void txtOutstandingAmount_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtOutstandingAmount_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar) && e.KeyChar != '.')
                e.Handled = true;

            if (e.KeyChar == '.' && ((TextBox)sender).Text.Contains("."))
                e.Handled = true;
        }

        private void txtCustomerName_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsLetter(e.KeyChar) && !char.IsControl(e.KeyChar) && !char.IsWhiteSpace(e.KeyChar))
                e.Handled = true;
        }

        private void txtCustomerCity_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsLetter(e.KeyChar) && !char.IsControl(e.KeyChar) && !char.IsWhiteSpace(e.KeyChar))
                e.Handled = true;
        }

        private void txtWorkingArea_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsLetter(e.KeyChar) && !char.IsControl(e.KeyChar) && !char.IsWhiteSpace(e.KeyChar))
                e.Handled = true;
        }

        private void txtCustomerCountry_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsLetter(e.KeyChar) && !char.IsControl(e.KeyChar) && !char.IsWhiteSpace(e.KeyChar))
                e.Handled = true;
        }

        private void cmbAgentCode_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsLetterOrDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void cmbAgentCode_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
