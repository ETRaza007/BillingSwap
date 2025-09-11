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
        private int userId;
        private string userName;
        private int comId;
        SqlConnection Rinn = new SqlConnection(ConfigurationManager.ConnectionStrings["MyConStr"].ConnectionString);
        public AddBrand()
        {
            InitializeComponent();
            userId = SessionData.UserId;
            userName = SessionData.UserName;
            comId = SessionData.comId;
        }

        private void AddBrand_Load(object sender, EventArgs e)
        {

            getbrand();
            dataGridView1.Columns["brandId"].Visible = false;
            dataGridView1.CellFormatting += dataGridView1_CellFormatting;
        }

        private void getbrand()
        {
            try
            {
                string qiz = "SELECT ROW_NUMBER() OVER (ORDER BY brandId) AS [S.No],brandId, BrandName AS Name,CASE WHEN Status = 1 THEN 'Active' ELSE 'Inactive' END as Status FROM tblBrands Where CompId='" + comId + "'";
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
                    btnEdit.Text = "📝";
                    btnEdit.UseColumnTextForButtonValue = true;
                    dataGridView1.Columns.Add(btnEdit);
                }

                if (dataGridView1.Columns["Delete"] == null)
                {
                    DataGridViewButtonColumn btnDelete = new DataGridViewButtonColumn();
                    btnDelete.HeaderText = "Delete";
                    btnDelete.Name = "Delete";
                    btnDelete.Text = "🗑️";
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
                        SqlCommand cmd = new SqlCommand("Select * from tblBrands Where brandName = '" + txtbrand.Text.Trim() + "'",Rinn);
                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        if (dt.Rows.Count > 0)
                        {
                            MessageBox.Show("Brand Already Existed", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                        else
                        {
                            string Query = "insert into tblBrands (brandName,CompId,CreateDate,CreatedBy) values ('" + txtbrand.Text.Trim() + "','" + comId + "',GETDATE(),'" + userName + "')";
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
                    string Query = "Update tblBrands set brandName='" + txtbrand.Text.Trim() + "' ,ModifierName='" + userName + "' ,ModifierDate=GETDATE() where brandId= '" + BrandIDlbl.Text + "'";
                    SqlCommand md = new SqlCommand(Query, Rinn);
                    int i = md.ExecuteNonQuery();
                    Rinn.Close();
                    if (i > 0)
                    {
                        MessageBox.Show("Brand Updated Success", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        getbrand();
                        txtbrand.Text = string.Empty;
                        btnadd.Text = "Add";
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
                    string Query = "Update tblBrands set Stats='0' where brandId= '" + BrandIDlbl.Text + "'";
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
                int brandid = Convert.ToInt32(dataGridView1.Rows[e.RowIndex].Cells["brandId"].Value);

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
                            string Query = "Update tblBrands set Status='0' where brandId= '" + BrandIDlbl.Text + "'";
                            SqlCommand md = new SqlCommand(Query, Rinn);
                            int i = md.ExecuteNonQuery();
                            Rinn.Close();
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
                string query = "select BrandId,BrandName from tblBrands Where BrandID = @brandid";
                SqlCommand cmd = new SqlCommand(query, Rinn);
                cmd.Parameters.AddWithValue("@brandid", brandid);
                SqlDataReader drt = cmd.ExecuteReader();
                if (drt.Read())
                {
                    BrandIDlbl.Text = drt["brandId"].ToString();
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
