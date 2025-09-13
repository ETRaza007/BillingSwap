using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Data.SqlTypes;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace BillSwap
{
    public partial class AddProducts : Form
    {
        private int userId;
        private string userName;
        private int comId;
        SqlConnection Rinn = new SqlConnection(ConfigurationManager.ConnectionStrings["MyConStr"].ConnectionString);
        public AddProducts()
        {
            InitializeComponent();
            userId = SessionData.UserId;
            userName = SessionData.UserName;
            comId = SessionData.comId;          
            GetBrandDDL();
            GetUnitsDDL();           
            ddlunits.SelectedIndex = -1;
            ddlunits.Text = "Select Unit";
            txtproductname.Text = string.Empty;
            GetProductData();
            dataGrid.CellFormatting += dataGridView1_CellFormatting;
            dataGrid.Columns["ProID"].Visible = false;
            dataGrid.Columns["BrandId"].Visible = false;
            dataGrid.Columns["GrpId"].Visible = false;
        }

        private void GetProductData()
        {
            try
            {
                string pdata = "select ROW_NUMBER() over (order by ProID) as [S.No],ProID,p.BrandId,b.brandName As [Product],p.GrpId,g.GrpName as [Group],Units,PurchasePrice as [Puchase Price],SalePrice as [Sale Price],MinSalePrice as [Min.S Price],MRP,HANCODE as HSN,p.IGST as [Tax (%)],Salediscount as [Sale Disc %],CASE WHEN g.Status = 1 THEN 'Active' ELSE 'Inactive' END AS [Status] from tblproduct as p left join tblBrands as b on b.brandId=p.BrandId left join tblGroup as g on g.GrpId=p.GrpId Where p.CompId ='" + comId + "'";
                SqlCommand df = new SqlCommand(pdata, Rinn);
                SqlDataAdapter da = new SqlDataAdapter(df);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGrid.DataSource = dt;
                lbltotal.Text = "Total Item(s) : " + dt.Rows.Count.ToString();
                if (dataGrid.Columns["Edit"] == null)
                {
                    DataGridViewButtonColumn btnEdit = new DataGridViewButtonColumn();
                    btnEdit.HeaderText = "Edit";
                    btnEdit.Name = "Edit";
                    btnEdit.Text = "📝";
                    btnEdit.UseColumnTextForButtonValue = true;
                    dataGrid.Columns.Add(btnEdit);
                }

                if (dataGrid.Columns["Delete"] == null)
                {
                    DataGridViewButtonColumn btnDelete = new DataGridViewButtonColumn();
                    btnDelete.HeaderText = "Delete";
                    btnDelete.Name = "Delete";
                    btnDelete.Text = "🗑️";
                    btnDelete.UseColumnTextForButtonValue = true;
                    dataGrid.Columns.Add(btnDelete);
                }             
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dataGridView1_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dataGrid.Columns[e.ColumnIndex].Name == "Status" && e.Value != null)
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

        private void GetUnitsDDL()
        {
            try
            {               
                string qwe = "select UnitId,UnitName from tblUnits where status=1";
                SqlCommand cmd = new SqlCommand(qwe, Rinn);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                ddlunits.DataSource = dt;
                ddlunits.DisplayMember = "UnitName";
                ddlunits.ValueMember = "UnitId";               
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void GetBrandDDL()
        {
            try
            {
                ddlBrand.SelectedIndexChanged -= ddlBrand_SelectedIndexChanged;
                string query = "SELECT brandId, brandName FROM tblBrands Where Status=1 And CompId='" + comId + "' ORDER BY brandName";
                SqlDataAdapter da = new SqlDataAdapter(query, Rinn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                DataRow dr = dt.NewRow();
                dr["brandId"] = 0;
                dr["brandName"] = "Select Brand";
                dt.Rows.InsertAt(dr, 0);
                ddlBrand.DataSource = dt;
                ddlBrand.DisplayMember = "brandName";
                ddlBrand.ValueMember = "brandId";
                ddlBrand.SelectedIndex = 0;
                ddlBrand.SelectedIndexChanged += ddlBrand_SelectedIndexChanged;                
            }
            catch (Exception Ex)
            {
                MessageBox.Show(Ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ddlBrand_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlBrand.Text != "Select Group" && ddlBrand.SelectedValue != null)
            {
                int brandId;
                if (ddlBrand.SelectedValue is int)
                {
                    brandId = (int)ddlBrand.SelectedValue;
                }
                else
                {
                    brandId = Convert.ToInt32(ddlBrand.SelectedValue.ToString());
                }
                string query = "Select GrpId,GrpName from tblgroup where brandId ='" + brandId + "' And CompId='" + comId + "' And Status=1 ORDER BY GrpName";
                SqlCommand cmd = new SqlCommand(query, Rinn);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                ddlGrop.DataSource = dt;
                ddlGrop.DisplayMember = "GrpName";
                ddlGrop.ValueMember = "GrpId";
                ddlGrop.Text = "Select Group";
            }
        }


        private void ClearUP()
        {
            ddlGrop.Text = "Select Groups";
            ddlBrand.Text = "Select Brand";
            txtitemcode.Text = string.Empty;
            txtproductname.Text = string.Empty;
            txtprintname.Text = string.Empty;
            txtpurchaseprice.Text = string.Empty;
            txtsaleprice.Text = string.Empty;
            txtminsaleprice.Text = string.Empty;
            txtmrp.Text = string.Empty;
            ddlunits.Text = "Select Unit";
            txtopengstock.Text = string.Empty;
            txtopenstockValue.Text = string.Empty;
            txtcode.Text = string.Empty;
            txtcgst.Text = string.Empty;
            txtsgst.Text = string.Empty;
            txtcess.Text = string.Empty;
            txtigst.Text = string.Empty;
            txtsalediscount.Text = string.Empty;
            txtlowLimit.Text = string.Empty;
            txtserial.Text = string.Empty;
            txtdescptn.Text = string.Empty;
            button1.Text = "Save";
            //SetPlaceholder(txtpurchaseprice, "Excluding Tax");
            //SetPlaceholder(txtsaleprice, "Including Tax");
        }

        private void CalculateOpeningStockValue()
        {
            if (decimal.TryParse(txtpurchaseprice.Text, out decimal purchasePrice) && decimal.TryParse(txtopengstock.Text, out decimal openingStock))
            {
                decimal result = purchasePrice * openingStock;
                txtopenstockValue.Text = result.ToString("0.00");
            }
            else
            {
                txtopenstockValue.Text = "0.00";
            }
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            try
            {
                if (button1.Text == "Save")
                {
                    if (ddlBrand.Text == "Select Brand")
                    {
                        MessageBox.Show("Please Select Brand Field", "Using Alert", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        ddlBrand.Focus();
                        return;
                    }
                    if (ddlGrop.Text == "Select Group")
                    {
                        MessageBox.Show("Please Select Group Field", "Using Alert", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        ddlGrop.Focus();
                        return;
                    }
                    if (txtproductname.Text == string.Empty)
                    {
                        MessageBox.Show("Please Enter Product Name", "Using Alert", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtproductname.Focus();
                        return;
                    }
                    if (txtprintname.Text == string.Empty)
                    {
                        MessageBox.Show("Please Enter Print Name", "Using Alert", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtprintname.Focus();
                        return;
                    }
                    if (string.IsNullOrWhiteSpace(txtpurchaseprice.Text) || txtpurchaseprice.Text == "Excluding Tax")
                    {
                        MessageBox.Show("Please Enter Purchase Price", "Using Alert", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtpurchaseprice.Focus();
                        return;
                    }
                    if (string.IsNullOrWhiteSpace(txtsaleprice.Text) || txtsaleprice.Text == "Including Tax")
                    {
                        MessageBox.Show("Please Enter Sale Price Name", "Using Alert", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtsaleprice.Focus();
                        return;
                    }
                    if (string.IsNullOrWhiteSpace(txtcgst.Text) || txtcgst.Text == string.Empty)
                    {
                        MessageBox.Show("Please Enter GST Tax", "Using Alert", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtcgst.Focus();
                        return;
                    }
                    else
                    {
                        
                        string Qury = "select ProID,ItemCde,ProductNme from tblProduct where ItemCde='" + txtitemcode.Text.Trim() + "' And ProductNme='" + txtproductname.Text.Trim() + "'";
                        SqlCommand cmd = new SqlCommand(Qury, Rinn);
                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        if (dt.Rows.Count > 0)
                        {
                            MessageBox.Show("Product Name already exist", "Using Alert", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            txtitemcode.Focus();
                        }
                        else
                        {
                            Rinn.Open();
                            string insert = "Insert into tblProduct (BrandId,GrpId,ItemCde,ProductNme,PrintNme,PurchasePrice,SalePrice,MinSalePrice,MRP,Units,OpeningStock,OpeningStockValue,HANCODE,CGST,SGST,CESS,IGST,Salediscount,LowLimit,SerialNumber,ProductDesc,CompId,CreateDate,CreatedBy) Values('" + ddlBrand.SelectedValue + "','" + ddlGrop.SelectedValue + "','" + txtitemcode.Text.Trim() + "','" + txtproductname.Text.Trim() + "','" + txtprintname.Text.Trim() + "','" + txtpurchaseprice.Text.Trim() + "','" + txtsaleprice.Text.Trim() + "','" + txtminsaleprice.Text.Trim() + "','" + txtmrp.Text.Trim() + "','" + ddlunits.Text.Trim() + "','" + txtopengstock.Text.Trim() + "','" + txtopenstockValue.Text.Trim() + "','" + txtcode.Text.Trim() + "','" + txtcgst.Text.Trim() + "','" + txtsgst.Text.Trim() + "','" + txtcess.Text.Trim() + "','" + txtigst.Text.Trim() + "','" + txtsalediscount.Text.Trim() + "','" + txtlowLimit.Text.Trim() + "','" + txtserial.Text.Trim() + "','" + txtdescptn.Text.Trim() + "','"+ comId + "',GETDATE(),'"+userName+"')";
                            SqlCommand dmd = new SqlCommand(insert, Rinn);
                            int i = dmd.ExecuteNonQuery();
                            Rinn.Close();
                            if (i > 0)
                            {
                                MessageBox.Show("Product Saved Success", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                GetProductData();
                                ClearUP();
                            }
                            else
                            {
                                MessageBox.Show("Product Not Saved", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            }                           
                        }
                    }
                }
                else
                {
                    try
                    {
                        Rinn.Open();
                        string updt = "Update tblProduct Set BrandId='" + ddlBrand.SelectedValue + "',GrpId='" + ddlGrop.SelectedValue + "',ItemCde='" + txtitemcode.Text.Trim() + "',ProductNme='" + txtproductname.Text.Trim() + "',PrintNme='" + txtprintname.Text.Trim() + "',PurchasePrice='" + txtpurchaseprice.Text.Trim() + "',	SalePrice='" + txtsaleprice.Text.Trim() + "',	MinSalePrice='" + txtminsaleprice.Text.Trim() + "',	MRP='" + txtmrp.Text.Trim() + "',	Units='" + ddlunits.SelectedValue + "',	OpeningStock='" + txtopengstock.Text.Trim() + "',	OpeningStockValue='" + txtopenstockValue.Text.Trim() + "',	HANCODE='" + txtcode.Text.Trim() + "',	CGST='" + txtcgst.Text.Trim() + "',	SGST='" + txtsgst.Text.Trim() + "',	CESS='" + txtcess.Text.Trim() + "',	IGST='" + txtigst.Text.Trim() + "',	Salediscount='" + txtsalediscount.Text.Trim() + "',	LowLimit='" + txtlowLimit.Text.Trim() + "',	SerialNumber='" + txtserial.Text.Trim() + "',	ProductDesc='" + txtdescptn.Text.Trim() + "',	CompId='" + comId + "',ModifierName='" + userName + "',	ModifierDate=GETDATE() Where ProID = '" + ProIDlbl.Text + "'";
                        SqlCommand mm = new SqlCommand(updt, Rinn);
                        DialogResult result = MessageBox.Show("Are you sure you want to update this product?", "Confirm Update", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                        if (result == DialogResult.Yes)
                        {
                            mm.ExecuteNonQuery();
                            MessageBox.Show("Product Updated Successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            
                        }
                        else
                        {
                            MessageBox.Show("OK No Problem..", "OK", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        ClearUP();
                        Rinn.Close();
                        GetProductData();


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

        private void button2_Click_1(object sender, EventArgs e)
        {
            ClearUP();
        }

        private void txtproductname_TextChanged_1(object sender, EventArgs e)
        {
            txtprintname.Text = txtproductname.Text;
        }

        private void txtpurchaseprice_KeyPress_1(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtsaleprice_KeyPress_1(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtminsaleprice_KeyPress_1(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtcgst_TextChanged_1(object sender, EventArgs e)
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

        private void ddlGrop_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            try
            {
                if (ddlGrop.SelectedValue != null && ddlGrop.SelectedValue.ToString() != "System.Data.DataRowView")
                {
                    Rinn.Open();
                    int groupId = Convert.ToInt32(ddlGrop.SelectedValue);
                    string query = "SELECT HSNCode,CGST, SGST, CESS, IGST FROM tblGroup WHERE GrpId = @GroupId And CompId='" + comId + "'";
                    SqlCommand cmd = new SqlCommand(query, Rinn);
                    cmd.Parameters.AddWithValue("@GroupId", groupId);
                    SqlDataReader dr = cmd.ExecuteReader();
                    if (dr.Read())
                    {
                        txtcode.Text = dr["HSNCode"].ToString();
                        txtcgst.Text = dr["CGST"].ToString();
                        txtsgst.Text = dr["SGST"].ToString();
                        txtcess.Text = dr["CESS"].ToString();
                        txtigst.Text = dr["IGST"].ToString();
                    }
                    dr.Close();
                    Rinn.Close();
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

        private void txtsalediscount_TextChanged_1(object sender, EventArgs e)
        {
            if (int.TryParse(txtsalediscount.Text, out int value))
            {
                if (value < 1 || value > 100)
                {
                    MessageBox.Show("Please enter a number between 1 and 100", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtsalediscount.Clear();
                }
            }
            else if (!string.IsNullOrEmpty(txtsalediscount.Text))
            {
                MessageBox.Show("Only numbers are allowed!", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtsalediscount.Clear();
            }
        }

        private void txtpurchaseprice_TextChanged_1(object sender, EventArgs e)
        {
            CalculateOpeningStockValue();
        }

        private void txtopengstock_TextChanged_1(object sender, EventArgs e)
        {
            CalculateOpeningStockValue();
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                int productId = Convert.ToInt32(dataGrid.Rows[e.RowIndex].Cells["ProId"].Value);

                if (dataGrid.Columns[e.ColumnIndex].Name == "Edit")
                {
                    tabControl1.SelectedTab = tabPage1;
                    LoadProductDetails(productId);
                }
                else if (dataGrid.Columns[e.ColumnIndex].Name == "Delete")
                {
                    DialogResult dr = MessageBox.Show("Are you sure you want to delete this product?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (dr == DialogResult.Yes)
                    {
                        LoadProductDetails(productId);
                        Rinn.Open();
                        string query = "Update tblProduct Set Status='0' Where ProID = '"+ productId + "'";
                        SqlCommand cmd = new SqlCommand(query, Rinn);
                        
                        cmd.ExecuteNonQuery();
                        Rinn.Close();
                        MessageBox.Show("Product deleted successfully!", "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        ClearUP();
                        button1.Text = "Save";
                        GetProductData();
                    }
                }
            }
        }

        private void LoadProductDetails(int productId)
        {
            try
            {
                Rinn.Open();
                string query = "Select ProID,p.BrandId,b.brandName,p.GrpId,g.GrpName,ItemCde,ProductNme,PrintNme,Units,PurchasePrice,SalePrice,MinSalePrice,MRP,HANCODE,p.CGST,p.SGST,p.IGST,OpeningStock,OpeningStockValue,Salediscount,LowLimit,SerialNumber,ProductDesc from tblProduct as p left join tblBrands as b on b.brandId=p.BrandId left join tblGroup as g on g.GrpId=p.GrpId WHERE ProID = @ProductId And p.CompId='" + comId + "'";
                SqlCommand cmd = new SqlCommand(query, Rinn);
                cmd.Parameters.AddWithValue("@ProductId", productId);

                SqlDataReader drt = cmd.ExecuteReader();

                if (drt.Read())
                {
                    ProIDlbl.Text = drt["ProID"].ToString();
                    //ddlBrand.SelectedValue = drt["BrandId"].ToString();
                    ddlGrop.SelectedValue = drt["GrpId"].ToString();
                    txtitemcode.Text = drt["ItemCde"].ToString();
                    txtproductname.Text = drt["ProductNme"].ToString();
                    txtprintname.Text = drt["PrintNme"].ToString();
                    ddlunits.Text = drt["Units"].ToString();
                    txtpurchaseprice.Text = drt["PurchasePrice"].ToString();
                    txtsaleprice.Text = drt["SalePrice"].ToString();
                    txtminsaleprice.Text = drt["MinSalePrice"].ToString();
                    txtmrp.Text = drt["MRP"].ToString();
                    txtcode.Text = drt["HANCODE"].ToString();
                    txtcgst.Text = drt["CGST"].ToString();
                    txtsgst.Text = drt["SGST"].ToString();
                    txtigst.Text = drt["IGST"].ToString();
                    txtopengstock.Text = drt["OpeningStock"].ToString();
                    txtopenstockValue.Text = drt["OpeningStockValue"].ToString();
                    txtsalediscount.Text = drt["Salediscount"].ToString();
                    txtlowLimit.Text = drt["LowLimit"].ToString();
                    txtserial.Text = drt["SerialNumber"].ToString();
                    txtdescptn.Text = drt["ProductDesc"].ToString();
                }
                button1.Text = "Update";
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

        private void ddlBrand_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            txtproductname.Text = ddlBrand.Text;            
        }
    }

}
