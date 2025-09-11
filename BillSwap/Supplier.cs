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
        private int userId;
        private string userName;
        private int comId;
        SqlConnection Rinn = new SqlConnection(ConfigurationManager.ConnectionStrings["MyConStr"].ConnectionString);
        public Supplier()
        {
            InitializeComponent();
            userId = SessionData.UserId;
            userName = SessionData.UserName;
            comId = SessionData.comId;
            GetDDLState();
            GetBankDDL();
            ddlbank.SelectedIndex = -1;
            ddlbank.Text = "Select Bank";
            txtCOM.Focus();   
            SetPlaceholder(txtsearch, "Search Keyword....");
            GetSuppliersData();
            dataGridSupp.CellFormatting += dataGridView1_CellFormatting;
            dataGridSupp.Columns["SupID"].Visible = false;
            dataGridSupp.Columns["iState"].Visible = false;
            dataGridSupp.Columns["iCity"].Visible = false;
        }

        private void GetSuppliersData()
        {
            try
            {
                string ddr = "Select  ROW_NUMBER() over (order by SupID) as [S.No],SupID,CompName As [Name],ContactNum as [Contact],Address,iState,ss.StateName,iCity,d.DistrictName,CASE WHEN s.Status = 1 THEN 'Active' ELSE 'Inactive' END AS [Status] from TblSuppliers as s left join tblStates as ss on ss.StateId=s.iState left join tblDistricts as d on d.DistrictId=iCity Where s.CompId='" + comId + "'";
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
                    btnEdit.Text = "📝";
                    btnEdit.UseColumnTextForButtonValue = true;
                    dataGridSupp.Columns.Add(btnEdit);
                }

                if (dataGridSupp.Columns["Delete"] == null)
                {
                    DataGridViewButtonColumn btnDelete = new DataGridViewButtonColumn();
                    btnDelete.HeaderText = "Delete";
                    btnDelete.Name = "Delete";
                    btnDelete.Text = "🗑️";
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
                if (e.Value.ToString() == "Active")
                {
                    e.CellStyle.ForeColor = Color.Green;
                }
                else if (e.Value.ToString() == "Inactive")
                {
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

        private void GetDDLState()
        {
            ddlstate.SelectedIndexChanged -= ddlstate_SelectedIndexChanged;
            string query = "SELECT StateId, StateName FROM tblStates ORDER BY StateName";
            SqlDataAdapter da = new SqlDataAdapter(query, Rinn);
            DataTable dt = new DataTable();
            da.Fill(dt);
            DataRow dr = dt.NewRow();
            dr["StateId"] = 0;
            dr["StateName"] = "Select State";
            dt.Rows.InsertAt(dr, 0);
            ddlstate.DataSource = dt;
            ddlstate.DisplayMember = "StateName";
            ddlstate.ValueMember = "StateId";
            ddlstate.SelectedIndex = 0;
            ddlstate.SelectedIndexChanged += ddlstate_SelectedIndexChanged;
        }

        private void ddlstate_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlstate.Text != "Select State" && ddlstate.SelectedValue != null)
            {
                int stateId;
                if (ddlstate.SelectedValue is int)
                {
                    stateId = (int)ddlstate.SelectedValue;
                }
                else
                {
                    stateId = Convert.ToInt32(ddlstate.SelectedValue.ToString());
                }
                string query = "SELECT DistrictId, DistrictName FROM tblDistricts WHERE StateId='" + stateId + "' ORDER BY DistrictName";
                SqlCommand cmd = new SqlCommand(query, Rinn);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                ddlcity.DataSource = dt;
                ddlcity.DisplayMember = "DistrictName";
                ddlcity.ValueMember = "DistrictId";
                ddlcity.Text = "Select City";
            }
        }

        private void Clearner()
        {
            txtCOM.Text = string.Empty;
            txtaddress.Text = string.Empty;
            ddlcity.Text = "Select City";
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
                    if (ddlstate.Text == "Select State")
                    {
                        MessageBox.Show("Please Select Your State Here", "Using Alert", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        ddlstate.Focus();
                        return;
                    }
                    if (ddlcity.Text == "Select City")
                    {
                        MessageBox.Show("Please Enter Your City Here", "Using Alert", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        ddlcity.Focus();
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
                            string Insert = "Insert Into tblSuppliers (CompName,Address,iState,iCity,Pincode,Email,PhoneNo,BankName,AccNo,IFSC,PANo,GSTIN,State2,ContactPrsn,ContactNum,Remarks,CompId,CreateDate,CreatedBy) Values ('" + txtCOM.Text.Trim() + "','" + txtaddress.Text.Trim() + "','" + ddlstate.SelectedValue + "','" + ddlcity.SelectedValue + "','" + txtpincode.Text.Trim() + "','" + txtemail.Text.Trim() + "','" + txtphone.Text.Trim() + "','" + ddlbank.SelectedValue + "','" + txtaccno.Text.Trim() + "','" + txtifsc.Text.Trim() + "','" + txtpan.Text.Trim() + "','" + txtgstin.Text.Trim() + "','" + txtstate2.Text.Trim() + "','" + txtconperson.Text.Trim() + "','" + txtconno.Text.Trim() + "','" + txtremark.Text.Trim() + "','"+comId+"',GETDATE(),'Owner')";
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
                        string updt = "Update TblSuppliers Set CompName='" + txtCOM.Text.Trim() + "',	Address='" + txtaddress.Text.Trim() + "',iState='" + ddlstate.SelectedValue + "',	iCity='" + ddlcity.SelectedValue + "',	Pincode	='" + txtpincode.Text.Trim() + "',Email='" + txtemail.Text.Trim() + "',	PhoneNo	='" + txtphone.Text.Trim() + "',BankName='" + ddlbank.SelectedValue + "',	AccNo	='" + txtaccno.Text.Trim() + "',IFSC	='" + txtifsc.Text.Trim() + "',PANo='" + txtpan.Text.Trim() + "',	GSTIN	='" + txtgstin.Text.Trim() + "',State2	='" + txtstate2.Text.Trim() + "',ContactPrsn='" + txtconperson.Text.Trim() + "',	ContactNum	='" + txtconno.Text.Trim() + "',Remarks='" + txtremark.Text.Trim() + "', ModifierName='" + userName + "',ModifierDate=GetDate() Where SupID = '" + SuppIDlbl.Text + "'";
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
            finally
            {
                if (Rinn.State == ConnectionState.Open)
                    Rinn.Close();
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
            txtstate2.Text = ddlcity.Text;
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
                        string query = "Update TblSuppliers Set Status='0' Where SupID = @SuppID";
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
            try
            {
                Rinn.Open();
                string quy = "Select SupID,CompName,Address,iState,ss.StateName,iCity,d.DistrictName,Pincode,Email,PhoneNo,BankName,AccNo,IFSC,PANo,GSTIN,State2,ContactPrsn,ContactNum,Remarks from TblSuppliers as s left join tblStates as ss on ss.StateId=s.iState left join tblDistricts as d on d.DistrictId=iCity WHERE SupID = @SuppID And CompId='" + comId + "'";
                SqlCommand cmd = new SqlCommand(quy, Rinn);
                cmd.Parameters.AddWithValue("@SuppID", SuppID);
                SqlDataReader drt = cmd.ExecuteReader();
                if (drt.Read())
                {
                    SuppIDlbl.Text = drt["SupID"].ToString();
                    txtCOM.Text = drt["CompName"].ToString();
                    txtaddress.Text = drt["Address"].ToString();
                    //ddlstate.SelectedValue = drt["iState"].ToString();
                    //ddlcity.SelectedValue = drt["iCity"].ToString();
                    txtpincode.Text = drt["Pincode"].ToString();
                    txtemail.Text = drt["Email"].ToString();
                    txtphone.Text = drt["PhoneNo"].ToString();
                    ddlbank.SelectedValue = drt["BankName"].ToString();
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
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (Rinn.State == ConnectionState.Open)
                    Rinn.Close();
            }
        }
    }
}
