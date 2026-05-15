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
    public partial class AgentForm : Form
    {
        string connectionString =
        @"Data Source=localhost\SQLEXPRESS;
        Initial Catalog=AgentCustomerDB;
        Integrated Security=True;
        TrustServerCertificate=True";

        public AgentForm()
        {
            InitializeComponent();
            LoadAgents();
        }
        private void LoadAgents()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM AGENTS", con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvAgents.DataSource = dt;
            }
        }
        private void ClearFields()
        {
            txtAgentCode.Clear();
            txtAgentName.Clear();
            txtWorkingArea.Clear();
            txtCommission.Clear();
            txtPhoneNo.Clear();
            txtCountry.Clear();
            txtAgentCode.Focus();
        }



        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void txtAgentCode_Enter(object sender, EventArgs e)
        {

        }

        private void dgvAgents_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void txtPhoneNo_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void txtPhoneNo_DoubleClick(object sender, EventArgs e)
        {

        }

        private void txtPhoneNo_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtAgentName_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtAgentName_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsLetter(e.KeyChar) && !char.IsControl(e.KeyChar) && !char.IsWhiteSpace(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtWorkingArea_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsLetter(e.KeyChar) && !char.IsControl(e.KeyChar) && !char.IsWhiteSpace(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtCountry_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsLetter(e.KeyChar) && !char.IsControl(e.KeyChar) && !char.IsWhiteSpace(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtCommission_KeyPress(object sender, KeyPressEventArgs e)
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

        private void txtAgentCode_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            // 1. Empty validation
            if (txtAgentCode.Text == "" || txtAgentName.Text == "" ||
                txtWorkingArea.Text == "" || txtCommission.Text == "" ||
                txtPhoneNo.Text == "" || txtCountry.Text == "")
            {
                MessageBox.Show("Please fill all fields", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    // 2. Check duplicate Agent Code
                    SqlCommand checkCmd = new SqlCommand(
                        "SELECT COUNT(*) FROM AGENTS WHERE Agent_Code=@code", con);

                    checkCmd.Parameters.AddWithValue("@code", txtAgentCode.Text);

                    int count = (int)checkCmd.ExecuteScalar();

                    if (count > 0)
                    {
                        MessageBox.Show("Agent Code already exists!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    // 3. Insert query
                    SqlCommand cmd = new SqlCommand(
                        "INSERT INTO AGENTS (Agent_Code, Agent_Name, Working_Area, Commission, Phone_No, Country) " +
                        "VALUES (@code, @name, @area, @comm, @phone, @country)", con);

                    cmd.Parameters.AddWithValue("@code", txtAgentCode.Text);
                    cmd.Parameters.AddWithValue("@name", txtAgentName.Text);
                    cmd.Parameters.AddWithValue("@area", txtWorkingArea.Text);
                    cmd.Parameters.AddWithValue("@comm", Convert.ToDecimal(txtCommission.Text));
                    cmd.Parameters.AddWithValue("@phone", txtPhoneNo.Text);
                    cmd.Parameters.AddWithValue("@country", txtCountry.Text);

                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Agent added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // 4. Refresh grid
                    LoadAgents();

                    // 5. Clear fields
                    ClearFields();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }

        }

        private void dgvAgents_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvAgents.Rows[e.RowIndex];

                txtAgentCode.Text = row.Cells["AGENT_CODE"].Value.ToString();
                txtAgentName.Text = row.Cells["AGENT_NAME"].Value.ToString();
                txtWorkingArea.Text = row.Cells["WORKING_AREA"].Value.ToString();
                txtCommission.Text = row.Cells["COMMISSION"].Value.ToString();
                txtPhoneNo.Text = row.Cells["PHONE_NO"].Value.ToString();
                txtCountry.Text = row.Cells["COUNTRY"].Value.ToString();
            }

        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"UPDATE AGENTS SET 
                         AGENT_NAME=@name,
                         WORKING_AREA=@area,
                         COMMISSION=@com,
                         PHONE_NO=@phone,
                         COUNTRY=@country
                         WHERE AGENT_CODE=@code";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@code", txtAgentCode.Text);
                cmd.Parameters.AddWithValue("@name", txtAgentName.Text);
                cmd.Parameters.AddWithValue("@area", txtWorkingArea.Text);
                cmd.Parameters.AddWithValue("@com", txtCommission.Text);
                cmd.Parameters.AddWithValue("@phone", txtPhoneNo.Text);
                cmd.Parameters.AddWithValue("@country", txtCountry.Text);

                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();
            }

            MessageBox.Show("Agent updated successfully");
            LoadAgents();
            ClearFields();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (txtAgentCode.Text == "")
            {
                MessageBox.Show("Select an agent first");
                return;
            }

            // ✅ Confirmation message
            if (MessageBox.Show("Are you sure you want to delete this agent?",
                "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
            {
                return;
            }

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(
                    "DELETE FROM AGENTS WHERE AGENT_CODE=@code", con);

                cmd.Parameters.AddWithValue("@code", txtAgentCode.Text);

                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();
            }

            MessageBox.Show("Agent deleted successfully");
            LoadAgents();
            ClearFields();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();

        }
    }
}
