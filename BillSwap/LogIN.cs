using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Media;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Speech.Synthesis;
using System.Configuration;
using System.Text.RegularExpressions;

namespace BillSwap
{
    public partial class LogIN : Form
    {
        private SpeechHelper _speech;
        SqlConnection Rinn = new SqlConnection(ConfigurationManager.ConnectionStrings["MyConStr"].ConnectionString);
        public LogIN()
        {
            InitializeComponent();
        }

        private void btnlogin_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtuser.Text == string.Empty || string.IsNullOrWhiteSpace(txtuser.Text))
                {
                    MessageBox.Show("Please Enter Correct Email ID", "Using Alert", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtuser.Focus();
                    return;
                }
                if (txtpass.Text == string.Empty || string.IsNullOrWhiteSpace(txtpass.Text))
                {
                    MessageBox.Show("Please Enter Correct Password", "Using Alert", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtpass.Focus();
                    return;
                }
                else
                {
                    Rinn.Open();
                    string query = "SELECT Username, Password, Fullname FROM AdminLogin WHERE Username = '" + txtuser.Text.Trim() + "' AND Password = '" + txtpass.Text.Trim() + "'";
                    SqlCommand cmd = new SqlCommand(query, Rinn);
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    if (dt.Rows.Count > 0)
                    {
                        MessageBox.Show($"Login Successfully..!! Welcome Back " + dt.Rows[0]["Fullname"].ToString(), "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        _speech.SpeakAsync($"Login successful. Welcome to SwapDigital Billing software ");
                        DashboardNew objj = new DashboardNew();
                        objj.Show();
                        this.Hide();
                    }
                    else
                    {
                        _speech.SpeakAsync($" Oops ! Something went wrong, please check your details.");
                        MessageBox.Show("❌ Check your ID and Password");
                    }
                   
                    Rinn.Close();
                }
            }
            catch (Exception Ex)
            {
                MessageBox.Show(Ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            txtpass.Text = "123";
            txtuser.Text = "raza";
            _speech = new SpeechHelper(volume: 100, rate: 0); // rate -3..+3 is comfy
            _speech.SetVoiceByGender(VoiceGender.Female);
        }

        private void piclose_Click(object sender, EventArgs e)
        {
            DialogResult dg = MessageBox.Show("Do you want to close this application?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dg == DialogResult.Yes)
            {
                this.Close();
            }
        }

        private void pictureClose_Click(object sender, EventArgs e)
        {
            DialogResult dg = MessageBox.Show("Do you want to close this application?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dg == DialogResult.Yes)
            {
                this.Close();
            }
        }

        private void btnok_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtcomName.Text == string.Empty || string.IsNullOrWhiteSpace(txtcomName.Text))
                {
                    MessageBox.Show("Please Enter Company Name", "Using Alert", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtcomName.Focus();
                    return;
                }
                if (txtPers.Text == string.Empty || string.IsNullOrWhiteSpace(txtPers.Text))
                {
                    MessageBox.Show("Please Enter Person Name", "Using Alert", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtPers.Focus();
                    return;
                }
                if (txtCont.Text == string.Empty || string.IsNullOrWhiteSpace(txtCont.Text))
                {
                    MessageBox.Show("Please Enter Contact Number", "Using Alert", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtcomName.Focus();
                    return;
                }
                if (string.IsNullOrWhiteSpace(Txtemail.Text) || !IsValidEmail(Txtemail.Text))
                {
                    MessageBox.Show("Email is not valid!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    Txtemail.Focus();
                    return;
                }
                if (txtpasswrd.Text == string.Empty || string.IsNullOrWhiteSpace(txtpasswrd.Text))
                {
                    MessageBox.Show("Please Enter Email Here", "Using Alert", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtpasswrd.Focus();
                    return;
                }
                else
                {
                    CompCr objj = new CompCr();
                    objj.Show();
                    this.Hide();
                } 
            }
            catch (Exception Ex)
            {
                MessageBox.Show(Ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnQuit_Click(object sender, EventArgs e)
        {
            DialogResult dg = MessageBox.Show("Do you want to Cancel this Regisration ?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dg == DialogResult.Yes)
            {
                txtcomName.Text = string.Empty;
                txtPers.Text = string.Empty;
                txtCont.Text = string.Empty;
                Txtemail.Text = string.Empty;
                //ddlstate
                //ddlcity
                txtpasswrd.Text = string.Empty;
                tabControl1.SelectedTab = tabPage1;
            }
        }

        private void txtCont_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true; 
            }          
            TextBox txt = sender as TextBox;
            if (char.IsDigit(e.KeyChar) && txt.Text.Length >= 10)
            {
                e.Handled = true; 
            }
        }

        private bool IsValidEmail(string email)
        {
            string pattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
            return Regex.IsMatch(email, pattern, RegexOptions.IgnoreCase);
        }

        private void Txtemail_Leave(object sender, EventArgs e)
        {
            if (!IsValidEmail(Txtemail.Text))
            {
                MessageBox.Show("Please enter a valid email address.","Invalid Email",MessageBoxButtons.OK,MessageBoxIcon.Warning);
                Txtemail.Focus();
            }
        }
    }
}
