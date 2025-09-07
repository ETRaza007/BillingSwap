using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Runtime.Remoting.Metadata.W3cXsd2001;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Runtime.CompilerServices.RuntimeHelpers;

namespace BillSwap
{
    public partial class Supplier: Form
    {
        SqlConnection Rinn = new SqlConnection(ConfigurationManager.ConnectionStrings["MyConStr"].ConnectionString);
        public Supplier()
        {
            InitializeComponent();
            GetStatesDDL();
            GetBankDDL();
            ddlbank.SelectedIndex = -1;
            ddlbank.Text = "Select Bank";
            ddlstate.SelectedIndex = -1;
            ddlstate.Text = "Select State";
            txtCOM.Focus();
           
            SetPlaceholder(txtsearch, "Search Keyword....");
           
        }

        private void GetSuppliersData()
        {
            try
            {
                string ddr = "Select  ROW_NUMBER() over (order by SupID) as [S.No],SupID,CompName,ContactNum,Address,City,State,CAST(sts as int) as Status from TblSuppliers Order by SupID DESC";
                SqlCommand cmd = new SqlCommand(ddr, Rinn);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridSupp.DataSource = dt;
                if (dataGridSupp.Columns["Edit"] == null)
                {
                    DataGridViewButtonColumn btnEdit = new DataGridViewButtonColumn();
                    btnEdit.HeaderText = "Edit";
                    btnEdit.Name = "Edit";
                    btnEdit.Text = "Edit";
                    btnEdit.UseColumnTextForButtonValue = true;
                    dataGridSupp.Columns.Add(btnEdit);
                }

                if (dataGridSupp.Columns["Delete"] == null)
                {
                    DataGridViewButtonColumn btnDelete = new DataGridViewButtonColumn();
                    btnDelete.HeaderText = "Delete";
                    btnDelete.Name = "Delete";
                    btnDelete.Text = "Delete";
                    btnDelete.UseColumnTextForButtonValue = true;
                    dataGridSupp.Columns.Add(btnDelete);
                }
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void dataGridView1_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dataGridSupp.Columns[e.ColumnIndex].Name == "Status" && e.Value != null)
            {
                if (e.Value.ToString() == "1")
                {
                    e.Value = "Active";
                    e.CellStyle.ForeColor = Color.Green;
                }
                else
                {
                    e.Value = "Inactive";
                    e.CellStyle.ForeColor = Color.Red;
                }
            }
        }

