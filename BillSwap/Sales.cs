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
    public partial class Sales: Form
    {
        SqlConnection Rinn = new SqlConnection(ConfigurationManager.ConnectionStrings["MyConStr"].ConnectionString);
        public Sales()
        {
            InitializeComponent();
            txtquantity.TextChanged += (s, e) => CalculateTotal();
            txtsale.TextChanged += (s, e) => CalculateTotal();
            txtdiscount.TextChanged += (s, e) => CalculateTotal();
            txttax.TextChanged += (s, e) => CalculateTotal();
        }


        private void Sales_Load(object sender, EventArgs e)
        {
            GetStatesDDL();
            ddltype.SelectedIndex = 0;
            ddlstate.SelectedIndex = -1;
            ddlstate.Text = "Select States";
            GetSupplierDDL();
            GetItemDDL();
            ddlCustmer.Visible = true; 
            txtCustomer.Visible = false;  
        }

        private void GetStatesDDL()
        {
            try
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
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
}

        //private string GenerateInvoiceNo()
        //{
        //    string invoiceNo = "INVO0001";
        //    string query = "SELECT ISNULL(MAX(CAST(SUBSTRING(InvoiceNo,5,LEN(InvoiceNo)) AS INT)),0) + 1 FROM tblPurchase";
        //    Rinn.Open();
        //    SqlCommand cmd = new SqlCommand(query, Rinn);
        //    int nextNumber = Convert.ToInt32(cmd.ExecuteScalar());
        //    invoiceNo = "GST-" + nextNumber.ToString("D4");            
        //    Rinn.Close();
        //    return invoiceNo;
        //}

        private void txtInvoicNo_TextChanged(object sender, EventArgs e)
        {
            //string newInvoiceNo = GenerateInvoiceNo();
            //txtInvoicNo.Text = newInvoiceNo;
        }

        private void cbCash_CheckedChanged(object sender, EventArgs e)
        {
            if (cbCash.Checked)
            {               
                txtCustomer.Visible = true;
                ddlCustmer.Visible = false;               
                cbClient.Checked = false;
                lblcustmer.Text = "Customer Name";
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
            }
        }

        private void GetSupplierDDL()
        {
            try
            {
            string supplier = "SELECT SupID, CompName FROM TblSuppliers WHERE sts=1";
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
                string query = "SELECT PhoneNo, Address, GSTIN FROM TblSuppliers WHERE sts=1 AND SupID=@SupID";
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
                string item = "select ProID,ProductNme from tblProduct where status=1";
                SqlCommand mm = new SqlCommand(item, Rinn);
                SqlDataAdapter da = new SqlDataAdapter(mm);
                DataTable dt = new DataTable();
                da.Fill(dt);
                DataRow newRow = dt.NewRow();
                newRow["ProID"] = 0;
                newRow["ProductNme"] = "Select Item";
                dt.Rows.InsertAt(newRow, 0);
                ddlitem.DataSource = dt;
                ddlitem.DisplayMember = "ProductNme";
                ddlitem.ValueMember = "ProID";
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
                string query = "select ProID,ProductNme,Units,SalePrice,Salediscount,IGST,CESS from tblProduct where status=1 And ProID='"+ itemz + "'";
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
            try
            {
                if(ddltype.SelectedIndex == 0 || ddltype.Text == "Select Invoice Type")
                {
                    MessageBox.Show("Please Select Invoice Type", "Using Alert", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    ddltype.Focus();
                    return;
                }
                if(txtInvoicNo.Text == string.Empty || string.IsNullOrWhiteSpace(txtInvoicNo.Text))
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
                if (txtCustomer.Text == string.Empty || string.IsNullOrWhiteSpace(txtCustomer.Text))
                {
                    MessageBox.Show("Please Enter Customer Name", "Using Alert", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtCustomer.Focus();
                    return;
                }
                if (ddlCustmer.Text == "Select Client")
                {
                    MessageBox.Show("Please Select Client Name", "Using Alert", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    ddlCustmer.Focus();
                    return;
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
                    MessageBox.Show("Working Field", "Good", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
    }
}
