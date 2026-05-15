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
    public partial class OrderForm : Form
    {
        string connectionString =
        @"Data Source=localhost\SQLEXPRESS;
          Initial Catalog=AgentCustomerDB;
          Integrated Security=True;
          TrustServerCertificate=True";

        public OrderForm()
        {
            InitializeComponent();
            LoadOrders();
            LoadCustomers();
            LoadAgents();
        }
        private void LoadOrders()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM ORDERS", con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvOrders.DataSource = dt;
            }
        }
        private void LoadCustomers()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlDataAdapter da = new SqlDataAdapter("SELECT CUST_CODE FROM CUSTOMERS", con);
                DataTable dt = new DataTable();
                da.Fill(dt);

                cmbCustCode.DataSource = dt;
                cmbCustCode.DisplayMember = "CUST_CODE";
                cmbCustCode.ValueMember = "CUST_CODE";
            }
        }
        private void LoadAgents()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlDataAdapter da = new SqlDataAdapter("SELECT AGENT_CODE FROM AGENTS", con);
                DataTable dt = new DataTable();
                da.Fill(dt);

                cmbAgentCode.DataSource = dt;
                cmbAgentCode.DisplayMember = "AGENT_CODE";
                cmbAgentCode.ValueMember = "AGENT_CODE";
            }
        }
        private void ClearFields()
        {
            txtOrderNo.Clear();
            txtOrderAmt.Clear();
            txtAdvanceAmt.Clear();
            txtOrderDesc.Clear();
            cmbCustCode.SelectedIndex = -1;
            cmbAgentCode.SelectedIndex = -1;
            dtpOrderDate.Value = DateTime.Now;
            txtOrderNo.Focus();
        }
        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            // 1. Empty validation
            if (txtOrderNo.Text == "" || txtOrderAmt.Text == "" ||
                txtAdvanceAmt.Text == "" || cmbCustCode.SelectedIndex == -1 ||
                cmbAgentCode.SelectedIndex == -1)
            {
                MessageBox.Show("Please fill all fields");
                return;
            }

            decimal orderAmt, advAmt;

            // 2. Number validation
            if (!decimal.TryParse(txtOrderAmt.Text, out orderAmt) ||
                !decimal.TryParse(txtAdvanceAmt.Text, out advAmt))
            {
                MessageBox.Show("Enter valid numeric amounts");
                return;
            }

            // 3. Advance <= Order
            if (advAmt > orderAmt)
            {
                MessageBox.Show("Advance amount cannot be greater than Order amount");
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    // 4. Duplicate order check
                    SqlCommand check = new SqlCommand(
                        "SELECT COUNT(*) FROM ORDERS WHERE ORDER_NO=@no", con);
                    check.Parameters.AddWithValue("@no", txtOrderNo.Text);

                    int exists = (int)check.ExecuteScalar();
                    if (exists > 0)
                    {
                        MessageBox.Show("Order No already exists!");
                        return;
                    }

                    // 5. Insert
                    SqlCommand cmd = new SqlCommand(@"
INSERT INTO ORDERS
(Order_No, Order_Amt, Advance_Amt, Order_Date, Cust_Code, Agent_Code, Order_Description)
VALUES
(@no, @amt, @adv, @date, @cust, @agent, @desc)", con);

                    cmd.Parameters.AddWithValue("@no", txtOrderNo.Text);
                    cmd.Parameters.AddWithValue("@amt", orderAmt);
                    cmd.Parameters.AddWithValue("@adv", advAmt);
                    cmd.Parameters.AddWithValue("@date", dtpOrderDate.Value);
                    cmd.Parameters.AddWithValue("@cust", cmbCustCode.SelectedValue);
                    cmd.Parameters.AddWithValue("@agent", cmbAgentCode.SelectedValue);
                    cmd.Parameters.AddWithValue("@desc", txtOrderDesc.Text);

                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Order added successfully!");
                LoadOrders();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void dgvOrders_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvOrders.Rows[e.RowIndex];

                txtOrderNo.Text = row.Cells["ORDER_NO"].Value.ToString();
                txtOrderAmt.Text = row.Cells["ORDER_AMT"].Value.ToString();
                txtAdvanceAmt.Text = row.Cells["ADVANCE_AMT"].Value.ToString();
                dtpOrderDate.Value = Convert.ToDateTime(row.Cells["ORDER_DATE"].Value);
                cmbCustCode.SelectedValue = row.Cells["CUST_CODE"].Value.ToString();
                cmbAgentCode.SelectedValue = row.Cells["AGENT_CODE"].Value.ToString();
                txtOrderDesc.Text = row.Cells["Order_Description"].Value.ToString();
            }

        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (txtOrderNo.Text == "")
            {
                MessageBox.Show("Select an order first");
                return;
            }

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(@"
UPDATE ORDERS SET
ORDER_AMT=@amt,
ADVANCE_AMT=@adv,
ORDER_DATE=@date,
CUST_CODE=@cust,
AGENT_CODE=@agent,
Order_Description=@desc
WHERE ORDER_NO=@no", con);


                cmd.Parameters.AddWithValue("@no", txtOrderNo.Text);
                cmd.Parameters.AddWithValue("@amt", Convert.ToDecimal(txtOrderAmt.Text));
                cmd.Parameters.AddWithValue("@adv", Convert.ToDecimal(txtAdvanceAmt.Text));
                cmd.Parameters.AddWithValue("@date", dtpOrderDate.Value);
                cmd.Parameters.AddWithValue("@cust", cmbCustCode.SelectedValue);
                cmd.Parameters.AddWithValue("@agent", cmbAgentCode.SelectedValue);
                cmd.Parameters.AddWithValue("@desc", txtOrderDesc.Text);

                con.Open();
                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Order updated successfully!");
            LoadOrders();
            ClearFields();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (txtOrderNo.Text == "")
            {
                MessageBox.Show("Select an order first");
                return;
            }

            if (MessageBox.Show("Are you sure?", "Confirm",
                MessageBoxButtons.YesNo) == DialogResult.No)
                return;

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(
"DELETE FROM ORDERS WHERE Order_No=@no", con);


                cmd.Parameters.AddWithValue("@no", txtOrderNo.Text);

                con.Open();
                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Order deleted successfully!");
            LoadOrders();
            ClearFields();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void txtOrderNo_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsLetterOrDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtOrderAmt_KeyPress(object sender, KeyPressEventArgs e)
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

        private void txtOrderDesc_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsLetterOrDigit(e.KeyChar) &&
            !char.IsWhiteSpace(e.KeyChar) &&
            !char.IsControl(e.KeyChar) &&
            e.KeyChar != '.' &&
            e.KeyChar != ',')
            {
                e.Handled = true;
            }
        }

        private void dtpOrderDate_ValueChanged(object sender, EventArgs e)
        {
            if (dtpOrderDate.Value > DateTime.Now)
            {
                MessageBox.Show("Order date cannot be in the future");
                dtpOrderDate.Value = DateTime.Now;
            }
        }

        private void dgvOrders_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
