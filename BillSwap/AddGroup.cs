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
        SqlConnection Rinn = new SqlConnection(ConfigurationManager.ConnectionStrings["MyConStr"].ConnectionString);
        public AddGroup()
        {
            InitializeComponent();
        }

        private void Addcategory_Load(object sender, EventArgs e)
        {


            GroupIdlbl.Visible = false;
            BindCategory();
            dataGroup.Columns["GroupId"].Visible = false;
            dataGroup.CellFormatting += dataGridView1_CellFormatting;
        }

        private void btnsave_Click(object sender, EventArgs e)
        {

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
        }

        private void BindCategory()
        {
            try
            {
                Rinn.Open();
                SqlCommand cmd = new SqlCommand("Select  ROW_NUMBER() over (order by GroupId) as [S.No],GroupId,GroupName as Name,GroupCode as Code,CGST as [CGST (%)],SGST as [SGST (%)],CESS as [CESS (%)],IGST as [IGST (%)],CAST(sts as int) As Status from tblGroup Order by GroupId DESC", Rinn);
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
                    btnEdit.Text = "Edit";
                    btnEdit.UseColumnTextForButtonValue = true;
                    dataGroup.Columns.Add(btnEdit);
                }
                if (dataGroup.Columns["Delete"] == null)
                {
                    DataGridViewButtonColumn btnDelete = new DataGridViewButtonColumn();
                    btnDelete.HeaderText = "Delete";
                    btnDelete.Name = "Delete";
                    btnDelete.Text = "Delete";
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

        private void btndelte_Click(object sender, EventArgs e)
        {
            try
            {
                if (DialogResult.Yes == MessageBox.Show("Do you want to Delete ??", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question))
                {
                    Rinn.Open();
                    SqlCommand cmd = new SqlCommand("Update tblGroup Set sts=0 where GroupId ='" + GroupIdlbl.Text + "'", Rinn);
                    int i = cmd.ExecuteNonQuery();
                    if (i > 0)
                    {
                        MessageBox.Show("Category Deleted Successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                        MessageBox.Show("Please Enter Category Name", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        txtgrp.Focus();
                        return;
                    }
                    else if (txtcode.Text == string.Empty)
                    {
                        MessageBox.Show("Please Enter Category Description", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
                        SqlCommand cmd = new SqlCommand("Select GroupName from tblGroup where GroupName='" + txtgrp.Text.Trim() + "'", Rinn);
                        var result = cmd.ExecuteScalar();
                        if (result != null)
                        {
                            MessageBox.Show("Category Already Existed", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            Clearup();
                        }
                        else
                        {
                            cmd = new SqlCommand("Insert into tblGroup (GroupName,GroupCode,CGST,SGST,CESS,IGST,CreatedBy,ModifierDate) Values ('" + txtgrp.Text.Trim() + "','" + txtcode.Text.Trim() + "','" + txtcgst.Text.Trim() + "','" + txtsgst.Text.Trim() + "','" + txtcess.Text.Trim() + "','" + txtigst.Text.Trim() + "','Owner',Null)", Rinn);
                            int i = cmd.ExecuteNonQuery();
                            if (i > 0)
                            {
                                MessageBox.Show("Category Inserted Successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                        SqlCommand cmd = new SqlCommand("Update tblGroup set GroupName = '" + txtgrp.Text.Trim() + "',GroupCode='" + txtcode.Text.Trim() + "',CGST='" + txtcgst.Text.Trim() + "',SGST='" + txtsgst.Text.Trim() + "',CESS='" + txtcess.Text.Trim() + "',IGST='" + txtigst.Text.Trim() + "' where GroupId ='" + GroupIdlbl.Text + "'", Rinn);
                        int i = cmd.ExecuteNonQuery();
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



        private void dataGridView1_Click(object sender, EventArgs e)
        {


        }

        private void txtcgst_TextChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(txtcgst.Text))
            {
                decimal cgst;
                if (decimal.TryParse(txtcgst.Text, out cgst))
                {
                    txtsgst.Text = cgst.ToString(); // same as CGST
                    txtcess.Text = "0";             // default 0
                    txtigst.Text = (cgst + cgst).ToString(); // CGST + SGST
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
                    int grpID = Convert.ToInt32(dataGroup.Rows[e.RowIndex].Cells["GroupId"].Value);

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
                            string query = "Update tblGroup Set sts='0' Where GroupId ='" + grpID + "'";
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
                string query = "select GroupId,GroupName,GroupCode,CGST,SGST,CESS,IGST from tblGroup Where GroupId = @GroupId";
                SqlCommand cmd = new SqlCommand(query, Rinn);
                cmd.Parameters.AddWithValue("@GroupId", grpID);

                SqlDataReader drt = cmd.ExecuteReader();
                if (drt.Read())
                {
                    GroupIdlbl.Text = drt["GroupId"].ToString();
                    txtgrp.Text = drt["GroupName"].ToString();
                    txtcode.Text = drt["GroupCode"].ToString();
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
    }
}

