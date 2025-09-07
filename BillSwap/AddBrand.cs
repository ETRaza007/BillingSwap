using System;
using System.Collections;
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
using static System.Runtime.CompilerServices.RuntimeHelpers;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ToolBar;

namespace BillSwap
{
    public partial class AddBrand : Form
    {
        SqlConnection Rinn = new SqlConnection(ConfigurationManager.ConnectionStrings["MyConStr"].ConnectionString);
        public AddBrand()
        {
            InitializeComponent();
        }

        private void AddBrand_Load(object sender, EventArgs e)
        {

            getbrand();
            dataGridView1.Columns["BrandId"].Visible = false;
            dataGridView1.CellFormatting += dataGridView1_CellFormatting;
        }

        private void getbrand()
        {
            try
            {
                string qiz = "select ROW_NUMBER() over (order by BrandId) as [S.No],BrandId,BrandName as Name,CAST(sts as int) as Status from tblBrand Order by BrandId DESC";
                SqlCommand dd = new SqlCommand(qiz, Rinn);
                SqlDataAdapter da = new SqlDataAdapter(dd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridView1.DataSource = dt;

                ttbrnd.Text = "Total Brand(s) : " + dt.Rows.Count.ToString();
                if (dataGridView1.Columns["Edit"] == null)
                {
                    DataGridViewButtonColumn btnEdit = new DataGridViewButtonColumn();
                    btnEdit.HeaderText = "Edit";
                    btnEdit.Name = "Edit";
                    btnEdit.Text = "Edit";
                    btnEdit.UseColumnTextForButtonValue = true;
                    dataGridView1.Columns.Add(btnEdit);
                }

                if (dataGridView1.Columns["Delete"] == null)
                {
                    DataGridViewButtonColumn btnDelete = new DataGridViewButtonColumn();
                    btnDelete.HeaderText = "Delete";
                    btnDelete.Name = "Delete";
                    btnDelete.Text = "Delete";
                    btnDelete.UseColumnTextForButtonValue = true;
                    dataGridView1.Columns.Add(btnDelete);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); 
            }
        }

        private void dataGridView1_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dataGridView1.Columns[e.ColumnIndex].Name == "Status" && e.Value != null)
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

        private void btnadd_Click(object sender, EventArgs e)
        {
            if (btnadd.Text == "Add")
            {
                try
                {
                    if (txtbrand.Text == string.Empty)
                    {
                        MessageBox.Show("Please Enter Brand Name", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    else
                    {
                        Rinn.Open();
                        SqlCommand cmd = new SqlCommand("Select * from tblBrand Where BrandName = '" + txtbrand.Text.Trim() + "' And sts=1",Rinn);
                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        if (dt.Rows.Count > 0)
                        {
                            MessageBox.Show("Brand Already Existed", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                        else
                        {
                            string Query = "insert into tblBrand (BrandName,CreatedDate,Createdby,sts) values ('" + txtbrand.Text.Trim() + "',GETDATE(),'Owner','1')";
                            SqlCommand md = new SqlCommand(Query, Rinn);
                            int i = md.ExecuteNonQuery();

                            if (i > 0)
                            {
                                MessageBox.Show("Brand Added Success", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                getbrand();
                                txtbrand.Text = string.Empty;
                            }
                            else
                            {
                                MessageBox.Show("Brand Not Add", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                txtbrand.Text = string.Empty;
                            }
                        }
                        Rinn.Close();

                    }

                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                try
                {
                    Rinn.Open();
                    string Query = "Update tblBrand set BrandName='" + txtbrand.Text.Trim() + "' ,ModifierName='Owner' ,ModifierDate=GETDATE() where BrandId= '" + BrandIDlbl.Text + "'";
                    SqlCommand md = new SqlCommand(Query, Rinn);
                    int i = md.ExecuteNonQuery();

                    if (i > 0)
                    {
                        MessageBox.Show("Brand Updated Success", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        getbrand();
                        txtbrand.Text = string.Empty;
                    }
                    else
                    {
                        MessageBox.Show("Brand Not Update", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtbrand.Text = string.Empty;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

            }


        }

        private void btncancel_Click(object sender, EventArgs e)
        {
            btnadd.Text = "Add";

            txtbrand.Text = string.Empty;
        }

        private void btndelte_Click(object sender, EventArgs e)
        {
            try
            {
                if (DialogResult.Yes == MessageBox.Show("Do you want to Delete This Product ??", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question))
                {
                    Rinn.Open();
                    string Query = "Update tblBrand set sts='0' where BrandId= '" + BrandIDlbl.Text + "'";
                    SqlCommand md = new SqlCommand(Query, Rinn);
                    int i = md.ExecuteNonQuery();

                    if (i > 0)
                    {
                        MessageBox.Show("Brand Deleted Success", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        getbrand();
                        txtbrand.Text = string.Empty;
                    }
                    else
                    {
                        MessageBox.Show("Brand Not Deleted..!!!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtbrand.Text = string.Empty;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                int brandid = Convert.ToInt32(dataGridView1.Rows[e.RowIndex].Cells["BrandId"].Value);

                if (dataGridView1.Columns[e.ColumnIndex].Name == "Edit")
                {
                    LoadBrandDetails(brandid);
                }
                else if (dataGridView1.Columns[e.ColumnIndex].Name == "Delete")
                {
                    try
                    {
                        LoadBrandDetails(brandid);
                        if (DialogResult.Yes == MessageBox.Show("Do you want to Delete This Product ??", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question))
                        {
                            Rinn.Open();
                            string Query = "Update tblBrand set sts='0' where BrandId= '" + BrandIDlbl.Text + "'";
                            SqlCommand md = new SqlCommand(Query, Rinn);
                            int i = md.ExecuteNonQuery();

                            if (i > 0)
                            {
                                MessageBox.Show("Brand Deleted Success", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                getbrand();
                                btnadd.Text = "Add";
                            }
                            else
                            {
                                MessageBox.Show("Brand Not Deleted..!!!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                txtbrand.Text = string.Empty;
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
            }
        }

        private void LoadBrandDetails(int brandid)
        {
            try
            {
                Rinn.Open();
                string query = "select BrandId,BrandName from tblBrand Where BrandID = @brandid";
                SqlCommand cmd = new SqlCommand(query, Rinn);
                cmd.Parameters.AddWithValue("@brandid", brandid);

                SqlDataReader drt = cmd.ExecuteReader();
                if (drt.Read())
                {
                    BrandIDlbl.Text = drt["BrandId"].ToString();
                    txtbrand.Text = drt["BrandName"].ToString();
                }
                btnadd.Text = "Update";
                drt.Close();
                Rinn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
