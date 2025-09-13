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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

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
            GetInvoiceDEtails();        
            Getinvoice.Columns["SIID"].Visible = false;
            Getinvoice.Columns["Units"].Visible = false;
            Getinvoice.Columns["ItemName"].Visible = false;
            GetItemDDL();
            GetStatesDDL();
            GetUnitsDDL();
            ddltype.SelectedIndex = 0;
            ddlstate.SelectedIndex = -1;
            ddlstate.Text = "Select States";
            GetSupplierDDL();
            ddlCustmer.Visible = true;
            txtCustomer.Visible = false;
            Getinvoice.CellFormatting += Getinvoice_CellFormatting;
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
            //ddltype.SelectedIndex = 0;
            //txtInvoicNo.Text = string.Empty;
            //ddlstate.Text = "Select States";
            //cbCash.Checked = true;
            //cbClient.Checked = false;
            //txtCustomer.Text = string.Empty;
            //ddlCustmer.Visible = false;
            //txtContact.Text = string.Empty;
            //txtaddress.Text = string.Empty;
            //txtcustGSTIN.Text = string.Empty;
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
            string invoiceNo = "GSTINV00001";
            try
            {
                Rinn.Open();
                string query = "SELECT ISNULL(MAX(CAST(SUBSTRING(InvoiceNumber,10,LEN(InvoiceNumber)) AS INT)),0) + 1 FROM TBLSALEINVOICE";
                SqlCommand cmd = new SqlCommand(query, Rinn);
                int nextNumber = Convert.ToInt32(cmd.ExecuteScalar());
                invoiceNo = "GSTINV0" + nextNumber.ToString("D5");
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
                btmmode.Text = "Cash";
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
                btmmode.Text = "Credit";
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
                DataRow newRow = dt.NewRow();
                newRow["UnitId"] = 0;
                newRow["UnitName"] = "S. Units";
                dt.Rows.InsertAt(newRow, 0);
                ddlunit.DataSource = dt;
                ddlunit.DisplayMember = "UnitName";
                ddlunit.ValueMember = "UnitId";
                ddlunit.SelectedIndex = 0;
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
            finally
            {
                if (Rinn.State == ConnectionState.Open)
                    Rinn.Close();
            }
        }

        private void ShowInvoiceSummary()
        {
            try
            {
                Rinn.Open();
                string query = @"SELECT 
                         SUM(CAST(AMTbefTax AS DECIMAL(18,2))) AS [Sub Total],
                         SUM(CAST(SalePrices AS DECIMAL(18,2))) * 0.18 / 2 AS [CGST],
                         SUM(CAST(SalePrices AS DECIMAL(18,2))) * 0.18 / 2 AS [SGST],
                         SUM(CAST(TotalAmt AS DECIMAL(18,2))) AS [Total Amount]
                         FROM tblSaleInvoice Where Status=1";
                SqlCommand cmd = new SqlCommand(query, Rinn);
                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    decimal subtotal = dr.IsDBNull(0) ? 0 : dr.GetDecimal(0);
                    decimal cgst = dr.IsDBNull(1) ? 0 : dr.GetDecimal(1); 
                    decimal sgst = dr.IsDBNull(2) ? 0 : dr.GetDecimal(2); 
                    decimal totalAmount = dr.IsDBNull(3) ? 0 : dr.GetDecimal(3); 
                    lblsub.Text =  subtotal.ToString("N2");
                    lblcgst.Text = cgst.ToString("N2");
                    lblsgst.Text = sgst.ToString("N2");
                    lbltotot.Text = totalAmount.ToString("N2");
                }
                dr.Close();
                Rinn.Close();
                btmAmot.Text = lbltotot.Text;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                if (Rinn.State == ConnectionState.Open)
                    Rinn.Close();
            }
        }

        private void GetItemDDL()
        {
            try
            {
                string item = "select p.GrpId,g.GrpName from tblproduct as p left join tblBrands as b on b.brandId=p.BrandId left join tblGroup as g on g.GrpId=p.GrpId where p.CompId='" + comId + "' And p.Status=1";
                SqlCommand mm = new SqlCommand(item, Rinn);
                SqlDataAdapter da = new SqlDataAdapter(mm);
                DataTable dt = new DataTable();
                da.Fill(dt);
                DataRow newRow = dt.NewRow();
                newRow["GrpId"] = 0;
                newRow["GrpName"] = "Select Items";
                dt.Rows.InsertAt(newRow, 0);
                ddlitem.DataSource = dt;
                ddlitem.DisplayMember = "GrpName";
                ddlitem.ValueMember = "GrpId";
                ddlitem.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
                string query = " Select ProID,GrpId,u.UnitName,Units,SalePrice,Salediscount,IGST from tblProduct as p left join tblunits as u on u.UnitId=p.Units where GrpId='" + itemz + "' and p.CompId='" + comId + "' and p.Status=1";
                SqlCommand cmd = new SqlCommand(query, Rinn);
                SqlDataReader drt = cmd.ExecuteReader();
                if (drt.Read())
                {
                    //ddltype.Text = drt["InvoiceType"].ToString();
                    //txtquantity.Text = drt["Quantity"].ToString();
                    ddlunit.SelectedValue = drt["Units"].ToString();
                    txtdiscount.Text = drt["Salediscount"].ToString();
                    txttax.Text = drt["IGST"].ToString();
                    txtsale.Text = drt["SalePrice"].ToString();                 
                }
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
            string invoice = "INV000002";
            try
            {
                Rinn.Open();
                string query = "SELECT ISNULL(MAX(CAST(SUBSTRING(InvoiceNumber,10,LEN(InvoiceNumber))AS INT)),0) +1 FROM TBLSALEINVOICE";
                SqlCommand cmd = new SqlCommand(query, Rinn);
                int nxtnumber = Convert.ToInt32(cmd.ExecuteScalar());
                invoice = "INV0" + nxtnumber.ToString("D5");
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
            return invoice;
        }

        private void GetInvoiceDEtails()
        {
            try
            {
                string GETinv = "select ROW_NUMBER() over(order by SIID) as [S.No],SIID,InvoiceType as [Invoice Type],ItemName,g.GrpName as [Products],s.Units,u.UnitName as [Units],SalePrices as [Unit Price],Quantity,AMTbefTax AS[Amount Before Tax],salediscount as [Disc (%)],GSTTAX as [TAX (%)],Totalamt as [Net Price] from tblSaleInvoice as s left join tblUnits as u on s.Units=u.UnitId left join tblGroup as g on g.GrpId=s.ItemName Where s.Status = 1 And s.CompId='" + comId + "'";
                SqlCommand rr = new SqlCommand(GETinv, Rinn);
                SqlDataAdapter da = new SqlDataAdapter(rr);
                DataTable dt = new DataTable();
                da.Fill(dt);
                Getinvoice.DataSource = dt;
                lbltotal.Text = "Total Item(s) : " + dt.Rows.Count.ToString();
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
                ShowInvoiceSummary();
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

        private void Getinvoice_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                int GETSIID = Convert.ToInt32(Getinvoice.Rows[e.RowIndex].Cells["SIID"].Value);

                if (Getinvoice.Columns[e.ColumnIndex].Name == "Edit")
                {
                    tabControl1.SelectedTab = tabPage1;
                    GetProductDetails(GETSIID);
                    btnadd.Text = "Update";
                }
                else if (Getinvoice.Columns[e.ColumnIndex].Name == "Delete")
                {
                    DialogResult dr = MessageBox.Show("Are you sure you want to delete this product?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (dr == DialogResult.Yes)
                    {
                        GetProductDetails(GETSIID);
                        Rinn.Open();
                        string query = "Update tblSaleInvoice Set Status='0' Where SIID = '" + GETSIID + "'";
                        SqlCommand cmd = new SqlCommand(query, Rinn);

                        cmd.ExecuteNonQuery();
                        Rinn.Close();
                        MessageBox.Show("Product deleted successfully!", "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        GetInvoiceDEtails();
                    }
                }
            }
        }

        private void GetProductDetails(int GETSIID)
        {
            try
            {
                Rinn.Open();
                string query = "Select SIID,InvoiceType,InvoiceNumber,Quantity,Units,u.UnitName,Salediscount,GSTTAX,TotalAmt,SalePrices from tblSaleInvoice as s left join tblUnits as u on u.UnitId=s.Units Where s.Status=1 And s.CompId='" + comId + "' And SIID='" + GETSIID + "'";
                SqlCommand cmd = new SqlCommand(query, Rinn);
                SqlDataReader drt = cmd.ExecuteReader();
                if (drt.Read())
                {
                    //ddltype.Text = drt["InvoiceType"].ToString();
                    txtInvoicNo.Text = drt["InvoiceNumber"].ToString();
                    txtquantity.Text = drt["Quantity"].ToString();
                    ddlunit.SelectedValue = drt["Units"].ToString();
                    txtdiscount.Text = drt["Salediscount"].ToString();
                    txttax.Text = drt["GSTTAX"].ToString();
                    txtsale.Text = drt["SalePrices"].ToString();
                    txttotal.Text = drt["TotalAmt"].ToString();
                }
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

        private void btnadd_Click_1(object sender, EventArgs e)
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
                    if(btnadd.Text == "Add")
                    {
                        try
                        {
                            decimal qty = 0;
                            decimal salep = 0;
                            decimal.TryParse(txtquantity.Text, out qty);
                            decimal.TryParse(txtsale.Text, out salep);

                            decimal salful = qty * salep;
                            int billTo = cbCash.Checked ? 1 : 2;
                            Rinn.Open();
                            string insert = "Insert into tblSaleInvoice (InvoiceType,InvoiceNumber,InvoiceDate,SupplyPlace,BillTo,CustomerName,ClientName,Contact,Address,GSTNumber,ItemName,Units,Quantity,SalePrices,Salediscount,GSTTAX,TotalAmt,CompId,CreateDate,CreatedBy,AMTbefTax) Values ('" + ddltype.Text.Trim() + "','" + txtInvoicNo.Text.Trim() + "',GETDATE(),'" + ddlstate.SelectedValue + "','" + billTo + "','" + txtCustomer.Text.Trim() + "','" + ddlCustmer.SelectedValue + "','" + txtContact.Text.Trim() + "','" + txtaddress.Text.Trim() + "','" + txtcustGSTIN.Text.Trim() + "','" + ddlitem.SelectedValue + "','" + ddlunit.SelectedValue + "','" + qty + "','" + salep + "','" + txtdiscount.Text.Trim() + "','" + txttax.Text.Trim() + "','" + txttotal.Text.Trim() + "','" + comId + "',GETDATE(),'" + userName + "','" + salful + "')";
                            SqlCommand cmd2 = new SqlCommand(insert, Rinn);
                            int i = cmd2.ExecuteNonQuery();
                            Rinn.Close();
                            GetInvoiceDEtails();
                            ShowInvoiceSummary();
                            GetItemDDL();
                            if (i > 0)
                            {
                                MessageBox.Show("Item Add Successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                Empty();
                            }
                            else
                            {
                                MessageBox.Show("Item not add samething wrong", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            }

                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                    else
                    {
                        MessageBox.Show("Update Function under working", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        btnadd.Text = "Add";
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

        private void btncancel_Click(object sender, EventArgs e)
        {
            ddlitem.SelectedIndex = 0;
            ddlunit.SelectedIndex = 0;
            txtquantity.Text = string.Empty;
            txtsale.Text = string.Empty;
            txtdiscount.Text = string.Empty;
            txttax.Text = string.Empty;
            txtCess.Text = string.Empty;
            txttotal.Text = string.Empty;
            btnadd.Text = "Add";
        }
    }
}
