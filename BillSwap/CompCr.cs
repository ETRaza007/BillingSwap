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
    public partial class CompCr: Form
    {
        private int userId;  
        private string userName;
        private int comid;
        SqlConnection Rinn = new SqlConnection(ConfigurationManager.ConnectionStrings["MyConStr"].ConnectionString);
        public CompCr()
        {
            InitializeComponent();
            userId = SessionData.UserId;
            userName = SessionData.UserName;
            DDLState();
            LoadCompDetails();
            dateFY.Format = DateTimePickerFormat.Short;
            dateFY.Value = new DateTime(2001, 1, 1);
        }

        private void DDLState()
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
            if (ddlstate.SelectedValue != null && ddlstate.SelectedValue.ToString() != "0")
            {
                int stateId = Convert.ToInt32(ddlstate.SelectedValue);
                string query = "SELECT DistrictId, DistrictName FROM tblDistricts WHERE StateId = @StateId ORDER BY DistrictName";
                SqlDataAdapter da = new SqlDataAdapter(query, Rinn);
                da.SelectCommand.Parameters.AddWithValue("@StateId", stateId);
                DataTable dt = new DataTable();
                da.Fill(dt);
                DataRow dr = dt.NewRow();
                dr["DistrictId"] = 0;
                dr["DistrictName"] = "Select District";
                dt.Rows.InsertAt(dr, 0);
                ddlcity.DataSource = dt;
                ddlcity.DisplayMember = "DistrictName";
                ddlcity.ValueMember = "DistrictId";
                ddlcity.SelectedIndex = 0;
            }
            else
            {
                ddlcity.DataSource = null;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {                
                string ss = "select GSTIN,ComName from TblComRegistration where GSTIN='"+txtGSTIN.Text.Trim()+"' And ComName='"+txtCompany.Text.Trim()+"'";
                SqlCommand sql = new SqlCommand(ss, Rinn);
                SqlDataAdapter da = new SqlDataAdapter(sql);
                DataTable dt = new DataTable();
                da.Fill(dt);
                if (dt.Rows.Count > 0)
                {
                    MessageBox.Show("This GST Number and Company Already Exists", "Using Alert", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    if (txtGSTIN.Text == string.Empty || string.IsNullOrWhiteSpace(txtGSTIN.Text))
                    {
                        MessageBox.Show("Please Enter GSt Number", "Using Alert", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtGSTIN.Focus();
                        return;
                    }
                    if (txtaddress.Text == string.Empty || string.IsNullOrWhiteSpace(txtaddress.Text))
                    {
                        MessageBox.Show("Please Enter Company's Address", "Using Alert", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtaddress.Focus();
                        return;
                    }
                    if (txtpin.Text == string.Empty || string.IsNullOrWhiteSpace(txtpin.Text))
                    {
                        MessageBox.Show("Please Enter PINCODE", "Using Alert", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtpin.Focus();
                        return;
                    }
                    if (dateFY.Value == new DateTime(2001, 1, 1))
                    {
                        MessageBox.Show("Please Select Financial Year Date.", "Using Alert", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    Rinn.Open();
                    string Insert = "Insert into TblComRegistration (GSTIN,ComName,CoAddress,Pincode,Country,State,District,FYSession,UserId,CreateDate,CreatedBy) Values ('" + txtGSTIN.Text.Trim() + "','" + txtCompany.Text.Trim() + "','" + txtaddress.Text.Trim() + "','" + txtpin.Text.Trim() + "','" + txtcuntry.Text.Trim() + "','" + ddlstate.SelectedValue + "','" + ddlcity.SelectedValue + "',GETDATE(),'" + userId + "',GETDATE(),'" + userName + "')";
                    SqlCommand cmd = new SqlCommand(Insert, Rinn);
                    int i = cmd.ExecuteNonQuery();
                    Rinn.Close();
                    if (i > 0)
                    {
                        try
                        {
                            MessageBox.Show("Company Creation is Complete Successfully..!!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            string find = "Select ComId from TblComRegistration where ComName='" + txtCompany.Text.Trim() + "' and UserId='" + userId + "'";
                            SqlCommand mm = new SqlCommand(find, Rinn);
                            SqlDataAdapter daa = new SqlDataAdapter(mm);
                            DataTable dttt = new DataTable();
                            daa.Fill(dttt);
                            if (dttt.Rows.Count > 0)
                            {
                                string comid = dttt.Rows[0]["ComId"].ToString();
                                Rinn.Open();
                                SqlCommand nn = new SqlCommand("Update tblAdminInfo set ComId='" + comid + "' where CompName='" + txtCompany.Text.Trim() + "' and UserId='" + userId + "'", Rinn);
                                nn.ExecuteNonQuery();
                                DashboardNew objj = new DashboardNew();
                                objj.Show();
                                this.Hide();
                            }
                        }
                        catch (Exception Ex)
                        {
                            MessageBox.Show(Ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                    else
                    {
                        MessageBox.Show("Company Creation not Complete", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }    
            }
            catch (Exception Ex)
            {
                MessageBox.Show(Ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
       
        private void LoadCompDetails()
        {
            try
            {
                string compName = "";
                string stateId = "0";
                string districtId = "0";
                using (SqlConnection conn = new SqlConnection(Rinn.ConnectionString))
                {
                    conn.Open();
                    string CompD = @"SELECT a.UserId,a.CompName,a.StateId,a.DistrictId FROM tblAdminInfo AS a WHERE a.UserId ='" + userId + "'";
                    SqlCommand com = new SqlCommand(CompD, conn);                    
                    SqlDataReader dr = com.ExecuteReader();
                    if (dr.Read())
                    {
                        compName = dr["CompName"].ToString();
                        stateId = dr["StateId"].ToString();
                        districtId = dr["DistrictId"].ToString();
                    }
                    dr.Close();
                }
                txtCompany.Text = compName;
                if (stateId != "0")
                {
                    ddlstate.SelectedValue = stateId;
                    ddlstate_SelectedIndexChanged(null, null);

                    if (districtId != "0")
                    {
                        ddlcity.SelectedValue = districtId;
                    }
                }
            }
            catch (Exception Ex)
            {
                MessageBox.Show(Ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void pictureClose_Click(object sender, EventArgs e)
        {
            DialogResult dg = MessageBox.Show("Do you want to close this application?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dg == DialogResult.Yes)
            {
                LogIN lg = new LogIN();
                lg.Show();
                this.Hide();
            }
        }
    }
}
