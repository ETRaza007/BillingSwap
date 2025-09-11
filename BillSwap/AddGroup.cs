using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BillSwap
{
    public partial class AddGroup : Form
    {
        private int userId;
        private string userName;
        private int comId;
        SqlConnection Rinn = new SqlConnection(ConfigurationManager.ConnectionStrings["MyConStr"].ConnectionString);
        public AddGroup()
        {
            InitializeComponent();
            userId = SessionData.UserId;
            userName = SessionData.UserName;
            comId = SessionData.comId;
        }

        private void Addcategory_Load(object sender, EventArgs e)
        {
            GetDDLBrand();
            GroupIdlbl.Visible = false;
            BindCategory();
            dataGroup.Columns["GrpId"].Visible = false;
            dataGroup.Columns["brandId"].Visible = false;
            dataGroup.CellFormatting += dataGridView1_CellFormatting;
        }

        private void GetDDLBrand()
        {
            try
            {               
                string query = "SELECT brandId, brandName FROM tblBrands Where Status=1 And CompId='" + comId + "' ORDER BY brandName ";
                SqlDataAdapter da = new SqlDataAdapter(query, Rinn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                DataRow dr = dt.NewRow();
                dr["brandId"] = 0;
                dr["brandName"] = "Select Brand";
                dt.Rows.InsertAt(dr, 0);
                ddlbrand.DataSource = dt;
                ddlbrand.DisplayMember = "brandName";
                ddlbrand.ValueMember = "brandId";
                ddlbrand.SelectedIndex = 0;               
            }
            catch (Exception Ex)
            {
                MessageBox.Show(Ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Clearup()
        {
            txtcode.Text = string.Empty;
            txtgrp.Text = string.Empty;
            btnsave.Text = "Save";
            txtigst.Text = string.Empty;
            txtcess.Text = string.Empty;
            txtcgst.Text = string.Empty;
            txtsgst.Text = string.Empty;
            ddlbrand.SelectedIndex = 0;
        }

        private void BindCategory()
        {
            try
            {
                Rinn.Open();
                SqlCommand cmd = new SqlCommand("SELECT ROW_NUMBER() OVER (ORDER BY g.GrpId) AS [S.No],g.GrpId,g.brandId,b.BrandName as [Brand Name],g.GrpName AS [Group Name],g.HSNCode AS [Code],g.IGST AS [Tax (%)],CASE WHEN g.Status = 1 THEN 'Active' ELSE 'Inactive' END AS [Status] FROM tblGroup AS g LEFT JOIN tblBrands AS b ON b.BrandId = g.BrandId Where g.CompId='" + comId + "'", Rinn);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGroup.DataSource = dt;
                ttgroup.Text = "Total Groups(s) : " + dt.Rows.Count.ToString();
                if (dataGroup.Columns["Edit"] == null)
                {
                    DataGridViewButtonColumn btnEdit = new DataGridViewButtonColumn();
                    btnEdit.HeaderText = "Edit";
                    btnEdit.Name = "Edit";
                    btnEdit.Text = "📝";
                    btnEdit.UseColumnTextForButtonValue = true;
                    dataGroup.Columns.Add(btnEdit);
                }
                if (dataGroup.Columns["Delete"] == null)
                {
                    DataGridViewButtonColumn btnDelete = new DataGridViewButtonColumn();
                    btnDelete.HeaderText = "Delete";
                    btnDelete.Name = "Delete";
                    btnDelete.Text = "🗑️";
                    btnDelete.UseColumnTextForButtonValue = true;
                    dataGroup.Columns.Add(btnDelete);
                }
                Rinn.Close();
            }
            catch (Exception Ex)
            {
                MessageBox.Show(Ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dataGridView1_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dataGroup.Columns[e.ColumnIndex].Name == "Status" && e.Value != null)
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

        private void btndelte_Click(object sender, EventArgs e)
        {
            try
            {
                if (DialogResult.Yes == MessageBox.Show("Do you want to Delete ??", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question))
                {
                    Rinn.Open();
                    SqlCommand cmd = new SqlCommand("Update tblGroup Set Status=0 where GroupId ='" + GroupIdlbl.Text + "'", Rinn);
                    int i = cmd.ExecuteNonQuery();
                    if (i > 0)
                    {
                        MessageBox.Show("Group Deleted Successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        Clearup();
                        BindCategory();
                    }
                    else
                    {
                        MessageBox.Show("Delete Failed", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }

                }
            }
            catch (Exception Ex)
            {
                MessageBox.Show(Ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnsave_Click_1(object sender, EventArgs e)
        {
            if (btnsave.Text == "Save")
            {
                try
                {
                    if (txtgrp.Text == string.Empty)
                    {
                        MessageBox.Show("Please Enter Group Name", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        txtgrp.Focus();
                        return;
                    }
                    else if (txtcode.Text == string.Empty)
                    {
                        MessageBox.Show("Please Enter Group HSN Code", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        txtcode.Focus();
                        return;
                    }
                    else if (txtcgst.Text == string.Empty)
                    {
                        MessageBox.Show("Please Enter CGST Value", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        txtgrp.Focus();
                        return;
                    }
                    else
                    {

                        Rinn.Open();
                        SqlCommand cmd = new SqlCommand("Select GrpName from tblGroup where GrpName='" + txtgrp.Text.Trim() + "'", Rinn);
                        var result = cmd.ExecuteScalar();
                        if (result != null)
                        {
                            MessageBox.Show("Group Already Existed", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            Clearup();
                        }
                        else
                        {
                            cmd = new SqlCommand("Insert into tblGroup (GrpName,brandId,HSNCode,CGST,SGST,CESS,IGST,CompId,CreateDate,CreatedBy) Values ('" + txtgrp.Text.Trim() + "','"+ddlbrand.SelectedValue+"','" + txtcode.Text.Trim() + "','" + txtcgst.Text.Trim() + "','" + txtsgst.Text.Trim() + "','" + txtcess.Text.Trim() + "','" + txtigst.Text.Trim() + "','"+comId+"',GETDATE(),'"+userName+"')", Rinn);
                            int i = cmd.ExecuteNonQuery();
                            if (i > 0)
                            {
                                MessageBox.Show("Group Inserted Successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                Clearup();
                                
                            }
                            else
                            {
                                MessageBox.Show("Something went Wrong", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                            }
                        }
                        Rinn.Close();
                        BindCategory();
                    }
                }
                catch (Exception Ex)
                {
                    MessageBox.Show(Ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {

                try
                {
                    if (DialogResult.Yes == MessageBox.Show("Do you want to Update the Record ??", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question))
                    {
                        Rinn.Open();
                        SqlCommand cmd = new SqlCommand("Update tblGroup set GrpName = '" + txtgrp.Text.Trim() + "',brandId='"+ddlbrand.SelectedValue+"',HSNCode='" + txtcode.Text.Trim() + "',CGST='" + txtcgst.Text.Trim() + "',SGST='" + txtsgst.Text.Trim() + "',CESS='" + txtcess.Text.Trim() + "',IGST='" + txtigst.Text.Trim() + "',ModifierName='"+userName+"',ModifierDate=GETDATE() where GrpId ='" + GroupIdlbl.Text + "'", Rinn);
                        int i = cmd.ExecuteNonQuery();
                        Rinn.Close();
                        if (i > 0)
                        {
                            MessageBox.Show("Group Updated Successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            Clearup();
                            BindCategory();
                            btnsave.Text = "Save";
                        }
                        else
                        {
                            MessageBox.Show("Update Failed", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
                catch (Exception Ex)
                {
                    MessageBox.Show(Ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }


        }

        private void btncancel_Click(object sender, EventArgs e)
        {
            Clearup();
        }

        private void txtcgst_TextChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(txtcgst.Text))
            {
                decimal cgst;
                if (decimal.TryParse(txtcgst.Text, out cgst))
                {
                    txtsgst.Text = cgst.ToString(); 
                    txtcess.Text = "0";             
                    txtigst.Text = (cgst + cgst).ToString();
                }
                else
                {
                    txtsgst.Clear();
                    txtcess.Clear();
                    txtigst.Clear();
                }
            }
            else
            {
                txtsgst.Clear();
                txtcess.Clear();
                txtigst.Clear();
            }
        }

        private void dataGroup_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex >= 0)
                {
                    int grpID = Convert.ToInt32(dataGroup.Rows[e.RowIndex].Cells["GrpId"].Value);

                    if (dataGroup.Columns[e.ColumnIndex].Name == "Edit")
                    {
                        LoadGroupDetails(grpID);
                    }
                    else if (dataGroup.Columns[e.ColumnIndex].Name == "Delete")
                    {
                        DialogResult dr = MessageBox.Show("Are you sure you want to delete this Brand?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                        if (dr == DialogResult.Yes)
                        {
                            LoadGroupDetails(grpID);
                            Rinn.Open();
                            string query = "Update tblGroup Set Status='0' Where GrpId ='" + grpID + "'";
                            SqlCommand cmd = new SqlCommand(query, Rinn);
                            
                            cmd.ExecuteNonQuery();
                            Rinn.Close();
                            BindCategory();
                            btnsave.Text = "Save";
                            Clearup();
                            MessageBox.Show("Brand deleted successfully!", "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        }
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

        private void LoadGroupDetails(int grpID)
        {
            try
            {
                Rinn.Open();
                string query = "select GrpId,GrpName,brandId,HSNCode,CGST,SGST,CESS,IGST from tblGroup Where GrpId = @GroupId";
                SqlCommand cmd = new SqlCommand(query, Rinn);
                cmd.Parameters.AddWithValue("@GroupId", grpID);
                SqlDataReader drt = cmd.ExecuteReader();
                if (drt.Read())
                {
                    GroupIdlbl.Text = drt["GrpId"].ToString();
                    txtgrp.Text = drt["GrpName"].ToString();
                    ddlbrand.SelectedValue = drt["brandId"].ToString();
                    txtcode.Text = drt["HSNCode"].ToString();
                    txtcgst.Text = drt["CGST"].ToString();
                    txtsgst.Text = drt["SGST"].ToString();
                    txtcess.Text = drt["CESS"].ToString();
                    txtigst.Text = drt["IGST"].ToString();
                }
                btnsave.Text = "Update";
                drt.Close();
                Rinn.Close();
            }
    
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (Rinn.State == ConnectionState.Open)
                     Rinn.Close();
            }
        }

        private void txtcgst_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
            TextBox txt = sender as TextBox;
            if (!char.IsControl(e.KeyChar) && txt.Text.Length >= 5)
            {
                e.Handled = true;
            }
        }
    }
}

