using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BillSwap
{
    public partial class Sales : Form
    {
        private int userId;
        private string userName;
        private int comId;
        SqlConnection Rinn = new SqlConnection(ConfigurationManager.ConnectionStrings["MyConStr"].ConnectionString);
        public Sales()
        {
            InitializeComponent();
            userId = SessionData.UserId;
            userName = SessionData.UserName;
            comId = SessionData.comId;
            txtquantity.TextChanged += (s, e) => CalculateTotal();
            txtsale.TextChanged += (s, e) => CalculateTotal();
            txtdiscount.TextChanged += (s, e) => CalculateTotal();
            txttax.TextChanged += (s, e) => CalculateTotal();
        }


        private void Sales_Load(object sender, EventArgs e)
        {
            GetStatesDDL();
            GetUnitsDDL();
            ddltype.SelectedIndex = 0;
            ddlstate.SelectedIndex = -1;
            ddlstate.Text = "Select States";
            GetSupplierDDL();
            GetItemDDL();
            ddlCustmer.Visible = true;
            txtCustomer.Visible = false;
            //GetInvoiceDEtails();
            Getinvoice.CellFormatting += Getinvoice_CellFormatting;
            //Getinvoice.Columns["SIID"].Visible = false;
        }

        private void Getinvoice_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (Getinvoice.Columns[e.ColumnIndex].Name == "Status" && e.Value != null)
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

        private void Empty()
        {
            ddltype.SelectedIndex = 0;
            txtInvoicNo.Text = string.Empty;
            ddlstate.Text = "Select States";
            cbCash.Checked = true;
            cbClient.Checked = false;
            txtCustomer.Text = string.Empty;
            ddlCustmer.Visible = false;
            txtContact.Text = string.Empty;
            txtaddress.Text = string.Empty;
            txtcustGSTIN.Text = string.Empty;
            ddlitem.SelectedIndex = 0;
            ddlunit.SelectedIndex = 0;
            txtquantity.Text = string.Empty;
            txtsale.Text = string.Empty;
            txtdiscount.Text = string.Empty;
            txttax.Text = string.Empty;
            txtCess.Text = string.Empty;
            txttotal.Text = string.Empty;
        }

        private void GetStatesDDL()
        {
            try
            {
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

        private string GenerateGSTInvoiceNo()
        {
            string invoiceNo = "GSTINV-0001";
            try
            {
                Rinn.Open();
                string query = "SELECT ISNULL(MAX(CAST(SUBSTRING(InvoiceNumber,10,LEN(InvoiceNumber)) AS INT)),0) + 1 FROM TBLSALEINVOICE";
                SqlCommand cmd = new SqlCommand(query, Rinn);
                int nextNumber = Convert.ToInt32(cmd.ExecuteScalar());
                invoiceNo = "GSTINV-" + nextNumber.ToString("D4");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error generating invoice number: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (Rinn.State == ConnectionState.Open)
                    Rinn.Close();
            }
            return invoiceNo;
        }

        private void cbCash_CheckedChanged(object sender, EventArgs e)
        {
            if (cbCash.Checked)
            {
                txtCustomer.Visible = true;
                ddlCustmer.Visible = false;
                cbClient.Checked = false;
                lblcustmer.Text = "Customer Name";
                txtCustomer.Text = string.Empty;
                txtContact.Text = string.Empty;
                txtaddress.Text = string.Empty;
                txtcustGSTIN.Text = string.Empty;
            }
        }

        private void cbClient_CheckedChanged(object sender, EventArgs e)
        {
            if (cbClient.Checked)
            {
                ddlCustmer.Visible = true;
                txtCustomer.Visible = false;
                cbCash.Checked = false;
                lblcustmer.Text = "Client Name";
                txtCustomer.Text = string.Empty;
                txtContact.Text = string.Empty;
                txtaddress.Text = string.Empty;
                txtcustGSTIN.Text = string.Empty;
            }
        }

        private void GetSupplierDDL()
        {
            try
            {
                string supplier = "SELECT SupID, CompName FROM TblSuppliers WHERE CompId='" + comId + "' And Status=1";
                SqlCommand cmd = new SqlCommand(supplier, Rinn);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                DataRow newRow = dt.NewRow();
                newRow["SupID"] = 0;
                newRow["CompName"] = "Select Client";
                dt.Rows.InsertAt(newRow, 0);
                ddlCustmer.DataSource = dt;
                ddlCustmer.DisplayMember = "CompName";
                ddlCustmer.ValueMember = "SupID";
                ddlCustmer.SelectedIndex = 0;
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

        private void GetUnitsDDL()
        {
            try
            {
                string qwe = "select UnitId,UnitName from tblUnits where status=1";
                SqlCommand cmd = new SqlCommand(qwe, Rinn);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                ddlunit.DataSource = dt;
                ddlunit.DisplayMember = "UnitName";
                ddlunit.ValueMember = "UnitId";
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

        private void ddlCustmer_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlCustmer.SelectedIndex <= 0)
            {
                txtContact.Text = "";
                txtaddress.Text = "";
                txtcustGSTIN.Text = "";
                return;
            }

            int supid = Convert.ToInt32(ddlCustmer.SelectedValue);
            LoadSupplierDetails(supid);
        }

        private void LoadSupplierDetails(int supid)
        {
            try
            {
                string query = "SELECT PhoneNo, Address, GSTIN FROM TblSuppliers WHERE Status=1 AND SupID=@SupID And CompId='" + comId + "'";
                SqlCommand cmd = new SqlCommand(query, Rinn);
                cmd.Parameters.AddWithValue("@SupID", supid);

                Rinn.Open();
                SqlDataReader drt = cmd.ExecuteReader();

                if (drt.Read())
                {
                    txtContact.Text = drt["PhoneNo"].ToString();
                    txtaddress.Text = drt["Address"].ToString();
                    txtcustGSTIN.Text = drt["GSTIN"].ToString();
                }
                drt.Close();
                Rinn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void GetItemDDL()
        {
            try
            {
                string item = "select ProID,p.brandId,b.brandName,p.GrpId,g.GrpName from tblproduct as p left join tblBrands as b on b.brandId=p.BrandId left join tblGroup as g on g.GrpId=p.GrpId where p.CompId='"+comId+"' And p.Status=1";
                SqlCommand mm = new SqlCommand(item, Rinn);
                SqlDataAdapter da = new SqlDataAdapter(mm);
                DataTable dt = new DataTable();
                da.Fill(dt);
                DataRow newRow = dt.NewRow();
                newRow["ProID"] = 0;
                newRow["GrpName"] = "Select Items";
                dt.Rows.InsertAt(newRow, 0);
                ddlitem.DataSource = dt;
                ddlitem.DisplayMember = "GrpName";
                ddlitem.ValueMember = "ProID";
                ddlitem.SelectedIndex = 0;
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

        private void ddlitem_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlitem.SelectedIndex <= 0)
            {
                txtquantity.Text = string.Empty;
                txtsale.Text = string.Empty;
                txtdiscount.Text = string.Empty;
                txttax.Text = string.Empty;
                txtCess.Text = string.Empty;
                txttotal.Text = string.Empty;
                return;
            }

            int itemz = Convert.ToInt32(ddlitem.SelectedValue);
            LoadItemsDetails(itemz);
        }

        private void LoadItemsDetails(int itemz)
        {
            try
            {
                Rinn.Open();
                string query = "select ProID,ProductNme,Units,SalePrice,Salediscount,p.IGST,p.CESS from tblproduct as p left join tblBrands as b on b.brandId=p.BrandId left join tblGroup as g on g.GrpId=p.GrpId where p.CompId='" + comId + "' And p.Status=1 And ProID='" + itemz + "'";
                SqlCommand cmd = new SqlCommand(query, Rinn);
                SqlDataReader drt = cmd.ExecuteReader();
                if (drt.Read())
                {
                    ddlunit.Text = drt["Units"].ToString();
                    txtsale.Text = drt["SalePrice"].ToString();
                    txtdiscount.Text = drt["Salediscount"].ToString();
                    txttax.Text = drt["IGST"].ToString();
                    txtCess.Text = drt["CESS"].ToString();
                }
                drt.Close();
                Rinn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnsave_Click(object sender, EventArgs e)
        {
            
        }

        private void CalculateTotal()
        {
            try
            {
                int quantity = string.IsNullOrWhiteSpace(txtquantity.Text) ? 0 : int.Parse(txtquantity.Text);
                decimal salePrice = string.IsNullOrWhiteSpace(txtsale.Text) ? 0 : decimal.Parse(txtsale.Text);
                decimal discount = string.IsNullOrWhiteSpace(txtdiscount.Text) ? 0 : decimal.Parse(txtdiscount.Text);
                decimal gst = string.IsNullOrWhiteSpace(txttax.Text) ? 0 : decimal.Parse(txttax.Text);
                decimal gross = quantity * salePrice;
                decimal discountAmt = gross * (discount / 100);
                decimal netAfterDiscount = gross - discountAmt;
                decimal gstAmt = netAfterDiscount * (gst / 100);
                decimal total = netAfterDiscount + gstAmt;
                txttotal.Text = total.ToString("0.00");
            }
            catch
            {
                txttotal.Text = "0.00";
            }
        }

        private void ddltype_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddltype.Text == "GST")
            {
                string newInvoiceNo = GenerateGSTInvoiceNo();
                txtInvoicNo.Text = newInvoiceNo;
            }
            else if (ddltype.Text == "Non-GST")
            {
                string invoice = GenerateNONGSTInvoiceNo();
                txtInvoicNo.Text = invoice;
            }
            else if (ddltype.Text == "Select Invoice Type") 
            {
                txtInvoicNo.Text = string.Empty;
            }
            else
            {
                MessageBox.Show("Please select a valid type", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private string GenerateNONGSTInvoiceNo()
        {
            Rinn.Open();
            string invoice = "INVO-0002";
            string query = "SELECT ISNULL(MAX(CAST(SUBSTRING(InvoiceNumber,10,LEN(InvoiceNumber))AS INT)),0) +1 FROM TBLSALEINVOICE";
            SqlCommand cmd = new SqlCommand(query, Rinn);
            int nxtnumber = Convert.ToInt32(cmd.ExecuteScalar());
            invoice = "INVO-" + nxtnumber.ToString("D4");
            Rinn.Close();
            return invoice;
        }

        private void GetInvoiceDEtails()
        {
            try
            {
                string GETinv = "select ROW_NUMBER() over(order by SIID) as [S.No],SIID,InvoiceType as [Invoice Type],Quantity,Units,SalePrices as [Unit Price],salediscount as [Disc(%)],GSTTAX as [TAX(%)],Totalamt as [Net Price],AMTbefTax AS[Amount Before Tax] from tblSaleInvoice Where status = 1";
                SqlCommand rr = new SqlCommand(GETinv, Rinn);
                SqlDataAdapter da = new SqlDataAdapter(rr);
                DataTable dt = new DataTable();
                da.Fill(dt);
                Getinvoice.DataSource = dt;
                lbltotal.Text = "Total Invoice(s) : " + dt.Rows.Count.ToString();
                if (Getinvoice.Columns["Edit"] == null)
                {
                    DataGridViewButtonColumn btnEdit = new DataGridViewButtonColumn();
                    btnEdit.HeaderText = "Edit";
                    btnEdit.Name = "Edit";
                    btnEdit.Text = "📝";
                    btnEdit.UseColumnTextForButtonValue = true;
                    Getinvoice.Columns.Add(btnEdit);
                }

                if (Getinvoice.Columns["Delete"] == null)
                {
                    DataGridViewButtonColumn btnDelete = new DataGridViewButtonColumn();
                    btnDelete.HeaderText = "Delete";
                    btnDelete.Name = "Delete";
                    btnDelete.Text = "🗑️";
                    btnDelete.UseColumnTextForButtonValue = true;
                    Getinvoice.Columns.Add(btnDelete);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Getinvoice_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                int brandid = Convert.ToInt32(Getinvoice.Rows[e.RowIndex].Cells["BrandId"].Value);

                if (Getinvoice.Columns[e.ColumnIndex].Name == "Edit")
                {
                    //  LoadINVOICEDetails(Invoiceid);
                }
                else if (Getinvoice.Columns[e.ColumnIndex].Name == "Delete")
                {
                    try
                    {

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

        private void btnadd_Click(object sender, EventArgs e)
        {
            try
            {
                if (ddltype.SelectedIndex == 0 || ddltype.Text == "Select Invoice Type")
                {
                    MessageBox.Show("Please Select Invoice Type", "Using Alert", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    ddltype.Focus();
                    return;
                }
                if (txtInvoicNo.Text == string.Empty || string.IsNullOrWhiteSpace(txtInvoicNo.Text))
                {
                    MessageBox.Show("Please Enter Invoice Number", "Using Alert", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtInvoicNo.Focus();
                    return;
                }
                if (ddlstate.Text == "Select States")
                {
                    MessageBox.Show("Please Select State", "Using Alert", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    ddlstate.Focus();
                    return;
                }
                if (!cbCash.Checked && !cbClient.Checked)
                {
                    MessageBox.Show("Please select either Cash or Client", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    cbCash.Focus();
                    return;
                }
                if (cbClient.Checked)
                {
                    if (ddlCustmer.Text == "Select Client")
                    {
                        MessageBox.Show("Please Select Client Name", "Using Alert", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        ddlCustmer.Focus();
                        return;
                    }
                }
                if (cbCash.Checked)
                {
                    if (string.IsNullOrWhiteSpace(txtCustomer.Text))
                    {
                        MessageBox.Show("Please Enter Customer Name", "Using Alert", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtCustomer.Focus();
                        return;
                    }
                }
                if (txtContact.Text == string.Empty || string.IsNullOrWhiteSpace(txtContact.Text))
                {
                    MessageBox.Show("Please Enter Customer Name", "Using Alert", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtContact.Focus();
                    return;
                }
                if (ddlitem.Text == "Select Item")
                {
                    MessageBox.Show("Please Select Item", "Using Alert", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    ddlitem.Focus();
                    return;
                }
                if (ddlunit.Text == string.Empty || string.IsNullOrWhiteSpace(ddlunit.Text))
                {
                    MessageBox.Show("Please Enter Unit", "Using Alert", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    ddlunit.Focus();
                    return;
                }
                if (txtquantity.Text == string.Empty || string.IsNullOrWhiteSpace(txtquantity.Text))
                {
                    MessageBox.Show("Please Enter Quantities", "Using Alert", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtquantity.Focus();
                    return;
                }
                if (txtsale.Text == string.Empty || string.IsNullOrWhiteSpace(txtsale.Text))
                {
                    MessageBox.Show("Please Enter Sales Price Name", "Using Alert", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtsale.Focus();
                    return;
                }
                else
                {
                    try
                    {
                        string invoice = "select SIID,InvoiceNumber from tblSaleInvoice where status=1 and InvoiceNumber='" + txtInvoicNo.Text.Trim() + "'";
                        SqlCommand cmd = new SqlCommand(invoice, Rinn);
                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        if (dt.Rows.Count > 0)
                        {
                            MessageBox.Show($"Invoice Already Exists..Please Change Invoice Number" + dt.Rows[0]["InvoiceNumber"].ToString(), "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            txtInvoicNo.Focus();
                        }
                        else
                        {
                            int billTo = cbCash.Checked ? 1 : 2;
                            Rinn.Open();
                            string insert = "Insert into tblSaleInvoice (InvoiceType,InvoiceNumber,InvoiceDate,SupplyPlace,BillTo,CustomerName,ClientName,Contact,Address,GSTNumber,ItemName,Units,Quantity,SalePrices,GSTTAX,CreateDate,CreatedBy,Status,Salediscount,Totalamt,AMTbefTax) Values ('" + ddltype.Text.Trim() + "','" + txtInvoicNo.Text.Trim() + "',GETDATE(),'" + ddlstate.Text.Trim() + "','" + billTo + "','" + txtCustomer.Text.Trim() + "','" + ddlCustmer.Text.Trim() + "','" + txtContact.Text.Trim() + "','" + txtaddress.Text.Trim() + "','" + txtcustGSTIN.Text.Trim() + "','" + ddlitem.Text.Trim() + "','" + ddlunit.Text.Trim() + "','" + txtquantity.Text.Trim() + "','" + txtsale.Text.Trim() + "','" + txttax.Text.Trim() + "',GETDATE(),'OWNER','1','" + txtdiscount.Text.Trim() + "','" + txttotal.Text.Trim() + "','" + txtsale.Text.Trim() + "')";
                            SqlCommand cmd2 = new SqlCommand(insert, Rinn);
                            int i = cmd2.ExecuteNonQuery();
                            Rinn.Close();
                            GetInvoiceDEtails();
                            if (i > 0)
                            {
                                MessageBox.Show("Sale Invoice Recorded Saved Success", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                Empty();
                            }
                            else
                            {
                                MessageBox.Show("Sale Invoice Recorded Not Saved", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            }
                        }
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
    }
}