        private void GetBankDDL()
        {
            
            SqlCommand dd = new SqlCommand("Select * from tblBanks", Rinn);
            SqlDataAdapter da = new SqlDataAdapter(dd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            ddlbank.DataSource = dt;
            ddlbank.DisplayMember = "BankName";
            ddlbank.ValueMember = "BankId";
        }

        private void GetStatesDDL()
        {
           
            string qrry = "Select * from tblStates";
            SqlCommand ff = new SqlCommand(qrry, Rinn);
            SqlDataAdapter da = new SqlDataAdapter(ff);
            DataTable dt = new DataTable();
            da.Fill(dt);
            ddlstate.DataSource = dt;
            ddlstate.DisplayMember = "StateName";
            ddlstate.ValueMember = "StateId";
        }

        private void Clearner()
        {
            txtCOM.Text = string.Empty;
            txtaddress.Text = string.Empty;
            txtcity.Text = string.Empty;
            ddlstate.Text = "Select State";
            txtpincode.Text = string.Empty;
            txtemail.Text = string.Empty;
            txtphone.Text = string.Empty;
            ddlbank.Text = "Select Bank";
            txtaccno.Text = string.Empty;
            txtifsc.Text = string.Empty;
            txtpan.Text = string.Empty;
            txtgstin.Text = string.Empty;
            txtstate2.Text = string.Empty;
            txtconperson.Text = string.Empty;
            txtconno.Text = string.Empty;
            txtremark.Text = string.Empty;
            btnsave.Text = "Save";
        }       

        private void btnsave_Click_1(object sender, EventArgs e)
        {
            try
            {
                if (btnsave.Text == "Save")
                {
                    if (txtCOM.Text == string.Empty)
                    {
                        MessageBox.Show("Please Enter Company Name", "Using Alert", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtCOM.Focus();
                        return;
                    }
                    if (txtcity.Text == string.Empty)
                    {
                        MessageBox.Show("Please Enter Your City Here", "Using Alert", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtcity.Focus();
                        return;
                    }
                    if (txtphone.Text == string.Empty)
                    {
                        MessageBox.Show("Please Enter Phone Number", "Using Alert", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtphone.Focus();
                        return;
                    }
                    if (txtconno.Text == string.Empty)
                    {
                        MessageBox.Show("Please Enter Your Contact Number", "Using Alert", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtconno.Focus();
                        return;
                    }

                    else
                    {
                        string Chk = "Select SupID,CompName,ContactNum from TblSuppliers Where CompName ='" + txtCOM.Text.Trim() + "'";
                        SqlCommand md = new SqlCommand(Chk, Rinn);
                        SqlDataAdapter da = new SqlDataAdapter(md);
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        if (dt.Rows.Count > 0)
                        {
                            MessageBox.Show("Supplier Name Already Exist", "Using Alert", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                        else
                        {
                            Rinn.Open();
                            string Insert = "Insert Into tblSuppliers (CompName,Address,City,State,Pincode,Email,PhoneNo,BankName,AccNo,IFSC,PANo,GSTIN,State2,ContactPrsn,ContactNum,Remarks,CreateDate,CreatedBy,sts) Values ('" + txtCOM.Text.Trim() + "','" + txtaddress.Text.Trim() + "','" + txtcity.Text.Trim() + "','" + ddlstate.Text.Trim() + "','" + txtpincode.Text.Trim() + "','" + txtemail.Text.Trim() + "','" + txtphone.Text.Trim() + "','" + ddlbank.Text.Trim() + "','" + txtaccno.Text.Trim() + "','" + txtifsc.Text.Trim() + "','" + txtpan.Text.Trim() + "','" + txtgstin.Text.Trim() + "','" + txtstate2.Text.Trim() + "','" + txtconperson.Text.Trim() + "','" + txtconno.Text.Trim() + "','" + txtremark.Text.Trim() + "',GETDATE(),'Owner','1')";
                            SqlCommand cmd = new SqlCommand(Insert, Rinn);
                            int i = cmd.ExecuteNonQuery();
                            if (i > 0)
                            {
                                MessageBox.Show("Supplier Saved Success", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                Clearner();
                            }
                            else
                            {
                                MessageBox.Show("Supplier Not Saved", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            }
                            Rinn.Close();
                            GetSuppliersData();
                        }
                    }
                }
                else
                {
                    try
                    {
                        Rinn.Open();
                        string updt = "Update TblSuppliers Set CompName='" + txtCOM.Text.Trim() + "',	Address='" + txtaddress.Text.Trim() + "',	City='" + txtcity.Text.Trim() + "',	State='" + ddlstate.Text.Trim() + "',	Pincode	='" + txtpincode.Text.Trim() + "',Email='" + txtemail.Text.Trim() + "',	PhoneNo	='" + txtphone.Text.Trim() + "',BankName='" + ddlbank.Text.Trim() + "',	AccNo	='" + txtaccno.Text.Trim() + "',IFSC	='" + txtifsc.Text.Trim() + "',PANo='" + txtpan.Text.Trim() + "',	GSTIN	='" + txtgstin.Text.Trim() + "',State2	='" + txtstate2.Text.Trim() + "',ContactPrsn='" + txtconperson.Text.Trim() + "',	ContactNum	='" + txtconno.Text.Trim() + "',Remarks='" + txtremark.Text.Trim() + "', ModifierName='Owner',ModifierDate=GetDate() Where SupID = '" + SuppIDlbl.Text + "'";
                        SqlCommand mm = new SqlCommand(updt, Rinn);
                        DialogResult result = MessageBox.Show("Are you sure you want to update this product?", "Confirm Update", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                        if (result == DialogResult.Yes)
                        {
                            mm.ExecuteNonQuery();
                            MessageBox.Show("Supplier Details Updated Successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            Clearner();
                            
                        }
                        else
                        {
                            MessageBox.Show("OK No Problem..", "OK", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        Rinn.Close();
                        GetSuppliersData();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }

                }
                
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SetPlaceholder(TextBox txt, string placeholder)
        {
            if (string.IsNullOrWhiteSpace(txt.Text))
            {
                txt.Text = placeholder;
                txt.ForeColor = Color.Gray;
            }

            txt.GotFocus += (s, e) =>
            {
                if (txt.Text == placeholder)
                {
                    txt.Text = "";
                    txt.ForeColor = Color.Black;
                }
            };

            txt.LostFocus += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txt.Text))
                {
                    txt.Text = placeholder;
                    txt.ForeColor = Color.Gray;
                }
            };
        }

        private void btncancel_Click_1(object sender, EventArgs e)
        {
            Clearner();
        }

        private void ddlstate_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            txtstate2.Text = ddlstate.Text;
        }

        private void txtphone_KeyPress_1(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
            if (!char.IsControl(e.KeyChar) && txtphone.Text.Length >= 10)
            {
                e.Handled = true;
            }
        }

        private void txtconno_KeyPress_1(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
            if (!char.IsControl(e.KeyChar) && txtconno.Text.Length >= 10)
            {
                e.Handled = true;
            }
        }

        private void Supplier_Load(object sender, EventArgs e)
        {
            GetSuppliersData();
            dataGridSupp.CellFormatting += dataGridView1_CellFormatting;
            dataGridSupp.Columns["SupID"].Visible = false;
        }

        private void dataGridSupp_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                int SuppID = Convert.ToInt32(dataGridSupp.Rows[e.RowIndex].Cells["SupID"].Value);

                if (dataGridSupp.Columns[e.ColumnIndex].Name == "Edit")
                {
                    SuppControl.SelectedTab = Sup1;
                    LoadSupplierDetails(SuppID);
                }
                else if (dataGridSupp.Columns[e.ColumnIndex].Name == "Delete")
                {
                    DialogResult dr = MessageBox.Show("Are you sure you want to delete this Supplier ?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (dr == DialogResult.Yes)
                    {
                        LoadSupplierDetails(SuppID);
                        Rinn.Open();
                        string query = "Update TblSuppliers Set sts='0' Where SupID = @SuppID";
                        SqlCommand cmd = new SqlCommand(query, Rinn);
                        cmd.Parameters.AddWithValue("@SuppID", SuppID);
                        cmd.ExecuteNonQuery();
                        Rinn.Close();
                        MessageBox.Show("Supplier deleted successfully!", "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        GetSuppliersData();
                    }
                    else
                    {

                    }
                }
            }
        }

        private void LoadSupplierDetails(int SuppID)
        {
            Rinn.Open();
            string quy = "Select SupID,CompName,Address,City,State,Pincode,Email,PhoneNo,BankName,AccNo,IFSC,PANo,GSTIN,State2,ContactPrsn,ContactNum,Remarks from TblSuppliers WHERE SupID = @SuppID";
            SqlCommand cmd = new SqlCommand(quy, Rinn);
            cmd.Parameters.AddWithValue("@SuppID", SuppID);
            SqlDataReader drt = cmd.ExecuteReader();
            if (drt.Read())
            {
                SuppIDlbl.Text = drt["SupID"].ToString();
                txtCOM.Text = drt["CompName"].ToString();
                txtaddress.Text = drt["Address"].ToString();
                txtcity.Text = drt["City"].ToString();
                ddlstate.Text = drt["State"].ToString();
                txtpincode.Text = drt["Pincode"].ToString();
                txtemail.Text = drt["Email"].ToString();
                txtphone.Text = drt["PhoneNo"].ToString();
                ddlbank.Text = drt["BankName"].ToString();
                txtaccno.Text = drt["AccNo"].ToString();
                txtifsc.Text = drt["IFSC"].ToString();
                txtpan.Text = drt["PANo"].ToString();
                txtgstin.Text = drt["GSTIN"].ToString();
                txtstate2.Text = drt["State2"].ToString();
                txtconperson.Text = drt["ContactPrsn"].ToString();
                txtconno.Text = drt["ContactNum"].ToString();
                txtremark.Text = drt["Remarks"].ToString();
            }
            btnsave.Text = "Update";
            drt.Close();
            Rinn.Close();
        }
    }
}
